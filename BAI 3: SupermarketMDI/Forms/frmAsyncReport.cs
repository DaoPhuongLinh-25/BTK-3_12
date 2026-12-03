
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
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

        public frmAsyncReport()
        {
            InitializeForm();
            CreateEvents();

            SharedData.DataChanged += SharedData_DataChanged;

            RefreshReport();
        }

        private void InitializeForm()
        {
            Text = "Báo cáo thống kê doanh thu";
            Size = new Size(950, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;

            Label title = new Label();
            title.Text = "THỐNG KÊ DOANH THU";
            title.Font = new Font("Arial", 18, FontStyle.Bold);
            title.AutoSize = true;
            title.Location = new Point(300, 20);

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
            dgvReport.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvReport.Columns.Add("ProductName", "Tên sản phẩm");
            dgvReport.Columns.Add("QuantitySold", "Số lượng bán");
            dgvReport.Columns.Add("UnitPrice", "Đơn giá");
            dgvReport.Columns.Add("TotalRevenue", "Thành tiền");

            Controls.Add(title);
            Controls.Add(btnLoadReport);
            Controls.Add(btnStartSync);
            Controls.Add(btnStopSync);
            Controls.Add(lblProgress);
            Controls.Add(progressBar);
            Controls.Add(lblTotalRevenue);
            Controls.Add(lblSyncStatus);
            Controls.Add(dgvReport);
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

        private List<ReportRow> CreateReport()
        {
            List<ReportRow> result = new List<ReportRow>();

            foreach (Product product in SharedData.Products)
            {
                List<SaleRecord> sales = SharedData.Sales
                    .Where(x => x.ProductId == product.ProductId)
                    .ToList();

                result.Add(new ReportRow
                {
                    ProductName = product.ProductName,
                    QuantitySold = sales.Sum(x => x.Quantity),
                    UnitPrice = product.Price,
                    TotalRevenue = sales.Sum(x => x.TotalRevenue)
                });
            }

            return result;
        }

        private void RefreshReport()
        {
            if (IsDisposed)
                return;

            List<ReportRow> result = CreateReport();
            DisplayReport(result);
        }

        private void DisplayReport(List<ReportRow> result)
        {
            dgvReport.Rows.Clear();

            decimal total = 0;

            foreach (ReportRow item in result)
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
                List<Product> products = SharedData.Products.ToList();
                List<SaleRecord> sales = SharedData.Sales.ToList();

                List<ReportRow> result = await Task.Run(async () =>
                {
                    await Task.Delay(4000);

                    List<ReportRow> rows = new List<ReportRow>();

                    foreach (Product product in products)
                    {
                        List<SaleRecord> productSales = sales
                            .Where(x => x.ProductId == product.ProductId)
                            .ToList();

                        rows.Add(new ReportRow
                        {
                            ProductName = product.ProductName,
                            QuantitySold = productSales.Sum(x => x.Quantity),
                            UnitPrice = product.Price,
                            TotalRevenue = productSales.Sum(x => x.TotalRevenue)
                        });
                    }

                    return rows;
                });

                DisplayReport(result);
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

        private void SharedData_DataChanged()
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                try
                {
                    Invoke(new Action(RefreshReport));
                }
                catch (ObjectDisposedException) { }
                catch (InvalidOperationException) { }
            }
            else
            {
                RefreshReport();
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
                        count++;

                        UpdateSyncUI(
                            "Đồng bộ lần " + count +
                            " lúc " + DateTime.Now.ToString("HH:mm:ss"));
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
                catch (ObjectDisposedException) { }
                catch (InvalidOperationException) { }

                return;
            }

            lblSyncStatus.Text = message;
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

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            SharedData.DataChanged -= SharedData_DataChanged;
            base.OnFormClosed(e);
        }

        private class ReportRow
        {
            public string ProductName { get; set; }
            public int QuantitySold { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal TotalRevenue { get; set; }
        }
    }
}
