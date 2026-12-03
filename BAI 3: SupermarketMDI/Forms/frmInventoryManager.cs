
using System;
using System.Drawing;
using System.Windows.Forms;
using SupermarketMDI.Models;

namespace SupermarketMDI.Forms
{
    public class frmInventoryManager : Form
    {
        private ComboBox cboProduct;
        private ComboBox cboType;
        private NumericUpDown numQuantity;
        private DataGridView dgvInventory;

        public frmInventoryManager()
        {
            InitializeComponent();
            LoadProducts();

            SharedData.Products.ListChanged += Products_ListChanged;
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
            lblProduct.Text = "Sản phẩm:";
            lblProduct.Location = new Point(40, 100);
            lblProduct.AutoSize = true;

            cboProduct = new ComboBox();
            cboProduct.Location = new Point(130, 95);
            cboProduct.Width = 230;
            cboProduct.DropDownStyle = ComboBoxStyle.DropDownList;

            Label lblQuantity = new Label();
            lblQuantity.Text = "Số lượng:";
            lblQuantity.Location = new Point(390, 100);
            lblQuantity.AutoSize = true;

            numQuantity = new NumericUpDown();
            numQuantity.Location = new Point(470, 95);
            numQuantity.Width = 120;
            numQuantity.Minimum = 1;
            numQuantity.Maximum = 100000;

            Label lblType = new Label();
            lblType.Text = "Loại phiếu:";
            lblType.Location = new Point(620, 100);
            lblType.AutoSize = true;

            cboType = new ComboBox();
            cboType.Location = new Point(700, 95);
            cboType.Width = 180;
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.Items.AddRange(new object[]
            {
                "Nhập kho",
                "Xuất bán"
            });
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

            Controls.Add(title);
            Controls.Add(lblProduct);
            Controls.Add(cboProduct);
            Controls.Add(lblQuantity);
            Controls.Add(numQuantity);
            Controls.Add(lblType);
            Controls.Add(cboType);
            Controls.Add(btnAdd);
            Controls.Add(dgvInventory);
        }

        private void LoadProducts()
        {
            cboProduct.DataSource = null;
            cboProduct.DataSource = SharedData.Products;
            cboProduct.DisplayMember = "ProductName";
            cboProduct.ValueMember = "ProductId";
        }

        private void Products_ListChanged(
            object sender,
            System.ComponentModel.ListChangedEventArgs e)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                try
                {
                    Invoke(new Action(LoadProducts));
                }
                catch (ObjectDisposedException) { }
                catch (InvalidOperationException) { }
            }
            else
            {
                LoadProducts();
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            Product product = cboProduct.SelectedItem as Product;

            if (product == null)
            {
                MessageBox.Show("Vui lòng thêm và chọn sản phẩm trước!");
                return;
            }

            int quantity = (int)numQuantity.Value;
            string type = cboType.Text;

            if (type == "Xuất bán" && quantity > product.Quantity)
            {
                MessageBox.Show("Số lượng tồn kho không đủ để xuất bán!");
                return;
            }

            if (type == "Nhập kho")
            {
                product.Quantity += quantity;
            }
            else if (type == "Xuất bán")
            {
                product.Quantity -= quantity;

                SaleRecord sale = new SaleRecord
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Quantity = quantity,
                    UnitPrice = product.Price,
                    Date = DateTime.Now
                };

                SharedData.Sales.Add(sale);
            }

            InventoryRecord item = new InventoryRecord
            {
                ProductName = product.ProductName,
                Type = type,
                Quantity = quantity,
                Date = DateTime.Now
            };

            SharedData.Inventory.Add(item);

            dgvInventory.Rows.Add(
                item.ProductName,
                item.Type,
                item.Quantity,
                item.Date.ToString("dd/MM/yyyy HH:mm:ss"));

            SharedData.NotifyDataChanged();

            numQuantity.Value = 1;

            MessageBox.Show("Thêm phiếu thành công!");
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            SharedData.Products.ListChanged -= Products_ListChanged;
            base.OnFormClosed(e);
        }
    }
}
