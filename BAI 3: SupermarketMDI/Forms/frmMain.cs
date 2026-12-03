
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SupermarketMDI.Forms
{
    public class frmMain : Form
    {
        private MenuStrip menuStrip;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblUser;
        private ToolStripStatusLabel lblStatus;
        private ToolStripProgressBar progressBar;

        public frmMain()
        {
            InitializeForm();
            CreateMenu();
            CreateStatusStrip();
        }

        private void InitializeForm()
        {
            Text = "HỆ THỐNG QUẢN LÝ SIÊU THỊ";
            Size = new Size(1200, 750);
            StartPosition = FormStartPosition.CenterScreen;
            IsMdiContainer = true;
            BackColor = Color.WhiteSmoke;
        }

        private void CreateMenu()
        {
            menuStrip = new MenuStrip();

            ToolStripMenuItem menuSystem = new ToolStripMenuItem("Hệ thống");
            ToolStripMenuItem menuLogout = new ToolStripMenuItem("Đăng xuất");
            ToolStripMenuItem menuExit = new ToolStripMenuItem("Thoát");

            menuLogout.Click += (s, e) =>
            {
                if (MessageBox.Show("Bạn có muốn đăng xuất?",
                    "Xác nhận", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Application.Exit();
                }
            };

            menuExit.Click += (s, e) => Close();

            menuSystem.DropDownItems.Add(menuLogout);
            menuSystem.DropDownItems.Add(menuExit);

            ToolStripMenuItem menuCategory = new ToolStripMenuItem("Danh mục");
            ToolStripMenuItem menuProduct = new ToolStripMenuItem("Quản lý sản phẩm");
            ToolStripMenuItem menuInventory = new ToolStripMenuItem("Quản lý nhập xuất");

            menuProduct.Click += (s, e) =>
                OpenChildForm<frmProductCatalog>();

            menuInventory.Click += (s, e) =>
                OpenChildForm<frmInventoryManager>();

            menuCategory.DropDownItems.Add(menuProduct);
            menuCategory.DropDownItems.Add(menuInventory);

            ToolStripMenuItem menuReport = new ToolStripMenuItem("Báo cáo");
            ToolStripMenuItem menuRevenue = new ToolStripMenuItem("Thống kê doanh thu");

            menuRevenue.Click += (s, e) =>
                OpenChildForm<frmAsyncReport>();

            menuReport.DropDownItems.Add(menuRevenue);

            ToolStripMenuItem menuWindow = new ToolStripMenuItem("Cửa sổ");

            ToolStripMenuItem menuCascade = new ToolStripMenuItem("Cascade");
            ToolStripMenuItem menuHorizontal = new ToolStripMenuItem("Tile Horizontal");
            ToolStripMenuItem menuVertical = new ToolStripMenuItem("Tile Vertical");

            menuCascade.Click += (s, e) => LayoutMdi(MdiLayout.Cascade);
            menuHorizontal.Click += (s, e) => LayoutMdi(MdiLayout.TileHorizontal);
            menuVertical.Click += (s, e) => LayoutMdi(MdiLayout.TileVertical);

            menuWindow.DropDownItems.Add(menuCascade);
            menuWindow.DropDownItems.Add(menuHorizontal);
            menuWindow.DropDownItems.Add(menuVertical);

            menuStrip.Items.Add(menuSystem);
            menuStrip.Items.Add(menuCategory);
            menuStrip.Items.Add(menuReport);
            menuStrip.Items.Add(menuWindow);

            MainMenuStrip = menuStrip;
            Controls.Add(menuStrip);
        }

        private void CreateStatusStrip()
        {
            statusStrip = new StatusStrip();

            lblUser = new ToolStripStatusLabel("Người dùng: Admin");
            lblStatus = new ToolStripStatusLabel("Trạng thái: Sẵn sàng");

            progressBar = new ToolStripProgressBar();
            progressBar.Width = 180;
            progressBar.Visible = false;

            statusStrip.Items.Add(lblUser);
            statusStrip.Items.Add(new ToolStripStatusLabel(" | "));
            statusStrip.Items.Add(lblStatus);
            statusStrip.Items.Add(progressBar);

            Controls.Add(statusStrip);
        }

        private void OpenChildForm<T>() where T : Form, new()
        {
            foreach (Form child in MdiChildren)
            {
                if (child is T)
                {
                    child.Activate();
                    return;
                }
            }

            T form = new T();
            form.MdiParent = this;
            form.Show();
        }

        public void StartLoading()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(StartLoading));
                return;
            }

            lblStatus.Text = "Trạng thái: Đang xử lý...";
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.Visible = true;
        }

        public void StopLoading()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(StopLoading));
                return;
            }

            progressBar.Visible = false;
            progressBar.Style = ProgressBarStyle.Blocks;
            lblStatus.Text = "Trạng thái: Sẵn sàng";
        }
    }
}
