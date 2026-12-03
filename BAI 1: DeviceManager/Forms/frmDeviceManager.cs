
using System;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;
using System.Globalization;
using DeviceManager.Models;

namespace DeviceManager.Forms
{
    public class frmDeviceManager : Form
    {
        TextBox txtDeviceId;
        TextBox txtDeviceName;
        TextBox txtPrice;

        ComboBox cboCategory;
        NumericUpDown numQuantity;

        DataGridView dgvDevices;

        Button btnAdd;
        Button btnUpdate;
        Button btnDelete;
        Button btnClear;

        ErrorProvider errorProvider;

        BindingList<Device> deviceList;
        BindingSource bindingSource;

        Device selectedDevice = null;

        int nextDeviceNumber = 1;
        bool isClearing = false;

        public frmDeviceManager()
        {
            InitializeForm();
            InitializeData();
            LoadCategories();
            ConfigureGrid();

            txtDeviceId.Text = GenerateDeviceId();

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;

            dgvDevices.SelectionChanged += dgvDevices_SelectionChanged;
        }

        // ================= GIAO DIỆN =================

        void InitializeForm()
        {
            Text = "QUẢN LÝ DANH MỤC THIẾT BỊ ĐIỆN TỬ";
            Size = new Size(1000, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            Label lblTitle = new Label();
            lblTitle.Text = "QUẢN LÝ THIẾT BỊ ĐIỆN TỬ";
            lblTitle.Font = new Font("Arial", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(250, 20);
            lblTitle.Size = new Size(550, 40);
            Controls.Add(lblTitle);

            GroupBox groupInput = new GroupBox();
            groupInput.Text = "THÔNG TIN THIẾT BỊ";
            groupInput.Location = new Point(30, 80);
            groupInput.Size = new Size(920, 190);
            Controls.Add(groupInput);

            // Mã thiết bị
            AddLabel(groupInput, "Mã thiết bị:", 30, 35);

            txtDeviceId = new TextBox();
            txtDeviceId.Location = new Point(150, 32);
            txtDeviceId.Size = new Size(250, 25);
            txtDeviceId.ReadOnly = true;
            groupInput.Controls.Add(txtDeviceId);

            // Tên thiết bị
            AddLabel(groupInput, "Tên thiết bị:", 30, 80);

            txtDeviceName = new TextBox();
            txtDeviceName.Location = new Point(150, 77);
            txtDeviceName.Size = new Size(250, 25);
            groupInput.Controls.Add(txtDeviceName);

            // Loại thiết bị
            AddLabel(groupInput, "Loại thiết bị:", 480, 35);

            cboCategory = new ComboBox();
            cboCategory.Location = new Point(600, 32);
            cboCategory.Size = new Size(250, 25);
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            groupInput.Controls.Add(cboCategory);

            // Đơn giá
            AddLabel(groupInput, "Đơn giá:", 480, 80);

            txtPrice = new TextBox();
            txtPrice.Location = new Point(600, 77);
            txtPrice.Size = new Size(250, 25);
            groupInput.Controls.Add(txtPrice);

            // Số lượng
            AddLabel(groupInput, "Số lượng:", 30, 130);

            numQuantity = new NumericUpDown();
            numQuantity.Location = new Point(150, 127);
            numQuantity.Size = new Size(250, 25);
            numQuantity.Minimum = 0;
            numQuantity.Maximum = 100000;
            groupInput.Controls.Add(numQuantity);

            // Các nút chức năng
            btnAdd = CreateButton("Thêm mới", 30, 290);
            btnUpdate = CreateButton("Cập nhật", 180, 290);
            btnDelete = CreateButton("Xóa", 330, 290);
            btnClear = CreateButton("Làm mới", 480, 290);

            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);

            // DataGridView
            dgvDevices = new DataGridView();
            dgvDevices.Location = new Point(30, 350);
            dgvDevices.Size = new Size(920, 280);

            Controls.Add(dgvDevices);

            // ErrorProvider
            errorProvider = new ErrorProvider();
            errorProvider.ContainerControl = this;
        }

        void AddLabel(Control parent, string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(110, 25);
            parent.Controls.Add(lbl);
        }

        Button CreateButton(string text, int x, int y)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(120, 40);
            btn.BackColor = Color.LightSteelBlue;

            return btn;
        }

        // ================= DATA BINDING =================

        void InitializeData()
        {
            deviceList = new BindingList<Device>();

            bindingSource = new BindingSource();
            bindingSource.DataSource = deviceList;
        }

        void LoadCategories()
        {
            cboCategory.Items.AddRange(new string[]
            {
                "Máy tính",
                "Điện thoại",
                "Máy in",
                "Thiết bị mạng",
                "Phụ kiện"
            });

            cboCategory.SelectedIndex = -1;
        }

        // ================= DATAGRIDVIEW =================

        void ConfigureGrid()
        {
            dgvDevices.AutoGenerateColumns = false;

            dgvDevices.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvDevices.MultiSelect = false;
            dgvDevices.ReadOnly = true;
            dgvDevices.AllowUserToAddRows = false;
            dgvDevices.RowHeadersVisible = false;

            dgvDevices.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvDevices.BackgroundColor = Color.White;
            dgvDevices.AllowUserToResizeRows = false;

            AddColumn("DeviceId", "Mã thiết bị", 15);
            AddColumn("DeviceName", "Tên thiết bị", 25);
            AddColumn("Category", "Loại thiết bị", 20);
            AddColumn("Price", "Đơn giá", 20);
            AddColumn("Quantity", "Số lượng", 15);

            dgvDevices.Columns["Price"]
                .DefaultCellStyle.Format = "N0";

            dgvDevices.DataSource = bindingSource;
        }

        void AddColumn(string property, string header, float weight)
        {
            DataGridViewTextBoxColumn col =
                new DataGridViewTextBoxColumn();

            col.Name = property;
            col.DataPropertyName = property;
            col.HeaderText = header;
            col.FillWeight = weight;

            dgvDevices.Columns.Add(col);
        }

        // ================= TẠO MÃ THIẾT BỊ =================

        string GenerateDeviceId()
        {
            return "TB" + nextDeviceNumber.ToString("D3");
        }

        // ================= KIỂM TRA DỮ LIỆU =================

        bool ValidateInput()
        {
            errorProvider.Clear();

            bool valid = true;
            decimal price;

            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                errorProvider.SetError(
                    txtDeviceName,
                    "Vui lòng nhập tên thiết bị!"
                );

                valid = false;
            }

            if (cboCategory.SelectedIndex == -1)
            {
                errorProvider.SetError(
                    cboCategory,
                    "Vui lòng chọn loại thiết bị!"
                );

                valid = false;
            }

            if (!decimal.TryParse(
                txtPrice.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out price) || price < 0)
            {
                errorProvider.SetError(
                    txtPrice,
                    "Đơn giá phải là số hợp lệ và không nhỏ hơn 0!"
                );

                valid = false;
            }

            return valid;
        }

        // ================= THÊM THIẾT BỊ =================

        void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            decimal price = decimal.Parse(
                txtPrice.Text.Trim(),
                CultureInfo.CurrentCulture
            );

            Device device = new Device();

            device.DeviceId = GenerateDeviceId();
            device.DeviceName = txtDeviceName.Text.Trim();
            device.Category = cboCategory.Text;
            device.Price = price;
            device.Quantity = (int)numQuantity.Value;

            deviceList.Add(device);

            nextDeviceNumber++;

            MessageBox.Show(
                "Thêm thiết bị thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            ClearInput();
        }

        // ================= CHỌN DÒNG =================

        void dgvDevices_SelectionChanged(object sender, EventArgs e)
        {
            if (isClearing)
                return;

            if (dgvDevices.SelectedRows.Count == 0)
                return;

            selectedDevice =
                dgvDevices.SelectedRows[0].DataBoundItem as Device;

            if (selectedDevice == null)
                return;

            txtDeviceId.Text = selectedDevice.DeviceId;
            txtDeviceName.Text = selectedDevice.DeviceName;

            cboCategory.SelectedItem = selectedDevice.Category;

            txtPrice.Text = selectedDevice.Price.ToString(
                CultureInfo.CurrentCulture
            );

            numQuantity.Value = selectedDevice.Quantity;

            errorProvider.Clear();
        }

        // ================= CẬP NHẬT =================

        void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedDevice == null)
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần cập nhật!");
                return;
            }

            if (!ValidateInput())
                return;

            selectedDevice.DeviceName = txtDeviceName.Text.Trim();
            selectedDevice.Category = cboCategory.Text;

            selectedDevice.Price = decimal.Parse(
                txtPrice.Text.Trim(),
                CultureInfo.CurrentCulture
            );

            selectedDevice.Quantity = (int)numQuantity.Value;

            bindingSource.ResetCurrentItem();

            MessageBox.Show("Cập nhật thiết bị thành công!");

            ClearInput();
        }

        // ================= XÓA =================

        void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedDevice == null)
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa thiết bị này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                deviceList.Remove(selectedDevice);

                MessageBox.Show("Xóa thiết bị thành công!");

                ClearInput();
            }
        }

        // ================= LÀM MỚI =================

        void btnClear_Click(object sender, EventArgs e)
        {
            ClearInput();
        }

        void ClearInput()
        {
            isClearing = true;

            selectedDevice = null;

            txtDeviceId.Text = GenerateDeviceId();
            txtDeviceName.Clear();

            cboCategory.SelectedIndex = -1;

            txtPrice.Clear();

            numQuantity.Value = 0;

            errorProvider.Clear();

            dgvDevices.ClearSelection();
            dgvDevices.CurrentCell = null;

            isClearing = false;
        }
    }
}
