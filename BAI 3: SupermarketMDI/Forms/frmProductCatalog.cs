
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SupermarketMDI.Models;

namespace SupermarketMDI.Forms
{
    public class frmProductCatalog : Form
    {
        private TextBox txtId;
        private TextBox txtName;
        private TextBox txtPrice;
        private NumericUpDown numQuantity;
        private ComboBox cboCategory;
        private DataGridView dgvProduct;

        private BindingList<Product> products;
        private BindingSource source;

        private int nextProductNumber = 1;

        public frmProductCatalog()
        {
            InitializeComponent();
            InitializeData();
        }

        private void InitializeComponent()
        {
            Text = "Quản lý sản phẩm";
            Size = new Size(950, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;

            Label title = new Label();
            title.Text = "QUẢN LÝ SẢN PHẨM";
            title.Font = new Font("Arial", 18, FontStyle.Bold);
            title.AutoSize = true;
            title.Location = new Point(330, 20);

            Label lblId = new Label();
            lblId.Text = "Mã sản phẩm:";
            lblId.Location = new Point(30, 90);
            lblId.AutoSize = true;

            txtId = new TextBox();
            txtId.Location = new Point(140, 85);
            txtId.Width = 250;
            txtId.ReadOnly = true;

            Label lblName = new Label();
            lblName.Text = "Tên sản phẩm:";
            lblName.Location = new Point(30, 140);
            lblName.AutoSize = true;

            txtName = new TextBox();
            txtName.Location = new Point(140, 135);
            txtName.Width = 250;

            Label lblCategory = new Label();
            lblCategory.Text = "Danh mục:";
            lblCategory.Location = new Point(30, 190);
            lblCategory.AutoSize = true;

            cboCategory = new ComboBox();
            cboCategory.Location = new Point(140, 185);
            cboCategory.Width = 250;
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            cboCategory.Items.AddRange(new object[]
            {
                "Điện tử",
                "Gia dụng",
                "Thực phẩm",
                "Đồ uống"
            });

            cboCategory.SelectedIndex = 0;

            Label lblPrice = new Label();
            lblPrice.Text = "Đơn giá:";
            lblPrice.Location = new Point(470, 90);
            lblPrice.AutoSize = true;

            txtPrice = new TextBox();
            txtPrice.Location = new Point(570, 85);
            txtPrice.Width = 250;

            Label lblQuantity = new Label();
            lblQuantity.Text = "Số lượng:";
            lblQuantity.Location = new Point(470, 140);
            lblQuantity.AutoSize = true;

            numQuantity = new NumericUpDown();
            numQuantity.Location = new Point(570, 135);
            numQuantity.Width = 250;
            numQuantity.Minimum = 0;
            numQuantity.Maximum = 100000;

            Button btnAdd = new Button();
            btnAdd.Text = "Thêm";
            btnAdd.Location = new Point(470, 185);
            btnAdd.Size = new Size(100, 35);

            Button btnDelete = new Button();
            btnDelete.Text = "Xóa";
            btnDelete.Location = new Point(590, 185);
            btnDelete.Size = new Size(100, 35);

            Button btnClear = new Button();
            btnClear.Text = "Làm mới";
            btnClear.Location = new Point(710, 185);
            btnClear.Size = new Size(100, 35);

            dgvProduct = new DataGridView();
            dgvProduct.Location = new Point(30, 250);
            dgvProduct.Size = new Size(870, 280);
            dgvProduct.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvProduct.ReadOnly = true;
            dgvProduct.AllowUserToAddRows = false;
            dgvProduct.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvProduct.MultiSelect = false;
            dgvProduct.AutoGenerateColumns = false;

            dgvProduct.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductId",
                HeaderText = "Mã sản phẩm"
            });

            dgvProduct.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductName",
                HeaderText = "Tên sản phẩm"
            });

            dgvProduct.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Category",
                HeaderText = "Danh mục"
            });

            dgvProduct.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Price",
                HeaderText = "Đơn giá"
            });

            dgvProduct.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "Số lượng"
            });

            txtName.TextChanged += TxtName_TextChanged;

            btnAdd.Click += BtnAdd_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += (s, e) => ClearInput();

            dgvProduct.SelectionChanged += DgvProduct_SelectionChanged;

            Controls.Add(title);
            Controls.Add(lblId);
            Controls.Add(txtId);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblCategory);
            Controls.Add(cboCategory);
            Controls.Add(lblPrice);
            Controls.Add(txtPrice);
            Controls.Add(lblQuantity);
            Controls.Add(numQuantity);
            Controls.Add(btnAdd);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Controls.Add(dgvProduct);
        }

        private void InitializeData()
        {
            products = new BindingList<Product>();

            source = new BindingSource();
            source.DataSource = products;

            dgvProduct.DataSource = source;
        }

        private void TxtName_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtName.Text))
            {
                txtId.Text = "SP" + nextProductNumber.ToString("00");
            }
            else
            {
                txtId.Clear();
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            decimal price;

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm!");
                txtName.Focus();
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out price) || price <= 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ!");
                txtPrice.Focus();
                return;
            }

            Product p = new Product
            {
                ProductId = txtId.Text,
                ProductName = txtName.Text.Trim(),
                Category = cboCategory.Text,
                Price = price,
                Quantity = (int)numQuantity.Value
            };

            products.Add(p);

            nextProductNumber++;

            MessageBox.Show("Thêm sản phẩm thành công!");

            ClearInput();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProduct.CurrentRow == null ||
                dgvProduct.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!");
                return;
            }

            Product p =
                dgvProduct.CurrentRow.DataBoundItem as Product;

            if (p != null &&
                MessageBox.Show(
                    "Bạn có muốn xóa sản phẩm này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
            {
                products.Remove(p);

                MessageBox.Show("Xóa sản phẩm thành công!");

                ClearInput();
            }
        }

        private void DgvProduct_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProduct.CurrentRow == null ||
                dgvProduct.CurrentRow.DataBoundItem == null)
                return;

            Product p =
                dgvProduct.CurrentRow.DataBoundItem as Product;

            if (p != null)
            {
                txtId.Text = p.ProductId;
                txtName.Text = p.ProductName;
                cboCategory.Text = p.Category;
                txtPrice.Text = p.Price.ToString();

                numQuantity.Value = Math.Min(
                    numQuantity.Maximum,
                    p.Quantity);
            }
        }

        private void ClearInput()
        {
            txtId.Clear();
            txtName.Clear();
            txtPrice.Clear();
            numQuantity.Value = 0;
            cboCategory.SelectedIndex = 0;

            dgvProduct.ClearSelection();
        }
    }
}
