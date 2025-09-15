namespace BAITAPLON
{
    partial class SanPhamchokhachhang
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dgvSP = new DataGridView();
            colMaSP = new DataGridViewTextBoxColumn();
            colTenSP = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colGia = new DataGridViewTextBoxColumn();
            colDM = new DataGridViewTextBoxColumn();
            label1 = new Label();
            label2 = new Label();
            cbDM = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            txtMaSP = new TextBox();
            txtSP = new TextBox();
            btnTKiem = new Button();
            btnBack = new Button();
            btnThemGioHang = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSP).BeginInit();
            SuspendLayout();
            // 
            // dgvSP
            // 
            dgvSP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSP.BackgroundColor = Color.White;
            dgvSP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSP.Columns.AddRange(new DataGridViewColumn[] { colMaSP, colTenSP, colSoLuong, colGia, colDM });
            dgvSP.Location = new Point(10, 85);
            dgvSP.Margin = new Padding(3, 2, 3, 2);
            dgvSP.Name = "dgvSP";
            dgvSP.RowHeadersWidth = 51;
            dgvSP.Size = new Size(750, 250);
            dgvSP.TabIndex = 0;
            dgvSP.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            dgvSP.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvSP.GridColor = Color.LightGray;
            // 
            // colMaSP
            // 
            colMaSP.DataPropertyName = "MaSP";
            colMaSP.HeaderText = "Mã sản phẩm";
            colMaSP.MinimumWidth = 6;
            colMaSP.Name = "colMaSP";
            // 
            // colTenSP
            // 
            colTenSP.DataPropertyName = "TenSP";
            colTenSP.HeaderText = "Tên sản phẩm";
            colTenSP.MinimumWidth = 6;
            colTenSP.Name = "colTenSP";
            // 
            // colSoLuong
            // 
            colSoLuong.DataPropertyName = "SoLuongTon";
            colSoLuong.HeaderText = "Số Lượng";
            colSoLuong.MinimumWidth = 6;
            colSoLuong.Name = "colSoLuong";
            // 
            // colGia
            // 
            colGia.DataPropertyName = "Gia";
            colGia.HeaderText = "Giá (VND)";
            colGia.MinimumWidth = 6;
            colGia.Name = "colGia";
            // 
            // colDM
            // 
            colDM.DataPropertyName = "DanhMuc";
            colDM.HeaderText = "Danh mục";
            colDM.MinimumWidth = 6;
            colDM.Name = "colDM";
            // 
            // label1 (tiêu đề)
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(240, 7);
            label1.Name = "label1";
            label1.Size = new Size(250, 30);
            label1.TabIndex = 1;
            label1.Text = "TÌM KIẾM SẢN PHẨM";
            // 
            // label3 (Tên sản phẩm)
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            label3.Location = new Point(10, 45);
            label3.Name = "label3";
            label3.Size = new Size(95, 19);
            label3.TabIndex = 4;
            label3.Text = "Tên sản phẩm:";
            // 
            // txtSP
            // 
            txtSP.Location = new Point(110, 42);
            txtSP.Margin = new Padding(3, 2, 3, 2);
            txtSP.Name = "txtSP";
            txtSP.Size = new Size(120, 23);
            txtSP.TabIndex = 7;
            // 
            // label4 (Mã sản phẩm)
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            label4.Location = new Point(240, 45);
            label4.Name = "label4";
            label4.Size = new Size(93, 19);
            label4.TabIndex = 5;
            label4.Text = "Mã sản phẩm:";
            // 
            // txtMaSP
            // 
            txtMaSP.Location = new Point(340, 42);
            txtMaSP.Margin = new Padding(3, 2, 3, 2);
            txtMaSP.Name = "txtMaSP";
            txtMaSP.Size = new Size(100, 23);
            txtMaSP.TabIndex = 6;
            // 
            // label2 (Danh mục)
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            label2.Location = new Point(460, 45);
            label2.Name = "label2";
            label2.Size = new Size(75, 19);
            label2.TabIndex = 2;
            label2.Text = "Danh mục:";
            // 
            // cbDM
            // 
            cbDM.DropDownStyle = ComboBoxStyle.DropDownList;
            cbDM.Location = new Point(540, 42);
            cbDM.Margin = new Padding(3, 2, 3, 2);
            cbDM.Name = "cbDM";
            cbDM.Size = new Size(120, 23);
            cbDM.TabIndex = 3;
            // 
            // btnTKiem
            // 
            btnTKiem.Location = new Point(670, 38);
            btnTKiem.Margin = new Padding(3, 2, 3, 2);
            btnTKiem.Name = "btnTKiem";
            btnTKiem.Size = new Size(90, 35);
            btnTKiem.TabIndex = 8;
            btnTKiem.Text = "Tìm kiếm";
            btnTKiem.BackColor = Color.SteelBlue;
            btnTKiem.ForeColor = Color.White;
            btnTKiem.FlatStyle = FlatStyle.Flat;
            btnTKiem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTKiem.UseVisualStyleBackColor = false;
            btnTKiem.Click += btnTKiem_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(10, 345);
            btnBack.Margin = new Padding(3, 2, 3, 2);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(90, 35);
            btnBack.TabIndex = 9;
            btnBack.Text = "Quay lại";
            btnBack.BackColor = Color.Gray;
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnThemGioHang
            // 
            btnThemGioHang.Location = new Point(320, 345);
            btnThemGioHang.Margin = new Padding(3, 2, 3, 2);
            btnThemGioHang.Name = "btnThemGioHang";
            btnThemGioHang.Size = new Size(120, 35);
            btnThemGioHang.TabIndex = 10;
            btnThemGioHang.Text = "Thêm giỏ hàng";
            btnThemGioHang.BackColor = Color.MediumSeaGreen;
            btnThemGioHang.ForeColor = Color.White;
            btnThemGioHang.FlatStyle = FlatStyle.Flat;
            btnThemGioHang.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThemGioHang.UseVisualStyleBackColor = false;
            btnThemGioHang.Click += btnThemGioHang_Click;
            // 
            // SanPhamchokhachhang
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 400);
            Controls.Add(btnThemGioHang);
            Controls.Add(btnBack);
            Controls.Add(btnTKiem);
            Controls.Add(txtSP);
            Controls.Add(txtMaSP);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(cbDM);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvSP);
            Margin = new Padding(3, 2, 3, 2);
            Name = "SanPhamchokhachhang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sản phẩm cho khách hàng";
            Load += SanPhamchokhachhang_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSP).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvSP;
        private Label label1;
        private Label label2;
        private ComboBox cbDM;
        private Label label3;
        private Label label4;
        private TextBox txtMaSP;
        private TextBox txtSP;
        private Button btnTKiem;
        private Button btnBack;
        private Button btnThemGioHang;
        private DataGridViewTextBoxColumn colMaSP;
        private DataGridViewTextBoxColumn colTenSP;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colGia;
        private DataGridViewTextBoxColumn colDM;
    }
}
