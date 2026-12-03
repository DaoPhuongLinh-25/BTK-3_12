
using System;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using InventoryManager.Models;

namespace InventoryManager.Forms
{
    public class frmInventoryManager : Form
    {
        TextBox txtProductId, txtProductName, txtPrice;
        ComboBox cboCategory;
        NumericUpDown numQuantity;
        PictureBox picProductImage;

        Button btnChooseImage, btnAdd, btnUpdate, btnDelete, btnClear;

        DataGridView dgvProducts;

        MenuStrip menuStrip;
        ToolStrip toolStrip;
        StatusStrip statusStrip;

        ToolStripStatusLabel lblTotalQuantity;
        ToolStripStatusLabel lblTotalValue;
        ToolStripStatusLabel lblTime;

        ErrorProvider errorProvider;

        BindingList<Product> productList;
        BindingSource bindingSource;

        Product selectedProduct;
        string selectedImagePath = "";

        int nextProductNumber = 1;
        bool isClearing = false;
        bool allowClose = false;

        System.Windows.Forms.Timer timer;

        public frmInventoryManager()
        {
            InitializeForm();
            InitializeData();
            LoadCategories();
            ConfigureGrid();
            ConnectEvents();
            UpdateStatus();
            StartClock();

            txtProductId.Text = GenerateProductId();
        }

        void InitializeForm()
        {
            Text = "QUẢN LÝ KHO VÀ XUẤT BÁO CÁO";
            Size = new Size(1100, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            CreateMenu();
            CreateToolStrip();
            CreateStatusStrip();

            Label title = new Label();
            title.Text = "QUẢN LÝ KHO HÀNG";
            title.Font = new Font("Arial", 20, FontStyle.Bold);
            title.ForeColor = Color.DarkBlue;
            title.Location = new Point(350, 75);
            title.Size = new Size(450, 40);
            Controls.Add(title);

            GroupBox group = new GroupBox();
            group.Text = "THÔNG TIN SẢN PHẨM";
            group.Location = new Point(30, 130);
            group.Size = new Size(1020, 250);
            Controls.Add(group);

            AddLabel(group, "Mã sản phẩm:", 30, 35);
            txtProductId = AddTextBox(group, 150, 32, true);

            AddLabel(group, "Tên sản phẩm:", 30, 85);
            txtProductName = AddTextBox(group, 150, 82, false);

            AddLabel(group, "Loại sản phẩm:", 30, 135);
            cboCategory = new ComboBox();
            cboCategory.Location = new Point(150, 132);
            cboCategory.Size = new Size(250, 25);
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            group.Controls.Add(cboCategory);

            AddLabel(group, "Đơn giá:", 480, 35);
            txtPrice = AddTextBox(group, 590, 32, false);

            AddLabel(group, "Số lượng:", 480, 85);
            numQuantity = new NumericUpDown();
            numQuantity.Location = new Point(590, 82);
            numQuantity.Size = new Size(250, 25);
            numQuantity.Maximum = 100000;
            group.Controls.Add(numQuantity);

            AddLabel(group, "Hình ảnh:", 480, 135);
            picProductImage = new PictureBox();
            picProductImage.Location = new Point(590, 125);
            picProductImage.Size = new Size(130, 100);
            picProductImage.BorderStyle = BorderStyle.FixedSingle;
            picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
            group.Controls.Add(picProductImage);

            btnChooseImage = CreateButton("Chọn ảnh", 750, 155, 100);
            group.Controls.Add(btnChooseImage);

            btnAdd = CreateButton("Thêm mới", 30, 400, 120);
            btnUpdate = CreateButton("Cập nhật", 180, 400, 120);
            btnDelete = CreateButton("Xóa", 330, 400, 120);
            btnClear = CreateButton("Làm mới", 480, 400, 120);

            Controls.AddRange(new Control[]
            {
                btnAdd, btnUpdate, btnDelete, btnClear
            });

            dgvProducts = new DataGridView();
            dgvProducts.Location = new Point(30, 455);
            dgvProducts.Size = new Size(1020, 270);
            Controls.Add(dgvProducts);

            errorProvider = new ErrorProvider();
            errorProvider.ContainerControl = this;
        }

        TextBox AddTextBox(Control parent, int x, int y, bool readOnly)
        {
            TextBox txt = new TextBox();
            txt.Location = new Point(x, y);
            txt.Size = new Size(250, 25);
            txt.ReadOnly = readOnly;
            parent.Controls.Add(txt);
            return txt;
        }

        void AddLabel(Control parent, string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(110, 25);
            parent.Controls.Add(lbl);
        }

        Button CreateButton(string text, int x, int y, int width)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(width, 40);
            btn.BackColor = Color.LightSteelBlue;
            return btn;
        }

        void CreateMenu()
        {
            menuStrip = new MenuStrip();

            ToolStripMenuItem system = new ToolStripMenuItem("System");
            ToolStripMenuItem open = new ToolStripMenuItem("Open File");
            ToolStripMenuItem save = new ToolStripMenuItem("Save Report");
            ToolStripMenuItem exit = new ToolStripMenuItem("Exit");

            open.Click += (s, e) => ImportCSV();
            save.Click += (s, e) => ExportCSV();
            exit.Click += (s, e) => Close();

            system.DropDownItems.Add(open);
            system.DropDownItems.Add(save);
            system.DropDownItems.Add(new ToolStripSeparator());
            system.DropDownItems.Add(exit);

            ToolStripMenuItem tools = new ToolStripMenuItem("Tools");

            ToolStripMenuItem import = new ToolStripMenuItem("Import CSV");
            ToolStripMenuItem export = new ToolStripMenuItem("Export CSV");

            import.Click += (s, e) => ImportCSV();
            export.Click += (s, e) => ExportCSV();

            tools.DropDownItems.Add(import);
            tools.DropDownItems.Add(export);

            menuStrip.Items.Add(system);
            menuStrip.Items.Add(tools);

            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
        }

        void CreateToolStrip()
        {
            toolStrip = new ToolStrip();

            AddToolButton("📂 Open", () => ImportCSV());
            AddToolButton("💾 Save", () => ExportCSV());
            AddToolButton("📥 Import", () => ImportCSV());
            AddToolButton("📤 Export", () => ExportCSV());
            AddToolButton("❌ Exit", () => Close());

            Controls.Add(toolStrip);
        }

        void AddToolButton(string text, Action action)
        {
            ToolStripButton btn = new ToolStripButton(text);
            btn.Click += (s, e) => action();
            toolStrip.Items.Add(btn);
        }

        void CreateStatusStrip()
        {
            statusStrip = new StatusStrip();

            lblTotalQuantity = new ToolStripStatusLabel();
            lblTotalValue = new ToolStripStatusLabel();
            lblTime = new ToolStripStatusLabel();

            statusStrip.Items.Add(lblTotalQuantity);
            statusStrip.Items.Add(new ToolStripStatusLabel("|"));
            statusStrip.Items.Add(lblTotalValue);
            statusStrip.Items.Add(new ToolStripStatusLabel("|"));
            statusStrip.Items.Add(lblTime);

            Controls.Add(statusStrip);
        }

        void InitializeData()
        {
            productList = new BindingList<Product>();
            bindingSource = new BindingSource();
            bindingSource.DataSource = productList;

            productList.ListChanged += (s, e) => UpdateStatus();
        }

        void LoadCategories()
        {
            cboCategory.Items.AddRange(new string[]
            {
                "Máy tính", "Điện thoại", "Máy in",
                "Thiết bị mạng", "Phụ kiện"
            });

            cboCategory.SelectedIndex = -1;
        }

        void ConfigureGrid()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            AddColumn("ProductId", "Mã sản phẩm", 15);
            AddColumn("ProductName", "Tên sản phẩm", 22);
            AddColumn("Category", "Loại sản phẩm", 18);
            AddColumn("Price", "Đơn giá", 15);
            AddColumn("Quantity", "Số lượng", 12);
            AddColumn("ImagePath", "Tên file ảnh", 18);

            dgvProducts.Columns["Price"].DefaultCellStyle.Format = "N0";

            dgvProducts.DataSource = bindingSource;
        }

        void AddColumn(string property, string header, float weight)
        {
            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.Name = property;
            col.DataPropertyName = property;
            col.HeaderText = header;
            col.FillWeight = weight;
            dgvProducts.Columns.Add(col);
        }

        void ConnectEvents()
        {
            btnChooseImage.Click += (s, e) => ChooseImage();
            btnAdd.Click += (s, e) => AddProduct();
            btnUpdate.Click += (s, e) => UpdateProduct();
            btnDelete.Click += (s, e) => DeleteProduct();
            btnClear.Click += (s, e) => ClearInput();

            dgvProducts.SelectionChanged += (s, e) => SelectProduct();

            FormClosing += (s, e) =>
            {
                if (allowClose) return;

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn thoát chương trình?",
                    "Xác nhận thoát",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    allowClose = true;
                    timer.Stop();
                }
                else
                {
                    e.Cancel = true;
                }
            };
        }

        string GenerateProductId()
        {
            return "SP" + nextProductNumber.ToString("D3");
        }

        bool ValidateInput()
        {
            errorProvider.Clear();
            bool valid = true;
            decimal price;

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errorProvider.SetError(txtProductName, "Vui lòng nhập tên sản phẩm!");
                valid = false;
            }

            if (cboCategory.SelectedIndex == -1)
            {
                errorProvider.SetError(cboCategory, "Vui lòng chọn loại sản phẩm!");
                valid = false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(),
                NumberStyles.Number, CultureInfo.CurrentCulture, out price)
                || price < 0)
            {
                errorProvider.SetError(txtPrice, "Đơn giá không hợp lệ!");
                valid = false;
            }

            return valid;
        }

        void ChooseImage()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                dialog.Title = "Chọn ảnh sản phẩm";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (Image img = Image.FromFile(dialog.FileName))
                        {
                            picProductImage.Image = new Bitmap(img);
                        }

                        selectedImagePath = dialog.FileName;
                    }
                    catch
                    {
                        MessageBox.Show("Không thể mở file ảnh!");
                    }
                }
            }
        }

        void AddProduct()
        {
            if (!ValidateInput()) return;

            Product p = new Product();

            p.ProductId = GenerateProductId();
            p.ProductName = txtProductName.Text.Trim();
            p.Category = cboCategory.Text;
            p.Price = decimal.Parse(txtPrice.Text.Trim(), CultureInfo.CurrentCulture);
            p.Quantity = (int)numQuantity.Value;
            p.ImagePath = selectedImagePath;

            productList.Add(p);
            nextProductNumber++;

            MessageBox.Show("Thêm sản phẩm thành công!");

            ClearInput();
        }

        void SelectProduct()
        {
            if (dgvProducts.SelectedRows.Count == 0) return;

            selectedProduct = dgvProducts.SelectedRows[0].DataBoundItem as Product;

            if (selectedProduct == null) return;

            txtProductId.Text = selectedProduct.ProductId;
            txtProductName.Text = selectedProduct.ProductName;
            cboCategory.SelectedItem = selectedProduct.Category;
            txtPrice.Text = selectedProduct.Price.ToString(CultureInfo.CurrentCulture);
            numQuantity.Value = Math.Min(numQuantity.Maximum, selectedProduct.Quantity);

            selectedImagePath = selectedProduct.ImagePath ?? "";

            ShowImage(selectedImagePath);
        }

        void ShowImage(string path)
        {
            if (picProductImage.Image != null)
            {
                Image old = picProductImage.Image;
                picProductImage.Image = null;
                old.Dispose();
            }

            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                using (Image img = Image.FromFile(path))
                {
                    picProductImage.Image = new Bitmap(img);
                }
            }
        }

        void UpdateProduct()
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật!");
                return;
            }

            if (!ValidateInput()) return;

            selectedProduct.ProductName = txtProductName.Text.Trim();
            selectedProduct.Category = cboCategory.Text;
            selectedProduct.Price = decimal.Parse(txtPrice.Text.Trim(), CultureInfo.CurrentCulture);
            selectedProduct.Quantity = (int)numQuantity.Value;
            selectedProduct.ImagePath = selectedImagePath;

            bindingSource.ResetCurrentItem();

            MessageBox.Show("Cập nhật thành công!");
            ClearInput();
        }

        void DeleteProduct()
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sản phẩm này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                productList.Remove(selectedProduct);
                MessageBox.Show("Xóa sản phẩm thành công!");
                ClearInput();
            }
        }

        void ClearInput()
        {
            isClearing = true;
            selectedProduct = null;

            txtProductId.Text = GenerateProductId();
            txtProductName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;

            selectedImagePath = "";
            ShowImage("");

            errorProvider.Clear();

            dgvProducts.ClearSelection();
            dgvProducts.CurrentCell = null;

            isClearing = false;
        }

        void ImportCSV()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "CSV Files|*.csv";
                dialog.Title = "Chọn file CSV";

                if (dialog.ShowDialog() != DialogResult.OK) return;

                try
                {
                    var lines = File.ReadAllLines(dialog.FileName, Encoding.UTF8);

                    productList.Clear();

                    foreach (string line in lines.Skip(1))
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        string[] parts = line.Split(',');

                        if (parts.Length < 6) continue;

                        Product p = new Product();

                        p.ProductId = parts[0];
                        p.ProductName = parts[1];
                        p.Category = parts[2];
                        p.Price = decimal.Parse(parts[3], CultureInfo.InvariantCulture);
                        p.Quantity = int.Parse(parts[4]);
                        p.ImagePath = parts[5];

                        productList.Add(p);
                    }

                    nextProductNumber = productList.Count + 1;

                    MessageBox.Show("Nhập dữ liệu thành công!");
                    ClearInput();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi đọc file: " + ex.Message);
                }
            }
        }

        void ExportCSV()
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV Files|*.csv";
                dialog.Title = "Lưu báo cáo kho";
                dialog.FileName = "BaoCaoKho.csv";

                if (dialog.ShowDialog() != DialogResult.OK) return;

                try
                {
                    StringBuilder sb = new StringBuilder();

                    sb.AppendLine("ProductId,ProductName,Category,Price,Quantity,ImagePath");

                    foreach (Product p in productList)
                    {
                        sb.AppendLine(string.Join(",",
                            CsvEscape(p.ProductId),
                            CsvEscape(p.ProductName),
                            CsvEscape(p.Category),
                            p.Price.ToString(CultureInfo.InvariantCulture),
                            p.Quantity.ToString(),
                            CsvEscape(p.ImagePath)
                        ));
                    }

                    File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(true));

                    MessageBox.Show("Xuất báo cáo thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi lưu file: " + ex.Message);
                }
            }
        }

        string CsvEscape(string value)
        {
            value = value ?? "";
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        void UpdateStatus()
        {
            if (productList == null) return;

            int totalQuantity = 0;
            decimal totalValue = 0;

            foreach (Product p in productList)
            {
                totalQuantity += p.Quantity;
                totalValue += p.Price * p.Quantity;
            }

            lblTotalQuantity.Text = "Tổng số lượng: " + totalQuantity;
            lblTotalValue.Text = "Tổng giá trị kho: " + totalValue.ToString("N0") + "đ";
        }

        void StartClock()
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;

            timer.Tick += (s, e) =>
            {
                lblTime.Text = "Thời gian: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            };

            timer.Start();
        }
    }
}
