namespace BAITAPLON
{
    partial class QLKhachHang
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtTenKH = new TextBox();
            txtMaKH = new TextBox();
            txtEmail = new TextBox();
            txtDC = new TextBox();
            txtSDT = new TextBox();
            btnThem = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnReset = new Button();
            dgvKH = new DataGridView();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvKH).BeginInit();
            SuspendLayout();
            // 
            // label1 - Tiêu đề
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.DarkRed;
            label1.Location = new Point(220, 10);
            label1.Name = "label1";
            label1.Size = new Size(360, 46);
            label1.Text = "QUẢN LÝ KHÁCH HÀNG";
            // 
            // label2 - Tên khách hàng
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 75);
            label2.Name = "label2";
            label2.Size = new Size(120, 20);
            label2.Text = "Tên khách hàng";
            // 
            // txtTenKH
            // 
            txtTenKH.Location = new Point(150, 72);
            txtTenKH.Size = new Size(180, 27);
            // 
            // label3 - Email
            // 
            label3.AutoSize = true;
            label3.Location = new Point(350, 75);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(410, 72);
            txtEmail.Size = new Size(200, 27);
            // 
            // label6 - SĐT
            // 
            label6.AutoSize = true;
            label6.Location = new Point(630, 75);
            label6.Name = "label6";
            label6.Size = new Size(38, 20);
            label6.Text = "SĐT";
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(680, 72);
            txtSDT.Size = new Size(120, 27);
            // 
            // label4 - Mã KH
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 115);
            label4.Name = "label4";
            label4.Size = new Size(107, 20);
            label4.Text = "Mã khách hàng";
            // 
            // txtMaKH
            // 
            txtMaKH.Location = new Point(150, 112);
            txtMaKH.Size = new Size(180, 27);
            // 
            // label5 - Địa chỉ
            // 
            label5.AutoSize = true;
            label5.Location = new Point(350, 115);
            label5.Name = "label5";
            label5.Size = new Size(55, 20);
            label5.Text = "Địa chỉ";
            // 
            // txtDC
            // 
            txtDC.Location = new Point(410, 112);
            txtDC.Size = new Size(390, 27);
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.LightGreen;
            btnThem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnThem.Location = new Point(20, 165);
            btnThem.Size = new Size(100, 35);
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.LightCoral;
            btnXoa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnXoa.Location = new Point(130, 165);
            btnXoa.Size = new Size(100, 35);
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.Khaki;
            btnSua.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSua.Location = new Point(240, 165);
            btnSua.Size = new Size(100, 35);
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.LightBlue;
            btnReset.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnReset.Location = new Point(350, 165);
            btnReset.Size = new Size(100, 35);
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Gray;
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(460, 165);
            btnBack.Size = new Size(100, 35);
            btnBack.Text = "Quay lại";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // dgvKH
            // 
            dgvKH.AllowUserToAddRows = false;
            dgvKH.AllowUserToDeleteRows = false;
            dgvKH.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKH.BackgroundColor = Color.White;
            dgvKH.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvKH.ColumnHeadersHeight = 35;
            dgvKH.Location = new Point(20, 220);
            dgvKH.Name = "dgvKH";
            dgvKH.RowHeadersVisible = false;
            dgvKH.RowTemplate.Height = 30;
            dgvKH.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKH.Size = new Size(760, 200);
            dgvKH.CellClick += dgvKH_CellClick;
            // 
            // QLKhachHang
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(txtTenKH);
            Controls.Add(label3);
            Controls.Add(txtEmail);
            Controls.Add(label6);
            Controls.Add(txtSDT);
            Controls.Add(label4);
            Controls.Add(txtMaKH);
            Controls.Add(label5);
            Controls.Add(txtDC);
            Controls.Add(btnThem);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnReset);
            Controls.Add(btnBack);
            Controls.Add(dgvKH);
            Name = "QLKhachHang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Khách Hàng";
            ((System.ComponentModel.ISupportInitialize)dgvKH).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1, label2, label3, label4, label5, label6;
        private TextBox txtTenKH, txtMaKH, txtEmail, txtDC, txtSDT;
        private Button btnThem, btnXoa, btnSua, btnReset, btnBack;
        private DataGridView dgvKH;
    }
}
