using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BAITAPLON
{
    public partial class FORMDN : Form
    {
        public FORMDN()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void FORMDN_Load(object sender, EventArgs e)
        {
            // Nếu đã lưu tài khoản
            if (!string.IsNullOrEmpty(Properties.Settings.Default.Username))
            {
                txtTK.Text = Properties.Settings.Default.Username;
                txtMK.Text = Properties.Settings.Default.Password;
                cbDN.Checked = true;

                btnDN.PerformClick(); // tự động đăng nhập
            }
        }

        private void btnDN_Click(object sender, EventArgs e)
        {
            string username = txtTK.Text.Trim();
            string password = txtMK.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập tài khoản và mật khẩu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DBUtils.GetDBConnection())
                {
                    conn.Open();
                    string sql = @"
SELECT u.MaTK, u.Role, COALESCE(k.TenKH, nv.TenNV, ad.TenAD) AS Ten
FROM TaiKhoan u
LEFT JOIN KhachHang k ON u.MaTK = k.MaTK
LEFT JOIN NhanVien nv ON u.MaTK = nv.MaTK
LEFT JOIN Admin ad ON u.MaTK = ad.MaTK
WHERE u.UserName=@user AND u.Password=@pass";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", username);
                        cmd.Parameters.AddWithValue("@pass", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Global.CurrentMaTK = reader["MaTK"].ToString();
                                Global.CurrentRole = reader["Role"].ToString();
                                Global.CurrentTen = reader["Ten"] != DBNull.Value ? reader["Ten"].ToString() : "Người dùng";

                                // Lưu Settings nếu tick "Nhớ đăng nhập"
                                if (cbDN.Checked)
                                {
                                    Properties.Settings.Default.Username = username;
                                    Properties.Settings.Default.Password = password;
                                }
                                else
                                {
                                    Properties.Settings.Default.Username = "";
                                    Properties.Settings.Default.Password = "";
                                }
                                Properties.Settings.Default.Save();

                                MessageBox.Show("Đăng nhập thành công!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                                mainmenu frm = new mainmenu();
                                frm.StartPosition = FormStartPosition.CenterScreen;
                                frm.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Tài khoản hoặc mật khẩu không đúng!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDK_Click(object sender, EventArgs e)
        {
            FORMDK f = new FORMDK();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            mainmenu f = new mainmenu();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.Show();
            this.Hide();
        }
    }
}
