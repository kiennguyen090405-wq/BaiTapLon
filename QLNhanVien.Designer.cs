namespace BAITAPLON
{
    partial class QLNhanVien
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

        private void InitializeComponent()
        {
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();
            this.label4 = new Label();
            this.label5 = new Label();
            this.label6 = new Label();
            this.label7 = new Label();
            this.label8 = new Label();
            this.txtMaNV = new TextBox();
            this.txtTenNV = new TextBox();
            this.txtSDT = new TextBox();
            this.txtEmail = new TextBox();
            this.cboChucVu = new ComboBox();
            this.cboNgay = new ComboBox();
            this.cboThang = new ComboBox();
            this.cboNam = new ComboBox();
            this.cboHeSoLuong = new ComboBox();
            this.dgvNV = new DataGridView();
            this.txtNV = new Label();
            this.btnThem = new Button();
            this.btnXoa = new Button();
            this.btnSua = new Button();
            this.btnLuu = new Button();
            this.btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNV)).BeginInit();
            this.SuspendLayout();
            // 
            // label1 - Title
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.label1.ForeColor = Color.Navy;
            this.label1.Location = new Point(450, 9);
            this.label1.Name = "label1";
            this.label1.Size = new Size(320, 46);
            this.label1.Text = "QUẢN LÝ NHÂN VIÊN";
            // 
            // label2 -> 8
            // 
            this.label2.Location = new Point(14, 88);
            this.label2.Size = new Size(110, 23);
            this.label2.Text = "Mã Nhân Viên";

            this.label3.Location = new Point(14, 128);
            this.label3.Size = new Size(110, 23);
            this.label3.Text = "Tên Nhân Viên";

            this.label4.Location = new Point(14, 168);
            this.label4.Size = new Size(110, 23);
            this.label4.Text = "Số Điện Thoại";

            this.label5.Location = new Point(14, 208);
            this.label5.Size = new Size(110, 23);
            this.label5.Text = "Email";

            this.label6.Location = new Point(14, 248);
            this.label6.Size = new Size(110, 23);
            this.label6.Text = "Chức Vụ";

            this.label7.Location = new Point(14, 288);
            this.label7.Size = new Size(110, 23);
            this.label7.Text = "Ngày Vào Làm";

            this.label8.Location = new Point(14, 328);
            this.label8.Size = new Size(110, 23);
            this.label8.Text = "Hệ Số Lương";
            // 
            // Textbox & Combobox
            // 
            this.txtMaNV.Location = new Point(134, 88);
            this.txtMaNV.Size = new Size(180, 27);

            this.txtTenNV.Location = new Point(134, 128);
            this.txtTenNV.Size = new Size(180, 27);

            this.txtSDT.Location = new Point(134, 168);
            this.txtSDT.Size = new Size(180, 27);

            this.txtEmail.Location = new Point(134, 208);
            this.txtEmail.Size = new Size(180, 27);

            this.cboChucVu.Location = new Point(134, 248);
            this.cboChucVu.Size = new Size(180, 28);

            this.cboNgay.Location = new Point(134, 288);
            this.cboNgay.Size = new Size(60, 28);

            this.cboThang.Location = new Point(199, 288);
            this.cboThang.Size = new Size(60, 28);

            this.cboNam.Location = new Point(264, 288);
            this.cboNam.Size = new Size(80, 28);

            this.cboHeSoLuong.Location = new Point(134, 328);
            this.cboHeSoLuong.Size = new Size(180, 28);
            // 
            // dgvNV
            // 
            this.dgvNV.Location = new Point(350, 100);
            this.dgvNV.Size = new Size(880, 320);
            this.dgvNV.BackgroundColor = Color.White;
            this.dgvNV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNV.RowHeadersVisible = false;
            this.dgvNV.ColumnHeadersHeight = 30;
            this.dgvNV.CellClick += new DataGridViewCellEventHandler(this.dgvNhanVien_CellClick);
            // 
            // txtNV
            // 
            this.txtNV.AutoSize = true;
            this.txtNV.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.txtNV.ForeColor = Color.Navy;
            this.txtNV.Location = new Point(700, 70);
            this.txtNV.Text = "Danh Sách Nhân Viên";
            // 
            // Buttons đẹp
            // 
            this.btnThem.Text = "Thêm";
            this.btnThem.Location = new Point(14, 380);
            this.btnThem.Size = new Size(75, 35);
            this.btnThem.BackColor = Color.SteelBlue;
            this.btnThem.ForeColor = Color.White;
            this.btnThem.FlatStyle = FlatStyle.Flat;
            this.btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.btnXoa.Text = "Xóa";
            this.btnXoa.Location = new Point(104, 380);
            this.btnXoa.Size = new Size(75, 35);
            this.btnXoa.BackColor = Color.SteelBlue;
            this.btnXoa.ForeColor = Color.White;
            this.btnXoa.FlatStyle = FlatStyle.Flat;
            this.btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.btnSua.Text = "Sửa";
            this.btnSua.Location = new Point(194, 380);
            this.btnSua.Size = new Size(75, 35);
            this.btnSua.BackColor = Color.SteelBlue;
            this.btnSua.ForeColor = Color.White;
            this.btnSua.FlatStyle = FlatStyle.Flat;
            this.btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.btnLuu.Text = "Lưu";
            this.btnLuu.Location = new Point(284, 380);
            this.btnLuu.Size = new Size(75, 35);
            this.btnLuu.BackColor = Color.SteelBlue;
            this.btnLuu.ForeColor = Color.White;
            this.btnLuu.FlatStyle = FlatStyle.Flat;
            this.btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.btnBack.Text = "Quay lại";
            this.btnBack.Location = new Point(14, 420);
            this.btnBack.Size = new Size(90, 35);
            this.btnBack.BackColor = Color.Gray;
            this.btnBack.ForeColor = Color.White;
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnBack.Click += new EventHandler(this.btnBack_Click);
            // 
            // QLNhanVien Form
            // 
            this.ClientSize = new Size(1260, 480);
            this.Controls.AddRange(new Control[] {
                this.label1,this.label2,this.label3,this.label4,this.label5,this.label6,this.label7,this.label8,
                this.txtMaNV,this.txtTenNV,this.txtSDT,this.txtEmail,this.cboChucVu,this.cboNgay,this.cboThang,this.cboNam,this.cboHeSoLuong,
                this.dgvNV,this.txtNV,
                this.btnThem,this.btnXoa,this.btnSua,this.btnLuu,this.btnBack
            });
            this.Name = "QLNhanVien";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Nhân Viên";
            this.Load += new EventHandler(this.QLNhanVien_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNV)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label label1, label2, label3, label4, label5, label6, label7, label8, txtNV;
        private TextBox txtMaNV, txtTenNV, txtSDT, txtEmail;
        private ComboBox cboChucVu, cboNgay, cboThang, cboNam, cboHeSoLuong;
        private DataGridView dgvNV;
        private Button btnThem, btnXoa, btnSua, btnLuu, btnBack;
    }
}
