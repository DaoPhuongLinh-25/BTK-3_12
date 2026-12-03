
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SupermarketMDI.Forms
{
    public class frmInventoryManager : Form
    {
        private TextBox txtProduct;
        private ComboBox cboType;
        private NumericUpDown numQuantity;
        private DataGridView dgvInventory;
        private BindingList<InventoryItem> inventory;

        public frmInventoryManager()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Quản lý nhập xuất";
            Size = new Size(950, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;

            Label title = new Label();
            title.Text = "QUẢN LÝ NHẬP XUẤT KHO";
            title.Font = new Font("Arial", 18, FontStyle.Bold);
            title.AutoSize = true;
            title.Location = new Point(280, 25);

            Label lblProduct = new Label();
            lblProduct.Text = "Tên sản phẩm:";
            lblProduct.Location = new Point(40, 100);
            lblProduct.AutoSize = true;

            txtProduct = new TextBox();
            txtProduct.Location = new Point(160, 95);
            txtProduct.Width = 200;

            Label lblQuantity = new Label();
            lblQuantity.Text = "Số lượng:";
            lblQuantity.Location = new Point(400, 100);
            lblQuantity.AutoSize = true;

            numQuantity = new NumericUpDown();
            numQuantity.Location = new Point(490, 95);
            numQuantity.Width = 120;
            numQuantity.Minimum = 1;
            numQuantity.Maximum = 100000;

            Label lblType = new Label();
            lblType.Text = "Loại phiếu:";
            lblType.Location = new Point(650, 100);
            lblType.AutoSize = true;

            cboType = new ComboBox();
            cboType.Location = new Point(730, 95);
            cboType.Width = 150;
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.Items.AddRange(new object[] { "Nhập kho", "Xuất kho" });
            cboType.SelectedIndex = 0;

            Button btnAdd = new Button();
            btnAdd.Text = "Thêm phiếu";
            btnAdd.Location = new Point(40, 155);
            btnAdd.Size = new Size(120, 35);
            btnAdd.Click += BtnAdd_Click;

            dgvInventory = new DataGridView();
            dgvInventory.Location = new Point(40, 220);
            dgvInventory.Size = new Size(850, 300);
            dgvInventory.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventory.AllowUserToAddRows = false;
            dgvInventory.ReadOnly = true;
            dgvInventory.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvInventory.Columns.Add("Product", "Sản phẩm");
            dgvInventory.Columns.Add("Type", "Loại giao dịch");
            dgvInventory.Columns.Add("Quantity", "Số lượng");
            dgvInventory.Columns.Add("Date", "Thời gian");

            inventory = new BindingList<InventoryItem>();

            Controls.Add(title);
            Controls.Add(lblProduct);
            Controls.Add(txtProduct);
            Controls.Add(lblQuantity);
            Controls.Add(numQuantity);
            Controls.Add(lblType);
            Controls.Add(cboType);
            Controls.Add(btnAdd);
            Controls.Add(dgvInventory);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProduct.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm!");
                txtProduct.Focus();
                return;
            }

            InventoryItem item = new InventoryItem
            {
                ProductName = txtProduct.Text.Trim(),
                Type = cboType.Text,
                Quantity = (int)numQuantity.Value,
                Date = DateTime.Now
            };

            inventory.Add(item);

            dgvInventory.Rows.Add(
                item.ProductName,
                item.Type,
                item.Quantity,
                item.Date.ToString("dd/MM/yyyy HH:mm:ss"));

            txtProduct.Clear();
            numQuantity.Value = 1;

            MessageBox.Show("Thêm phiếu thành công!");
        }

        private class InventoryItem
        {
            public string ProductName { get; set; }
            public string Type { get; set; }
            public int Quantity { get; set; }
            public DateTime Date { get; set; }
        }
    }
}
