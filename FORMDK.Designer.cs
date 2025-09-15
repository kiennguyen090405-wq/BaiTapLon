using System;
using System.Drawing;
using System.Windows.Forms;

namespace BAITAPLON
{
    partial class FORMDK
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
            label7 = new Label();
            txtTenKH = new TextBox();
            txtSDT = new TextBox();
            txtEmail = new TextBox();
            txtDC = new TextBox();
            txtTK = new TextBox();
            txtMK = new TextBox();
            txtNLMK = new TextBox();
            btnDK = new Button();
            btnDN = new Button();
            btnBack = new Button();
            lblTitle = new Label();
            SuspendLayout();

            // ===== Title =====
            lblTitle.Text = "ĐĂNG KÝ TÀI KHOẢN";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.BackColor = Color.OrangeRed;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 60;

            // ===== Label1 - Số điện thoại =====
            label1.AutoSize = true;
            label1.Location = new Point(44, 90);
            label1.Name = "label1";
            label1.Font = new Font("Segoe UI", 11F);
            label1.Text = "Số điện thoại";

            // ===== Label2 - Email =====
            label2.AutoSize = true;
            label2.Location = new Point(95, 130);
            label2.Name = "label2";
            label2.Font = new Font("Segoe UI", 11F);
            label2.Text = "Email";

            // ===== Label3 - Địa chỉ =====
            label3.AutoSize = true;
            label3.Location = new Point(84, 170);
            label3.Name = "label3";
            label3.Font = new Font("Segoe UI", 11F);
            label3.Text = "Địa Chỉ";

            // ===== Label4 - Họ và tên =====
            label4.AutoSize = true;
            label4.Location = new Point(65, 210);
            label4.Name = "label4";
            label4.Font = new Font("Segoe UI", 11F);
            label4.Text = "Họ và Tên";

            // ===== Label5 - Username =====
            label5.AutoSize = true;
            label5.Location = new Point(65, 250);
            label5.Name = "label5";
            label5.Font = new Font("Segoe UI", 11F);
            label5.Text = "Username";

            // ===== Label6 - Mật khẩu =====
            label6.AutoSize = true;
            label6.Location = new Point(65, 290);
            label6.Name = "label6";
            label6.Font = new Font("Segoe UI", 11F);
            label6.Text = "Mật Khẩu";

            // ===== Label7 - Nhập lại mật khẩu =====
            label7.AutoSize = true;
            label7.Location = new Point(20, 330);
            label7.Name = "label7";
            label7.Font = new Font("Segoe UI", 11F);
            label7.Text = "Nhập lại Mật Khẩu";

            // ===== TextBox - Họ và tên =====
            txtTenKH.Location = new Point(200, 205);
            txtTenKH.Size = new Size(300, 27);

            // ===== TextBox - Số điện thoại =====
            txtSDT.Location = new Point(200, 85);
            txtSDT.Size = new Size(300, 27);

            // ===== TextBox - Email =====
            txtEmail.Location = new Point(200, 125);
            txtEmail.Size = new Size(300, 27);

            // ===== TextBox - Địa chỉ =====
            txtDC.Location = new Point(200, 165);
            txtDC.Size = new Size(300, 27);

            // ===== TextBox - Username =====
            txtTK.Location = new Point(200, 245);
            txtTK.Size = new Size(300, 27);

            // ===== TextBox - Mật khẩu =====
            txtMK.Location = new Point(200, 285);
            txtMK.Size = new Size(300, 27);
            txtMK.PasswordChar = '●';

            // ===== TextBox - Nhập lại mật khẩu =====
            txtNLMK.Location = new Point(200, 325);
            txtNLMK.Size = new Size(300, 27);
            txtNLMK.PasswordChar = '●';

            // ===== Button - Đăng ký =====
            btnDK.Location = new Point(200, 380);
            btnDK.Size = new Size(120, 40);
            btnDK.Text = "Đăng Ký";
            btnDK.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDK.BackColor = Color.OrangeRed;
            btnDK.ForeColor = Color.White;
            btnDK.FlatStyle = FlatStyle.Flat;
            btnDK.FlatAppearance.BorderSize = 0;
            btnDK.Click += btnDK_Click;

            // ===== Button - Đăng nhập =====
            btnDN.Location = new Point(330, 380);
            btnDN.Size = new Size(120, 40);
            btnDN.Text = "Đăng Nhập";
            btnDN.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDN.BackColor = Color.MediumSeaGreen;
            btnDN.ForeColor = Color.White;
            btnDN.FlatStyle = FlatStyle.Flat;
            btnDN.FlatAppearance.BorderSize = 0;
            btnDN.Click += btnDN_Click;

            // ===== Button - Back =====
            btnBack.Location = new Point(460, 380);
            btnBack.Size = new Size(120, 40);
            btnBack.Text = "Quay Lại";
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBack.BackColor = Color.SteelBlue;
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += btnBack_Click;

            // ===== FORMDK =====
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 460);
            BackColor = Color.WhiteSmoke;
            Controls.Add(lblTitle);
            Controls.Add(btnBack);
            Controls.Add(btnDN);
            Controls.Add(btnDK);
            Controls.Add(txtNLMK);
            Controls.Add(txtMK);
            Controls.Add(txtTK);
            Controls.Add(txtDC);
            Controls.Add(txtEmail);
            Controls.Add(txtSDT);
            Controls.Add(txtTenKH);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FORMDK";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng Ký Khách Hàng";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1, label2, label3, label4, label5, label6, label7, lblTitle;
        private TextBox txtTenKH, txtSDT, txtEmail, txtDC, txtTK, txtMK, txtNLMK;
        private Button btnDK, btnDN, btnBack;
    }
}
