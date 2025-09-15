using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BAITAPLON
{
    public partial class QLNhanVien : Form
    {
        private SqlConnection conn;

        public QLNhanVien()
        {
            InitializeComponent();
            conn = DBUtils.GetDBConnection();
            this.FormClosed += (s, e) => Application.Exit();

        }

        private void QLNhanVien_Load(object sender, EventArgs e)
        {
            LoadNhanVien();
        }

        private void LoadNhanVien()
        {
            try
            {
                conn.Open();
                string sql = "SELECT MaNV, TenNV, SDT, Email, ChucVu, NgayVaoLam, HeSoLuong FROM NhanVien";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvNV.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải nhân viên: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                string sql = "INSERT INTO NhanVien (MaNV, TenNV, SDT, Email, ChucVu, NgayVaoLam, HeSoLuong) " +
                             "VALUES (@MaNV, @TenNV, @SDT, @Email, @ChucVu, @NgayVaoLam, @HeSoLuong)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text.Trim());
                cmd.Parameters.AddWithValue("@TenNV", txtTenNV.Text.Trim());
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@ChucVu", cboChucVu.Text.Trim());
                string ngay = $"{cboNam.Text}-{cboThang.Text}-{cboNgay.Text}";
                cmd.Parameters.AddWithValue("@NgayVaoLam", ngay);
                cmd.Parameters.AddWithValue("@HeSoLuong", cboHeSoLuong.Text.Trim());

                cmd.ExecuteNonQuery();
                MessageBox.Show("Thêm nhân viên thành công!");
                LoadNhanVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                string sql = "UPDATE NhanVien SET TenNV=@TenNV, SDT=@SDT, Email=@Email, ChucVu=@ChucVu, NgayVaoLam=@NgayVaoLam, HeSoLuong=@HeSoLuong " +
                             "WHERE MaNV=@MaNV";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text.Trim());
                cmd.Parameters.AddWithValue("@TenNV", txtTenNV.Text.Trim());
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@ChucVu", cboChucVu.Text.Trim());
                string ngay = $"{cboNam.Text}-{cboThang.Text}-{cboNgay.Text}";
                cmd.Parameters.AddWithValue("@NgayVaoLam", ngay);
                cmd.Parameters.AddWithValue("@HeSoLuong", cboHeSoLuong.Text.Trim());

                cmd.ExecuteNonQuery();
                MessageBox.Show("Sửa nhân viên thành công!");
                LoadNhanVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                string sql = "DELETE FROM NhanVien WHERE MaNV=@MaNV";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text.Trim());
                cmd.ExecuteNonQuery();
                MessageBox.Show("Xóa nhân viên thành công!");
                LoadNhanVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                string sql = "SELECT * FROM NhanVien WHERE TenNV LIKE @TenNV";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TenNV", "%" + txtTenNV.Text.Trim() + "%");
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvNV.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvNV.Rows.Count)
            {
                DataGridViewRow row = dgvNV.Rows[e.RowIndex];

                txtMaNV.Text = row.Cells["MaNV"].Value?.ToString() ?? "";
                txtTenNV.Text = row.Cells["TenNV"].Value?.ToString() ?? "";
                txtSDT.Text = row.Cells["SDT"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                cboChucVu.Text = row.Cells["ChucVu"].Value?.ToString() ?? "";
                cboHeSoLuong.Text = row.Cells["HeSoLuong"].Value?.ToString() ?? "";

                if (row.Cells["NgayVaoLam"].Value != null &&
                    DateTime.TryParse(row.Cells["NgayVaoLam"].Value.ToString(), out DateTime ngay))
                {
                    // Chuyển Items về dạng string đầy đủ
                    FillDateComboBoxes();

                    cboNgay.SelectedItem = ngay.Day.ToString(); // 1..31
                    cboThang.SelectedItem = ngay.Month.ToString(); // 1..12
                    cboNam.SelectedItem = ngay.Year.ToString(); // 4 số
                }
                else
                {
                    cboNgay.SelectedItem = null;
                    cboThang.SelectedItem = null;
                    cboNam.SelectedItem = null;
                }
            }
        }

        private void FillDateComboBoxes()
        {
            if (cboNgay.Items.Count == 0)
            {
                for (int i = 1; i <= 31; i++)
                    cboNgay.Items.Add(i.ToString());
            }

            if (cboThang.Items.Count == 0)
            {
                for (int i = 1; i <= 12; i++)
                    cboThang.Items.Add(i.ToString()); // đảm bảo là "1".."12"
            }

            if (cboNam.Items.Count == 0)
            {
                int currentYear = DateTime.Now.Year;
                for (int i = currentYear - 50; i <= currentYear; i++)
                    cboNam.Items.Add(i.ToString()); // đảm bảo là "2025"..
            }
        }



        private void btnBack_Click(object sender, EventArgs e)
        {
            mainmenu f = new mainmenu();
            f.Show();
            f.StartPosition = FormStartPosition.CenterScreen;
            this.Hide();
        }
    }
}
