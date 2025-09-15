using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BAITAPLON
{
    public partial class QLKhachHang : Form
    {
        public QLKhachHang()
        {
            InitializeComponent();
            LoadKhachHang();
            this.FormClosed += (s, e) => Application.Exit();
        }

        // Load danh sách khách hàng
        private void LoadKhachHang()
        {
            try
            {
                using (SqlConnection conn = DBUtils.GetDBConnection())
                {
                    conn.Open();
                    string sql = "SELECT MaTK, TenKH, Email, DiaChi, SDT FROM KhachHang";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvKH.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải khách hàng: " + ex.Message);
            }
        }

        // Thêm khách hàng (tạo mới MaTK hoặc lấy từ đăng ký)
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = DBUtils.GetDBConnection())
                {
                    conn.Open();
                    string sql = "INSERT INTO KhachHang (MaTK, TenKH, Email, DiaChi, SDT) " +
                                 "VALUES (@MaTK, @TenKH, @Email, @DiaChi, @SDT)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaTK", txtMaKH.Text.Trim()); // dùng txtMaKH để nhập MaTK
                        cmd.Parameters.AddWithValue("@TenKH", txtTenKH.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@DiaChi", txtDC.Text.Trim());
                        cmd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Thêm khách hàng thành công!");
                LoadKhachHang();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        // Sửa thông tin khách hàng
        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = DBUtils.GetDBConnection())
                {
                    conn.Open();
                    string sql = "UPDATE KhachHang SET TenKH=@TenKH, Email=@Email, DiaChi=@DiaChi, SDT=@SDT WHERE MaTK=@MaTK";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaTK", txtMaKH.Text.Trim());
                        cmd.Parameters.AddWithValue("@TenKH", txtTenKH.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@DiaChi", txtDC.Text.Trim());
                        cmd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Cập nhật khách hàng thành công!");
                LoadKhachHang();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        // Xóa khách hàng và tài khoản liên quan
        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = DBUtils.GetDBConnection())
                {
                    conn.Open();

                    // Xóa tất cả tài khoản liên quan đến MaTK
                    string deleteTK = "DELETE FROM TaiKhoan WHERE MaTK=@MaTK";
                    using (SqlCommand cmdTK = new SqlCommand(deleteTK, conn))
                    {
                        cmdTK.Parameters.AddWithValue("@MaTK", txtMaKH.Text.Trim());
                        cmdTK.ExecuteNonQuery();
                    }

                    // Xóa khách hàng
                    string deleteKH = "DELETE FROM KhachHang WHERE MaTK=@MaTK";
                    using (SqlCommand cmdKH = new SqlCommand(deleteKH, conn))
                    {
                        cmdKH.Parameters.AddWithValue("@MaTK", txtMaKH.Text.Trim());
                        cmdKH.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Xóa khách hàng và tài khoản liên quan thành công!");
                LoadKhachHang();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            txtMaKH.Clear(); // thực chất đây là MaTK
            txtTenKH.Clear();
            txtEmail.Clear();
            txtDC.Clear();
            txtSDT.Clear();
        }

        // Khi click vào DataGridView
        private void dgvKH_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKH.Rows[e.RowIndex];
                txtMaKH.Text = row.Cells["MaTK"].Value.ToString();
                txtTenKH.Text = row.Cells["TenKH"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtDC.Text = row.Cells["DiaChi"].Value.ToString();
                txtSDT.Text = row.Cells["SDT"].Value.ToString();
            }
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
