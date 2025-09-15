using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BAITAPLON
{
    public partial class DonHang : Form
    {
        public static BindingList<Order> listDonHang = new BindingList<Order>();

        public DonHang()
        {
            InitializeComponent();

            // Gán DataSource cho DataGridView
            dgvDH.DataSource = listDonHang;

            // Khi đóng form, thoát ứng dụng (tuỳ nhu cầu)
            this.FormClosed += (s, e) => Application.Exit();
        }

        // Constructor khi tạo đơn hàng mới
        public DonHang(Order order) : this()
        {
            // Nếu là khách hàng thì chỉ được có 1 đơn hàng
            if (Global.CurrentRole == "KhachHang" && HasExistingOrder(order.MaTK))
            {
                MessageBox.Show("Bạn đã có đơn hàng rồi, không thể tạo thêm!");
            }
            else
            {
                SaveOrderToSQL(order);  // Lưu vào SQL
                listDonHang.Add(order); // Thêm vào BindingList
            }
        }

        private void DonHang_Load(object sender, EventArgs e)
        {
            if (!this.DesignMode)
            {
                LoadDonHangFromSQL();

                // KH được phép hủy đơn, Admin/NV không hủy
                btnCancel.Enabled = Global.CurrentRole == "KhachHang";
            }
        }

        // Kiểm tra KH đã có đơn hàng chưa
        private bool HasExistingOrder(string maTK)
        {
            using (SqlConnection conn = DBUtils.GetDBConnection())
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM DonHang WHERE MaTK = @matk";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@matk", maTK);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        // Load đơn hàng từ SQL, phân quyền theo MaTK
        private void LoadDonHangFromSQL()
        {
            listDonHang.Clear();

            using (SqlConnection conn = DBUtils.GetDBConnection())
            {
                conn.Open();

                string sql;
                if (Global.CurrentRole == "KhachHang") // KH chỉ thấy đơn của mình
                {
                    sql = "SELECT MaDH, MaTK, NgayLap, TongTien, TrangThai FROM DonHang WHERE MaTK = @matk";
                }
                else // Admin/NV thấy tất cả
                {
                    sql = "SELECT MaDH, MaTK, NgayLap, TongTien, TrangThai FROM DonHang";
                }

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (Global.CurrentRole == "KhachHang")
                        cmd.Parameters.AddWithValue("@matk", Global.CurrentMaTK);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Order o = new Order
                            {
                                MaDH = reader["MaDH"].ToString(),
                                MaTK = reader["MaTK"].ToString(),
                                NgayLap = Convert.ToDateTime(reader["NgayLap"]),
                                TongTien = Convert.ToDecimal(reader["TongTien"]),
                                TrangThai = reader["TrangThai"].ToString()
                            };
                            listDonHang.Add(o);
                        }
                    }
                }
            }
        }

        // Lưu đơn hàng vào SQL
        private void SaveOrderToSQL(Order order)
        {
            using (SqlConnection conn = DBUtils.GetDBConnection())
            {
                conn.Open();
                string sql = "INSERT INTO DonHang (MaDH, MaTK, NgayLap, TongTien, TrangThai) " +
                             "VALUES (@MaDH, @MaTK, @NgayLap, @TongTien, @TrangThai)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaDH", order.MaDH);
                cmd.Parameters.AddWithValue("@MaTK", order.MaTK);
                cmd.Parameters.AddWithValue("@NgayLap", order.NgayLap);
                cmd.Parameters.AddWithValue("@TongTien", order.TongTien);
                cmd.Parameters.AddWithValue("@TrangThai", order.TrangThai);

                cmd.ExecuteNonQuery();
            }
        }

        // Nút trở về main menu
        private void btnBack_Click(object sender, EventArgs e)
        {
            mainmenu f = new mainmenu();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.Show();
            this.Hide();
        }

        // Nút Reset load lại dữ liệu
        private void btnReset_Click(object sender, EventArgs e)
        {
            LoadDonHangFromSQL();
        }

        // Nút Hủy đơn (chỉ KH được phép)
        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (dgvDH.CurrentRow == null) return;

            string maDH = dgvDH.CurrentRow.Cells["colMaDH"].Value.ToString();

            DialogResult result = MessageBox.Show("Bạn có chắc muốn hủy đơn này?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = DBUtils.GetDBConnection())
                {
                    conn.Open();
                    SqlTransaction tran = conn.BeginTransaction();

                    try
                    {
                        // 1. Lấy chi tiết đơn hàng
                        string sqlChiTiet = "SELECT MaSP, SoLuong FROM ChiTietDonHang WHERE MaDH=@madon";
                        DataTable dtCT = new DataTable();
                        using (SqlCommand cmdCT = new SqlCommand(sqlChiTiet, conn, tran))
                        {
                            cmdCT.Parameters.AddWithValue("@madon", maDH);
                            SqlDataAdapter da = new SqlDataAdapter(cmdCT);
                            da.Fill(dtCT);
                        }

                        // 2. Trả lại tồn kho
                        foreach (DataRow row in dtCT.Rows)
                        {
                            string maSP = row["MaSP"].ToString();
                            int soLuong = Convert.ToInt32(row["SoLuong"]);

                            string sqlUpdateSP = "UPDATE SanPham SET SoLuongTon = SoLuongTon + @sl WHERE MaSP=@masp";
                            using (SqlCommand cmdSP = new SqlCommand(sqlUpdateSP, conn, tran))
                            {
                                cmdSP.Parameters.AddWithValue("@sl", soLuong);
                                cmdSP.Parameters.AddWithValue("@masp", maSP);
                                cmdSP.ExecuteNonQuery();
                            }
                        }

                        // 3. Xóa chi tiết đơn hàng
                        string sqlDelCT = "DELETE FROM ChiTietDonHang WHERE MaDH=@madon";
                        using (SqlCommand cmdDelCT = new SqlCommand(sqlDelCT, conn, tran))
                        {
                            cmdDelCT.Parameters.AddWithValue("@madon", maDH);
                            cmdDelCT.ExecuteNonQuery();
                        }

                        // 4. Xóa đơn hàng
                        string sqlDelDH = "DELETE FROM DonHang WHERE MaDH=@madon";
                        using (SqlCommand cmdDelDH = new SqlCommand(sqlDelDH, conn, tran))
                        {
                            cmdDelDH.Parameters.AddWithValue("@madon", maDH);
                            cmdDelDH.ExecuteNonQuery();
                        }

                        tran.Commit();
                        LoadDonHangFromSQL();
                        MessageBox.Show("Đơn hàng đã được hủy và sản phẩm đã trả về kho!");
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        MessageBox.Show("Lỗi khi hủy đơn: " + ex.Message);
                    }
                }
            }
        }


        // Nút in hóa đơn
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvDH.CurrentRow == null) return;

            string maDH = dgvDH.CurrentRow.Cells["colMaDH"].Value.ToString();
            string maTK = dgvDH.CurrentRow.Cells["colMaTK"].Value.ToString();
            string ngayDat = dgvDH.CurrentRow.Cells["colNgay"].Value.ToString();
            string tongTien = dgvDH.CurrentRow.Cells["colTongTien"].Value.ToString();
            string trangThai = dgvDH.CurrentRow.Cells["colTrangThai"].Value.ToString();

            MessageBox.Show(
                $"HÓA ĐƠN\n\nMã đơn: {maDH}\nMã tài khoản: {maTK}\nNgày đặt: {ngayDat}\nTổng tiền: {tongTien}\nTrạng thái: {trangThai}",
                "Hóa Đơn",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
