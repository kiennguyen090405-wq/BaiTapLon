using System.Drawing;
using System.Windows.Forms;

namespace BAITAPLON
{
    partial class mainmenu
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
            btnDX = new Button();
            lbTen = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnSP = new Button();
            btnDH = new Button();
            btnGH = new Button();
            btnQLNV = new Button();
            btnTK = new Button();
            btnQLSP = new Button();
            btnQLKH = new Button();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.SteelBlue;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(820, 70);
            label1.TabIndex = 4;
            label1.Text = "MINI MART - Trang Chủ";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.DimGray;
            label2.Location = new Point(320, 80);
            label2.Name = "label2";
            label2.Size = new Size(197, 28);
            label2.TabIndex = 3;
            label2.Text = "Xin chào quý khách";
            // 
            // btnDX
            // 
            btnDX.BackColor = Color.SteelBlue;
            btnDX.FlatStyle = FlatStyle.Flat;
            btnDX.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDX.ForeColor = Color.White;
            btnDX.Location = new Point(300, 400);
            btnDX.Name = "btnDX";
            btnDX.Size = new Size(220, 50);
            btnDX.TabIndex = 2;
            btnDX.Text = "🚪 Đăng Xuất";
            btnDX.UseVisualStyleBackColor = false;
            btnDX.Click += btnDX_Click;
            // 
            // lbTen
            // 
            lbTen.AutoSize = true;
            lbTen.Font = new Font("Segoe UI", 11F, FontStyle.Italic);
            lbTen.ForeColor = Color.Black;
            lbTen.Location = new Point(300, 370);
            lbTen.Name = "lbTen";
            lbTen.Size = new Size(0, 25);
            lbTen.TabIndex = 1;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.White;
            flowLayoutPanel1.Controls.Add(btnSP);
            flowLayoutPanel1.Controls.Add(btnDH);
            flowLayoutPanel1.Controls.Add(btnGH);
            flowLayoutPanel1.Controls.Add(btnQLNV);
            flowLayoutPanel1.Controls.Add(btnTK);
            flowLayoutPanel1.Controls.Add(btnQLSP);
            flowLayoutPanel1.Controls.Add(btnQLKH);
            flowLayoutPanel1.Location = new Point(50, 120);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(720, 230);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // btnSP
            // 
            btnSP.BackColor = Color.SteelBlue;
            btnSP.FlatStyle = FlatStyle.Flat;
            btnSP.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSP.ForeColor = Color.White;
            btnSP.Location = new Point(3, 3);
            btnSP.Name = "btnSP";
            btnSP.Size = new Size(220, 60);
            btnSP.TabIndex = 0;
            btnSP.Text = "\U0001f6d2 Sản Phẩm";
            btnSP.UseVisualStyleBackColor = false;
            btnSP.Click += btnSP_Click;
            // 
            // btnDH
            // 
            btnDH.BackColor = Color.SteelBlue;
            btnDH.FlatStyle = FlatStyle.Flat;
            btnDH.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDH.ForeColor = Color.White;
            btnDH.Location = new Point(229, 3);
            btnDH.Name = "btnDH";
            btnDH.Size = new Size(220, 60);
            btnDH.TabIndex = 1;
            btnDH.Text = "📦 Đơn Hàng";
            btnDH.UseVisualStyleBackColor = false;
            btnDH.Click += btnDH_Click;
            // 
            // btnGH
            // 
            btnGH.BackColor = Color.SteelBlue;
            btnGH.FlatStyle = FlatStyle.Flat;
            btnGH.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnGH.ForeColor = Color.White;
            btnGH.Location = new Point(455, 3);
            btnGH.Name = "btnGH";
            btnGH.Size = new Size(220, 60);
            btnGH.TabIndex = 2;
            btnGH.Text = "🛍 Giỏ Hàng";
            btnGH.UseVisualStyleBackColor = false;
            btnGH.Click += btnGH_Click_1;
            // 
            // btnQLNV
            // 
            btnQLNV.BackColor = Color.SteelBlue;
            btnQLNV.FlatStyle = FlatStyle.Flat;
            btnQLNV.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnQLNV.ForeColor = Color.White;
            btnQLNV.Location = new Point(3, 69);
            btnQLNV.Name = "btnQLNV";
            btnQLNV.Size = new Size(220, 60);
            btnQLNV.TabIndex = 3;
            btnQLNV.Text = "👨‍💼 QL Nhân Viên";
            btnQLNV.UseVisualStyleBackColor = false;
            btnQLNV.Click += btnQLNV_Click;
            // 
            // btnTK
            // 
            btnTK.BackColor = Color.SteelBlue;
            btnTK.FlatStyle = FlatStyle.Flat;
            btnTK.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnTK.ForeColor = Color.White;
            btnTK.Location = new Point(229, 69);
            btnTK.Name = "btnTK";
            btnTK.Size = new Size(220, 60);
            btnTK.TabIndex = 4;
            btnTK.Text = "👤 Tài Khoản";
            btnTK.UseVisualStyleBackColor = false;
            btnTK.Click += btnTK_Click;
            // 
            // btnQLSP
            // 
            btnQLSP.BackColor = Color.SteelBlue;
            btnQLSP.FlatStyle = FlatStyle.Flat;
            btnQLSP.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnQLSP.ForeColor = Color.White;
            btnQLSP.Location = new Point(455, 69);
            btnQLSP.Name = "btnQLSP";
            btnQLSP.Size = new Size(220, 60);
            btnQLSP.TabIndex = 5;
            btnQLSP.Text = "📋 QL Sản Phẩm";
            btnQLSP.UseVisualStyleBackColor = false;
            btnQLSP.Click += btnQLSP_Click;
            // 
            // btnQLKH
            // 
            btnQLKH.BackColor = Color.SteelBlue;
            btnQLKH.FlatStyle = FlatStyle.Flat;
            btnQLKH.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnQLKH.ForeColor = Color.White;
            btnQLKH.Location = new Point(3, 135);
            btnQLKH.Name = "btnQLKH";
            btnQLKH.Size = new Size(220, 60);
            btnQLKH.TabIndex = 6;
            btnQLKH.Text = "👥 QL Khách Hàng";
            btnQLKH.UseVisualStyleBackColor = false;
            btnQLKH.Click += btnQLKH_Click;
            // 
            // mainmenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(820, 500);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(lbTen);
            Controls.Add(btnDX);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "mainmenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Main Menu";
            Load += mainmenu_Load;
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btnDX;
        private Label lbTen;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button btnSP;
        private Button btnDH;
        private Button btnGH;
        private Button btnQLNV;
        private Button btnTK;
        private Button btnQLSP;
        private Button btnQLKH;
    }
}
