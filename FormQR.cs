using System;
using System.Windows.Forms;

namespace BAITAPLON
{
    public partial class FormQR : Form
    {
        public bool DaThanhToan = false;

        private Order donHang;  // biến để lưu đơn hàng

        public FormQR(Order donHangMoi)
        {
            InitializeComponent();
            this.donHang = donHangMoi; // gán đơn hàng truyền qua
        }

        private void FormQR_Load(object sender, EventArgs e)
        {
            // Gán ảnh QR vào PictureBox
            pictureBox1.Image = Image.FromFile(@"qr.png"); // đổi đường dẫn đến ảnh QR của bạn
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormQR));
            pictureBox1 = new PictureBox();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(200, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(368, 401);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = SystemColors.InfoText;
            btnBack.ForeColor = SystemColors.ButtonHighlight;
            btnBack.Location = new Point(305, 419);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(154, 54);
            btnBack.TabIndex = 1;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // FormQR
            // 
            ClientSize = new Size(787, 515);
            Controls.Add(btnBack);
            Controls.Add(pictureBox1);
            Name = "FormQR";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);

        }

        private void btnDaThanhToan_Click(object sender, EventArgs e)
        {
            DaThanhToan = true;
            this.Close();
        }
        private PictureBox pictureBox1;
        private Button btnBack;

        private void btnBack_Click(object sender, EventArgs e)
        {
            mainmenu f = new mainmenu();
            f.Show();
            f.StartPosition = FormStartPosition.CenterScreen;
            this.Hide();
        }
    }
}
