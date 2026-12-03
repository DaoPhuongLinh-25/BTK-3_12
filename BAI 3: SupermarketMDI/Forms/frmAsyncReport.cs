
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using SupermarketMDI.Models;

namespace SupermarketMDI.Forms
{
    public class frmAsyncReport : Form
    {
        private Button btnLoadReport;
        private Button btnStartSync;
        private Button btnStopSync;

        private Label lblTotalRevenue;
        private Label lblSyncStatus;
        private Label lblProgress;

        private ProgressBar progressBar;
        private DataGridView dgvReport;

        private CancellationTokenSource syncToken;
        private List<RevenueReport> reports;

        public frmAsyncReport()
        {
            InitializeForm();
            InitializeData();
            CreateEvents();
        }

        private void InitializeForm()
        {
            Text = "Báo cáo thống kê và đồng bộ dữ liệu";
            Size = new Size(950, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;

            Label lblTitle = new Label();
            lblTitle.Text = "THỐNG KÊ DOANH THU";
            lblTitle.Font = new Font("Arial", 18, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(300, 20);

            btnLoadReport = new Button();
            btnLoadReport.Text = "Tải Báo Cáo Doanh Thu";
            btnLoadReport.Size = new Size(210, 40);
            btnLoadReport.Location = new Point(30, 80);

            btnStartSync = new Button();
            btnStartSync.Text = "Bắt đầu đồng bộ";
            btnStartSync.Size = new Size(150, 40);
            btnStartSync.Location = new Point(260, 80);

            btnStopSync = new Button();
            btnStopSync.Text = "Dừng đồng bộ";
            btnStopSync.Size = new Size(150, 40);
            btnStopSync.Location = new Point(430, 80);
            btnStopSync.Enabled = false;

            lblProgress = new Label();
            lblProgress.Text = "Tiến trình: Chưa tải";
            lblProgress.AutoSize = true;
            lblProgress.Location = new Point(30, 145);

            progressBar = new ProgressBar();
            progressBar.Location = new Point(30, 170);
            progressBar.Size = new Size(850, 25);

            lblTotalRevenue = new Label();
            lblTotalRevenue.Text = "Tổng doanh thu: 0 VNĐ";
            lblTotalRevenue.Font = new Font("Arial", 12, FontStyle.Bold);
            lblTotalRevenue.AutoSize = true;
            lblTotalRevenue.Location = new Point(30, 215);

            lblSyncStatus = new Label();
            lblSyncStatus.Text = "Đồng bộ: Chưa chạy";
            lblSyncStatus.AutoSize = true;
            lblSyncStatus.Location = new Point(30, 250);

            dgvReport = new DataGridView();
            dgvReport.Location = new Point(30, 290);
            dgvReport.Size = new Size(850, 280);
            dgvReport.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.AllowUserToAddRows = false;
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersVisible = false;

            dgvReport.Columns.Add("ProductName", "Tên sản phẩm");
            dgvReport.Columns.Add("QuantitySold", "Số lượng bán");
            dgvReport.Columns.Add("UnitPrice", "Đơn giá");
            dgvReport.Columns.Add("TotalRevenue", "Thành tiền");

            Controls.Add(lblTitle);
            Controls.Add(btnLoadReport);
            Controls.Add(btnStartSync);
            Controls.Add(btnStopSync);
            Controls.Add(lblProgress);
            Controls.Add(progressBar);
            Controls.Add(lblTotalRevenue);
            Controls.Add(lblSyncStatus);
            Controls.Add(dgvReport);
        }

        private void InitializeData()
        {
            reports = new List<RevenueReport>();

            reports.Add(new RevenueReport
            {
                ProductName = "Laptop",
                QuantitySold = 10,
                UnitPrice = 15000000,
                TotalRevenue = 150000000
            });

            reports.Add(new RevenueReport
            {
                ProductName = "Điện thoại",
                QuantitySold = 20,
                UnitPrice = 8000000,
                TotalRevenue = 160000000
            });

            reports.Add(new RevenueReport
            {
                ProductName = "Tai nghe",
                QuantitySold = 30,
                UnitPrice = 500000,
                TotalRevenue = 15000000
            });
        }

        private void CreateEvents()
        {
            btnLoadReport.Click += async (s, e) =>
            {
                await LoadRevenueReportAsync();
            };

            btnStartSync.Click += async (s, e) =>
            {
                await StartSyncAsync();
            };

            btnStopSync.Click += (s, e) => StopSync();
        }

        private async Task LoadRevenueReportAsync()
        {
            btnLoadReport.Enabled = false;
            lblProgress.Text = "Tiến trình: Đang tải dữ liệu...";
            progressBar.Style = ProgressBarStyle.Marquee;

            frmMain mainForm = MdiParent as frmMain;

            if (mainForm != null)
                mainForm.StartLoading();

            try
            {
                List<RevenueReport> result = await Task.Run(async () =>
                {
                    await Task.Delay(4000);

                    List<RevenueReport> data =
                        new List<RevenueReport>();

                    foreach (RevenueReport item in reports)
                    {
                        data.Add(new RevenueReport
                        {
                            ProductName = item.ProductName,
                            QuantitySold = item.QuantitySold,
                            UnitPrice = item.UnitPrice,
                            TotalRevenue =
                                item.QuantitySold * item.UnitPrice
                        });
                    }

                    return data;
                });

                dgvReport.Rows.Clear();

                decimal total = 0;

                foreach (RevenueReport item in result)
                {
                    dgvReport.Rows.Add(
                        item.ProductName,
                        item.QuantitySold,
                        item.UnitPrice.ToString("N0"),
                        item.TotalRevenue.ToString("N0"));

                    total += item.TotalRevenue;
                }

                lblTotalRevenue.Text =
                    "Tổng doanh thu: " + total.ToString("N0") + " VNĐ";

                lblProgress.Text = "Tiến trình: Hoàn thành";

                MessageBox.Show("Tải báo cáo thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                progressBar.Style = ProgressBarStyle.Blocks;
                progressBar.Value = 0;
                btnLoadReport.Enabled = true;

                if (mainForm != null && !mainForm.IsDisposed)
                    mainForm.StopLoading();
            }
        }

        private async Task StartSyncAsync()
        {
            if (syncToken != null)
                return;

            syncToken = new CancellationTokenSource();
            CancellationToken token = syncToken.Token;

            btnStartSync.Enabled = false;
            btnStopSync.Enabled = true;

            try
            {
                await Task.Run(async () =>
                {
                    int count = 0;

                    while (true)
                    {
                        await Task.Delay(2000, token);
                        token.ThrowIfCancellationRequested();

                        count++;

                        string message =
                            "Đã đồng bộ lần " + count +
                            " lúc " + DateTime.Now.ToString("HH:mm:ss");

                        UpdateSyncUI(message);
                    }
                }, token);
            }
            catch (OperationCanceledException)
            {
                if (!IsDisposed && IsHandleCreated)
                    UpdateSyncUI("Đồng bộ đã dừng.");
            }
            finally
            {
                syncToken.Dispose();
                syncToken = null;

                if (!IsDisposed && IsHandleCreated)
                {
                    btnStartSync.Enabled = true;
                    btnStopSync.Enabled = false;
                }
            }
        }

        private void UpdateSyncUI(string message)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                try
                {
                    Invoke(new Action(() => UpdateSyncUI(message)));
                }
                catch (ObjectDisposedException)
                {
                }
                catch (InvalidOperationException)
                {
                }

                return;
            }

            lblSyncStatus.Text = message;

            dgvReport.Rows.Add(
                "Dữ liệu đồng bộ",
                1,
                "0",
                DateTime.Now.ToString("HH:mm:ss"));
        }

        private void StopSync()
        {
            if (syncToken != null)
                syncToken.Cancel();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (syncToken != null)
                syncToken.Cancel();

            base.OnFormClosing(e);
        }
    }
}
