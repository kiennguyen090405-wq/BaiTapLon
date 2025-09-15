using System;
using System.Windows.Forms;
using QuanLySanPham;

namespace BAITAPLON
{
    public partial class mainmenu : Form
    {
        public mainmenu()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();
        }

        private void mainmenu_Load(object sender, EventArgs e)
        {
            // Hiển thị tên người dùng
            lbTen.Text = $"Xin chào, {Global.CurrentTen ?? "Khách"}";

            // Hiển thị các nút theo role
            switch (Global.CurrentRole)
            {
                case "Admin":
                    btnQLKH.Visible = true;
                    btnQLNV.Visible = true;
                    btnQLSP.Visible = true;
                    break;
                case "NhanVien":
                    btnQLKH.Visible = true;
                    btnQLNV.Visible = false;
                    btnQLSP.Visible = true;
                    break;
                case "KH":
                    btnQLKH.Visible = false;
                    btnQLNV.Visible = false;
                    btnQLSP.Visible = false;
                    break;
                default: // Chưa đăng nhập
                    btnQLKH.Visible = false;
                    btnQLNV.Visible = false;
                    btnQLSP.Visible = false;
                    break;
            }
        }

        private bool IsLoggedIn()
        {
            return !string.IsNullOrEmpty(Global.CurrentMaTK);
        }

        // Nút xem sản phẩm
        private void btnSP_Click(object sender, EventArgs e)
        {
            SanPhamchokhachhang f = new SanPhamchokhachhang();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.Show();
            this.Hide();
        }

        // Nút xem giỏ hàng
        private void btnGH_Click_1(object sender, EventArgs e)
        {
            if (!IsLoggedIn())
            {
                MessageBox.Show("Bạn cần đăng nhập để xem giỏ hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            GioHang f = new GioHang();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.Show();
            this.Hide();
        }

        // Nút xem đơn hàng
        private void btnDH_Click(object sender, EventArgs e)
        {
            if (!IsLoggedIn())
            {
                MessageBox.Show("Bạn cần đăng nhập để xem đơn hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DonHang f = new DonHang();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.Show();
            this.Hide();
        }

        // Nút thông tin tài khoản
        private void btnTK_Click(object sender, EventArgs e)
        {
            if (!IsLoggedIn())
            {
                FORMDN f = new FORMDN();
                f.StartPosition = FormStartPosition.CenterScreen;
                f.ShowDialog();
            }
            else
            {
                MessageBox.Show(
                    $"Xin chào {Global.CurrentTen}!\nVai trò: {Global.CurrentRole}",
                    "Thông tin tài khoản",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        // Nút quản lý khách hàng
        private void btnQLKH_Click(object sender, EventArgs e)
        {
            QLKhachHang f = new QLKhachHang();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.Show();
            this.Hide();
        }

        // Nút quản lý nhân viên
        private void btnQLNV_Click(object sender, EventArgs e)
        {
            QLNhanVien f = new QLNhanVien();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.Show();
            this.Hide();
        }

        // Nút quản lý sản phẩm
        private void btnQLSP_Click(object sender, EventArgs e)
        {
            QLSPFORM f = new QLSPFORM();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.Show();
            this.Hide();
        }

        // Nút đăng xuất
        private void btnDX_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                // Reset thông tin đăng nhập
                Global.CurrentMaTK = null;
                Global.CurrentTen = "Khách";
                Global.CurrentRole = "GUEST";

                // Xóa tài khoản lưu trong Settings
                Properties.Settings.Default.Username = "";
                Properties.Settings.Default.Password = "";
                Properties.Settings.Default.Save();

                // Quay về form đăng nhập
                FORMDN f = new FORMDN();
                f.StartPosition = FormStartPosition.CenterScreen;
                f.Show();

                this.Close();
            }
        }
    }
}
