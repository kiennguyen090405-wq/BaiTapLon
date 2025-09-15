namespace BAITAPLON
{
    partial class FORMDN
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
            labelTitle = new Label();
            labelTK = new Label();
            labelMK = new Label();
            txtTK = new TextBox();
            txtMK = new TextBox();
            cbDN = new CheckBox();
            btnDN = new Button();
            labelDangKy = new Label();
            btnDK = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            labelTitle.ForeColor = Color.FromArgb(0, 120, 215);
            labelTitle.Location = new Point(0, 22);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(550, 48);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "ĐĂNG NHẬP";
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelTK
            // 
            labelTK.AutoSize = true;
            labelTK.Font = new Font("Segoe UI", 10F);
            labelTK.Location = new Point(90, 100);
            labelTK.Name = "labelTK";
            labelTK.Size = new Size(82, 23);
            labelTK.TabIndex = 1;
            labelTK.Text = "Tài khoản";
            // 
            // labelMK
            // 
            labelMK.AutoSize = true;
            labelMK.Font = new Font("Segoe UI", 10F);
            labelMK.Location = new Point(90, 155);
            labelMK.Name = "labelMK";
            labelMK.Size = new Size(82, 23);
            labelMK.TabIndex = 2;
            labelMK.Text = "Mật khẩu";
            // 
            // txtTK
            // 
            txtTK.Font = new Font("Segoe UI", 10F);
            txtTK.Location = new Point(180, 97);
            txtTK.Name = "txtTK";
            txtTK.PlaceholderText = "Nhập tài khoản...";
            txtTK.Size = new Size(270, 30);
            txtTK.TabIndex = 3;
            // 
            // txtMK
            // 
            txtMK.Font = new Font("Segoe UI", 10F);
            txtMK.Location = new Point(180, 152);
            txtMK.Name = "txtMK";
            txtMK.PlaceholderText = "Nhập mật khẩu...";
            txtMK.Size = new Size(270, 30);
            txtMK.TabIndex = 4;
            txtMK.UseSystemPasswordChar = true;
            // 
            // cbDN
            // 
            cbDN.AutoSize = true;
            cbDN.Font = new Font("Segoe UI", 9F);
            cbDN.Location = new Point(180, 195);
            cbDN.Name = "cbDN";
            cbDN.Size = new Size(130, 24);
            cbDN.TabIndex = 5;
            cbDN.Text = "Lưu đăng nhập";
            cbDN.UseVisualStyleBackColor = true;
            // 
            // btnDN
            // 
            btnDN.BackColor = Color.FromArgb(0, 120, 215);
            btnDN.FlatStyle = FlatStyle.Flat;
            btnDN.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDN.ForeColor = Color.White;
            btnDN.Location = new Point(200, 235);
            btnDN.Name = "btnDN";
            btnDN.Size = new Size(160, 40);
            btnDN.TabIndex = 6;
            btnDN.Text = "Đăng Nhập";
            btnDN.UseVisualStyleBackColor = false;
            btnDN.Click += btnDN_Click;
            // 
            // labelDangKy
            // 
            labelDangKy.AutoSize = true;
            labelDangKy.Font = new Font("Segoe UI", 9F);
            labelDangKy.Location = new Point(120, 300);
            labelDangKy.Name = "labelDangKy";
            labelDangKy.Size = new Size(135, 20);
            labelDangKy.TabIndex = 7;
            labelDangKy.Text = "Chưa có tài khoản?";
            // 
            // btnDK
            // 
            btnDK.BackColor = Color.FromArgb(40, 167, 69);
            btnDK.FlatStyle = FlatStyle.Flat;
            btnDK.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDK.ForeColor = Color.White;
            btnDK.Location = new Point(260, 295);
            btnDK.Name = "btnDK";
            btnDK.Size = new Size(100, 30);
            btnDK.TabIndex = 8;
            btnDK.Text = "Đăng Ký";
            btnDK.UseVisualStyleBackColor = false;
            btnDK.Click += btnDK_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(108, 117, 125);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(370, 295);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(80, 30);
            btnBack.TabIndex = 9;
            btnBack.Text = "Quay lại";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // FORMDN
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(550, 360);
            Controls.Add(btnBack);
            Controls.Add(btnDK);
            Controls.Add(labelDangKy);
            Controls.Add(btnDN);
            Controls.Add(cbDN);
            Controls.Add(txtMK);
            Controls.Add(txtTK);
            Controls.Add(labelMK);
            Controls.Add(labelTK);
            Controls.Add(labelTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "FORMDN";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng Nhập";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelTK;
        private System.Windows.Forms.Label labelMK;
        private System.Windows.Forms.TextBox txtTK;
        private System.Windows.Forms.TextBox txtMK;
        private System.Windows.Forms.CheckBox cbDN;
        private System.Windows.Forms.Button btnDN;
        private System.Windows.Forms.Label labelDangKy;
        private System.Windows.Forms.Button btnDK;
        private System.Windows.Forms.Button btnBack;
    }
}
