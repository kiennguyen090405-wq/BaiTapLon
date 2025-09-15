using BAITAPLON;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLySanPham
{
    public partial class QLSPFORM : Form
    {
        public QLSPFORM()
        {
            InitializeComponent();
            LoadSanPham();
            dgvSanPham.CellClick += dgvSanPham_CellClick; // bắt sự kiện click
            this.FormClosed += (s, e) => Application.Exit();

        }

        private void QLSPFORM_Load_1(object sender, EventArgs e)
        {
            LoadSanPham();
        }

        private void LoadSanPham()
        {
            using (SqlConnection conn = DBUtils.GetDBConnection())
            {
                conn.Open();
                string query = "SELECT MaSP, TenSP, DanhMuc, Gia, SoLuongTon, MoTa " +
                               "FROM SanPham WHERE TrangThai = N'Hoạt động'";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSanPham.DataSource = dt;
            }
        }



        // 🔹 Thêm sản phẩm


        // 🔹 Chọn dòng trong DataGridView để hiện lên textbox
        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvSanPham.Rows[e.RowIndex].Cells["colMaSP"].Value != null)
            {
                txtMaSP.Text = dgvSanPham.Rows[e.RowIndex].Cells["colMaSP"].Value.ToString();
                txtTenSP.Text = dgvSanPham.Rows[e.RowIndex].Cells["colTenSP"].Value.ToString();
                txtLoaiSP.Text = dgvSanPham.Rows[e.RowIndex].Cells["colDanhMuc"].Value.ToString();
                txtGia.Text = dgvSanPham.Rows[e.RowIndex].Cells["colGia"].Value.ToString();
                txtSoLuong.Text = dgvSanPham.Rows[e.RowIndex].Cells["colSoLuong"].Value.ToString();
            }
        }

        // 🔹 Nút Thoát


        // 🔹 Nút Quay về MainMenu
        private void btnBack_Click(object sender, EventArgs e)
        {
            mainmenu f = new mainmenu();
            f.Show();
            this.Hide();
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection("your_connection_string"))
            {
                conn.Open();
                string query = "INSERT INTO SanPham (MaSP, TenSP, LoaiSP, Gia, SoLuong, TrangThai) " +
                               "VALUES (@MaSP, @TenSP, @LoaiSP, @Gia, @SoLuong,  N'Hoạt động')";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text);
                cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text);
                cmd.Parameters.AddWithValue("@LoaiSP", txtLoaiSP.Text);
                cmd.Parameters.AddWithValue("@Gia", txtGia.Text);
                cmd.Parameters.AddWithValue("@SoLuong", txtSoLuong.Text);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Thêm sản phẩm thành công!");
            LoadSanPham();
        }

        // 🔹 Sửa sản phẩm
        private void btnsua_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = DBUtils.GetDBConnection())
                {
                    conn.Open();
                    string sql = "UPDATE SanPham SET TenSP=@tensp, DanhMuc=@dm, Gia=@gia, SoLuong=@sl, ThuocTinh=@tt " +
                                 "WHERE MaSP=@masp";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@masp", txtMaSP.Text);
                        cmd.Parameters.AddWithValue("@tensp", txtTenSP.Text);
                        cmd.Parameters.AddWithValue("@dm", txtLoaiSP.Text);
                        cmd.Parameters.AddWithValue("@gia", txtGia.Text);
                        cmd.Parameters.AddWithValue("@sl", txtSoLuong.Text);

                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("✅ Sửa sản phẩm thành công!");
                LoadSanPham();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Lỗi sửa sản phẩm: " + ex.Message);
            }
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (dgvSanPham.CurrentRow != null)
            {
                string maSP = dgvSanPham.CurrentRow.Cells["colMaSP"].Value.ToString();

                using (SqlConnection conn = DBUtils.GetDBConnection())
                {
                    conn.Open();
                    string query = "UPDATE SanPham SET TrangThai = N'Ngưng kinh doanh' WHERE MaSP = @MaSP";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaSP", maSP);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Sản phẩm đã được ngưng kinh doanh!");
                LoadSanPham();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để xóa!");
            }
        }


    }
}
