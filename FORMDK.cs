using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BAITAPLON
{
    public partial class FORMDK : Form
    {
        public FORMDK()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            mainmenu f = new mainmenu();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.Show();
            this.Hide();
        }

        private void btnDN_Click(object sender, EventArgs e)
        {
            FORMDN f = new FORMDN();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.Show();
            this.Hide();
        }

        private void btnDK_Click(object sender, EventArgs e)
        {
            string tenKH = txtTenKH.Text.Trim();
            string email = txtEmail.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string diaChi = txtDC.Text.Trim();
            string username = txtTK.Text.Trim();
            string password = txtMK.Text.Trim();
            string confirm = txtNLMK.Text.Trim();

            if (string.IsNullOrEmpty(tenKH) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DBUtils.GetDBConnection())
                {
                    conn.Open();

                    // 1. Sinh MaKH dạng KHxx
                    string getLastMaKH = "SELECT TOP 1 MaKH FROM KhachHang ORDER BY MaKH DESC";
                    SqlCommand cmdLastKH = new SqlCommand(getLastMaKH, conn);
                    object resultKH = cmdLastKH.ExecuteScalar();
                    string newMaKH = "KH01";
                    if (resultKH != null)
                    {
                        string lastMaKH = resultKH.ToString();
                        if (int.TryParse(lastMaKH.Substring(2), out int numKH))
                        {
                            numKH++;
                            newMaKH = "KH" + numKH.ToString("D2");
                        }
                    }

                    // 2. Sinh MaTK dạng TKxx
                    string getLastMaTK = "SELECT TOP 1 MaTK FROM TaiKhoan ORDER BY MaTK DESC";
                    SqlCommand cmdLastTK = new SqlCommand(getLastMaTK, conn);
                    object resultTK = cmdLastTK.ExecuteScalar();
                    string newMaTK = "TK01";
                    if (resultTK != null)
                    {
                        string lastMaTK = resultTK.ToString();
                        if (int.TryParse(lastMaTK.Substring(2), out int numTK))
                        {
                            numTK++;
                            newMaTK = "TK" + numTK.ToString("D2");
                        }
                    }

                    // 3. Kiểm tra Username đã tồn tại chưa
                    string checkSql = "SELECT COUNT(*) FROM TaiKhoan WHERE Username = @Username";
                    SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                    checkCmd.Parameters.AddWithValue("@Username", username);
                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Tài khoản đã tồn tại, vui lòng nhập tài khoản khác", "Thông báo",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 4. Thêm khách hàng mới
                    string insertKH = @"INSERT INTO KhachHang (MaKH, TenKH, Email, SDT, DiaChi)
                                        VALUES (@MaKH, @TenKH, @Email, @SDT, @DiaChi)";
                    SqlCommand cmdKH = new SqlCommand(insertKH, conn);
                    cmdKH.Parameters.AddWithValue("@MaKH", newMaKH);
                    cmdKH.Parameters.AddWithValue("@TenKH", tenKH);
                    cmdKH.Parameters.AddWithValue("@Email", email);
                    cmdKH.Parameters.AddWithValue("@SDT", sdt);
                    cmdKH.Parameters.AddWithValue("@DiaChi", diaChi);
                    cmdKH.ExecuteNonQuery();

                    // 5. Thêm tài khoản liên kết với MaKH và MaTK
                    string insertTK = @"INSERT INTO TaiKhoan (MaTK, Username, Password, Role, MaKH)
                                        VALUES (@MaTK, @Username, @Password, 'KhachHang', @MaKH)";
                    SqlCommand cmdTK = new SqlCommand(insertTK, conn);
                    cmdTK.Parameters.AddWithValue("@MaTK", newMaTK);
                    cmdTK.Parameters.AddWithValue("@Username", username);
                    cmdTK.Parameters.AddWithValue("@Password", password);
                    cmdTK.Parameters.AddWithValue("@MaKH", newMaKH);
                    cmdTK.ExecuteNonQuery();

                    MessageBox.Show("Đăng ký thành công!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 6. Mở form đăng nhập
                    FORMDN dn = new FORMDN();
                    dn.StartPosition = FormStartPosition.CenterScreen;
                    dn.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
