namespace BAITAPLON
{
    partial class GioHang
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
            dgvGH = new DataGridView();
            colChon = new DataGridViewCheckBoxColumn();
            colTenSP = new DataGridViewTextBoxColumn();
            colMaSP = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colGia = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            label1 = new Label();
            lblTongTien = new Label();
            btnThanhToan = new Button();
            btnBack = new Button();
            btnXoa = new Button();
            btnCD = new Button();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvGH).BeginInit();
            SuspendLayout();
            // 
            // dgvGH
            // 
            dgvGH.AllowUserToAddRows = false;
            dgvGH.AllowUserToDeleteRows = false;
            dgvGH.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGH.BackgroundColor = Color.White;
            dgvGH.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvGH.ColumnHeadersHeight = 35;
            dgvGH.Columns.AddRange(new DataGridViewColumn[] { colChon, colTenSP, colMaSP, colSoLuong, colGia, colThanhTien });
            dgvGH.Location = new Point(20, 70);
            dgvGH.MultiSelect = false;
            dgvGH.Name = "dgvGH";
            dgvGH.RowHeadersVisible = false;
            dgvGH.RowTemplate.Height = 30;
            dgvGH.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGH.Size = new Size(760, 350);
            dgvGH.TabIndex = 0;
            // 
            // colChon
            // 
            colChon.HeaderText = "Chọn";
            colChon.MinimumWidth = 6;
            colChon.Name = "colChon";
            // 
            // colTenSP
            // 
            colTenSP.DataPropertyName = "TenSP";
            colTenSP.HeaderText = "Tên sản phẩm";
            colTenSP.MinimumWidth = 6;
            colTenSP.Name = "colTenSP";
            // 
            // colMaSP
            // 
            colMaSP.DataPropertyName = "MaSP";
            colMaSP.HeaderText = "Mã sản phẩm";
            colMaSP.MinimumWidth = 6;
            colMaSP.Name = "colMaSP";
            // 
            // colSoLuong
            // 
            colSoLuong.DataPropertyName = "SoLuong";
            colSoLuong.HeaderText = "Số lượng";
            colSoLuong.MinimumWidth = 6;
            colSoLuong.Name = "colSoLuong";
            // 
            // colGia
            // 
            colGia.DataPropertyName = "Gia";
            colGia.HeaderText = "Giá (VNĐ)";
            colGia.MinimumWidth = 6;
            colGia.Name = "colGia";
            // 
            // colThanhTien
            // 
            colThanhTien.HeaderText = "Thành tiền";
            colThanhTien.MinimumWidth = 6;
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;
            // 
            // label2 (Tiêu đề)
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = Color.DarkRed;
            label2.Location = new Point(310, 15);
            label2.Name = "label2";
            label2.Size = new Size(160, 46);
            label2.Text = "GIỎ HÀNG";
            // 
            // label1 (Tổng tiền)
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label1.Location = new Point(20, 440);
            label1.Name = "label1";
            label1.Size = new Size(92, 25);
            label1.Text = "Tổng tiền:";
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.Blue;
            lblTongTien.Location = new Point(120, 440);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(45, 25);
            lblTongTien.Text = "0 đ";
            // 
            // btnThanhToan
            // 
            btnThanhToan.BackColor = Color.DarkGreen;
            btnThanhToan.FlatStyle = FlatStyle.Flat;
            btnThanhToan.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnThanhToan.ForeColor = Color.White;
            btnThanhToan.Location = new Point(520, 430);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(260, 50);
            btnThanhToan.Text = "Thanh toán";
            btnThanhToan.UseVisualStyleBackColor = false;
            btnThanhToan.Click += btnThanhToan_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(20, 490);
            btnBack.Size = new Size(100, 35);
            btnBack.Text = "Quay lại";
            btnBack.Click += btnBack_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(130, 490);
            btnXoa.Size = new Size(100, 35);
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;
            // 
            // btnCD
            // 
            btnCD.Location = new Point(240, 490);
            btnCD.Size = new Size(120, 35);
            btnCD.Text = "Chuyển";
            btnCD.Click += btnCD_Click;
            // 
            // GioHang
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(800, 550);
            Controls.Add(label2);
            Controls.Add(dgvGH);
            Controls.Add(label1);
            Controls.Add(lblTongTien);
            Controls.Add(btnThanhToan);
            Controls.Add(btnBack);
            Controls.Add(btnXoa);
            Controls.Add(btnCD);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            Name = "GioHang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Giỏ Hàng";
            Load += GioHang_Load;
            ((System.ComponentModel.ISupportInitialize)dgvGH).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvGH;
        private DataGridViewCheckBoxColumn colChon;
        private DataGridViewTextBoxColumn colTenSP;
        private DataGridViewTextBoxColumn colMaSP;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colGia;
        private DataGridViewTextBoxColumn colThanhTien;
        private Label label1;
        private Label lblTongTien;
        private Button btnThanhToan;
        private Button btnBack;
        private Button btnXoa;
        private Button btnCD;
        private Label label2;
    }
}
