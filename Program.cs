using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BAITAPLON
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string savedUser = Properties.Settings.Default.Username;
            string savedPass = Properties.Settings.Default.Password;

            if (!string.IsNullOrEmpty(savedUser) && !string.IsNullOrEmpty(savedPass))
            {
                using (SqlConnection conn = DBUtils.GetDBConnection())
                {
                    try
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
                            cmd.Parameters.AddWithValue("@user", savedUser);
                            cmd.Parameters.AddWithValue("@pass", savedPass);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    Global.CurrentMaTK = reader["MaTK"].ToString();
                                    Global.CurrentRole = reader["Role"].ToString();
                                    Global.CurrentTen = reader["Ten"] != DBNull.Value ? reader["Ten"].ToString() : "Người dùng";

                                    Application.Run(new mainmenu());
                                    return;
                                }
                            }
                        }
                    }
                    catch
                    {
                        // ignore lỗi → mở login
                    }
                }
            }

            // Nếu không có login hợp lệ → mở form đăng nhập
            Application.Run(new FORMDN());
        }
    }
}
