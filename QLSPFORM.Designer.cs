namespace QuanLySanPham
{
    partial class QLSPFORM
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private Label label1, label2, label3, label4, label5, label6, label7;
        private TextBox txtMaSP, txtTenSP, txtLoaiSP, txtSoLuong, txtGia, txtThuocTinh;
        private Button btnthem, btnxoa, btnsua, btnluu, btnBack;
        private DataGridView dgvSanPham;
        private DataGridViewTextBoxColumn colMaSP, colTenSP, colGia, colDanhMuc, colThuocTinh, colSoLuong;

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();

            txtMaSP = new TextBox();
            txtTenSP = new TextBox();
            txtLoaiSP = new TextBox();
            txtSoLuong = new TextBox();
            txtGia = new TextBox();
            txtThuocTinh = new TextBox();

            btnthem = new Button();
            btnxoa = new Button();
            btnsua = new Button();
            btnluu = new Button();
            btnBack = new Button();

            dgvSanPham = new DataGridView();
            colMaSP = new DataGridViewTextBoxColumn();
            colTenSP = new DataGridViewTextBoxColumn();
            colGia = new DataGridViewTextBoxColumn();
            colDanhMuc = new DataGridViewTextBoxColumn();
            colThuocTinh = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)dgvSanPham).BeginInit();
            SuspendLayout();

            // label1 - title
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 28.2F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(220, 9);
            label1.Text = "Quản Lý Sản Phẩm";

            // label2
            label2.Location = new Point(37, 80);
            label2.Text = "Mã SP";
            label2.AutoSize = true;

            // label3
            label3.Location = new Point(37, 119);
            label3.Text = "Tên SP";
            label3.AutoSize = true;

            // label4
            label4.Location = new Point(37, 161);
            label4.Text = "Danh mục";
            label4.AutoSize = true;

            // label5
            label5.Location = new Point(37, 199);
            label5.Text = "Giá";
            label5.AutoSize = true;

            // label6
            label6.Location = new Point(37, 240);
            label6.Text = "Số Lượng";
            label6.AutoSize = true;

            // label7
            label7.Location = new Point(37, 281);
            label7.Text = "Thuộc Tính";
            label7.AutoSize = true;

            // txtMaSP
            txtMaSP.Location = new Point(136, 77);
            txtMaSP.Size = new Size(200, 27);

            // txtTenSP
            txtTenSP.Location = new Point(136, 112);
            txtTenSP.Size = new Size(200, 27);

            // txtLoaiSP
            txtLoaiSP.Location = new Point(136, 154);
            txtLoaiSP.Size = new Size(200, 27);

            // txtGia
            txtGia.Location = new Point(136, 196);
            txtGia.Size = new Size(200, 27);

            // txtSoLuong
            txtSoLuong.Location = new Point(136, 237);
            txtSoLuong.Size = new Size(200, 27);

            // txtThuocTinh
            txtThuocTinh.Location = new Point(136, 281);
            txtThuocTinh.Size = new Size(200, 27);

            // btnthem
            btnthem.Location = new Point(380, 77);
            btnthem.Size = new Size(100, 35);
            btnthem.Text = "Thêm";
            btnthem.BackColor = Color.SteelBlue;
            btnthem.ForeColor = Color.White;
            btnthem.FlatStyle = FlatStyle.Flat;
            btnthem.Click += btnthem_Click;

            // btnxoa
            btnxoa.Location = new Point(380, 118);
            btnxoa.Size = new Size(100, 35);
            btnxoa.Text = "Xóa";
            btnxoa.BackColor = Color.SteelBlue;
            btnxoa.ForeColor = Color.White;
            btnxoa.FlatStyle = FlatStyle.Flat;
            btnxoa.Click += btnxoa_Click;

            // btnsua
            btnsua.Location = new Point(380, 159);
            btnsua.Size = new Size(100, 35);
            btnsua.Text = "Sửa";
            btnsua.BackColor = Color.SteelBlue;
            btnsua.ForeColor = Color.White;
            btnsua.FlatStyle = FlatStyle.Flat;
            btnsua.Click += btnsua_Click;

            // btnluu
            btnluu.Location = new Point(380, 200);
            btnluu.Size = new Size(100, 35);
            btnluu.Text = "Lưu";
            btnluu.BackColor = Color.SteelBlue;
            btnluu.ForeColor = Color.White;
            btnluu.FlatStyle = FlatStyle.Flat;

            // btnBack
            btnBack.Location = new Point(380, 241);
            btnBack.Size = new Size(100, 35);
            btnBack.Text = "Back";
            btnBack.BackColor = Color.Gray;
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Click += btnBack_Click;

            // dgvSanPham
            dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSanPham.Location = new Point(12, 330);
            dgvSanPham.Size = new Size(760, 200);
            dgvSanPham.Columns.AddRange(new DataGridViewColumn[] {
                colMaSP, colTenSP, colGia, colDanhMuc, colThuocTinh, colSoLuong });

            // colMaSP
            colMaSP.HeaderText = "Mã SP";
            colMaSP.DataPropertyName = "MaSP";
            colMaSP.Width = 80;

            // colTenSP
            colTenSP.HeaderText = "Tên SP";
            colTenSP.DataPropertyName = "TenSP";

            // colGia
            colGia.HeaderText = "Giá";
            colGia.DataPropertyName = "Gia";

            // colDanhMuc
            colDanhMuc.HeaderText = "Danh Mục";
            colDanhMuc.DataPropertyName = "DanhMuc";

            // colThuocTinh
            colThuocTinh.HeaderText = "Thuộc Tính";
            colThuocTinh.DataPropertyName = "MoTa";

            // colSoLuong
            colSoLuong.HeaderText = "Số Lượng";
            colSoLuong.DataPropertyName = "SoLuongTon";

            // Form
            ClientSize = new Size(800, 550);
            Controls.AddRange(new Control[] {
                label1,label2,label3,label4,label5,label6,label7,
                txtMaSP,txtTenSP,txtLoaiSP,txtGia,txtSoLuong,txtThuocTinh,
                btnthem,btnxoa,btnsua,btnluu,btnBack,
                dgvSanPham
            });
            Name = "QLSPFORM";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Sản Phẩm";
            Load += QLSPFORM_Load_1;

            ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
