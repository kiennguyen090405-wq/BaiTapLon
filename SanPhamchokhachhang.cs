using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BAITAPLON
{
    public partial class SanPhamchokhachhang : Form
    {
        public SanPhamchokhachhang()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();
        }

        private void SanPhamchokhachhang_Load(object sender, EventArgs e)
        {
            LoadSanPham();
            LoadDanhMuc();

            // Setup checkbox column nếu chưa có
            if (dgvSP.Columns["colChon"] == null)
            {
                DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn
                {
                    Name = "colChon",
                    HeaderText = "Chọn"
                };
                dgvSP.Columns.Insert(0, chk);
            }

            // Set PrimaryKey cho Global.dtGH nếu chưa có
            if (Global.dtGH.PrimaryKey.Length == 0)
            {
                Global.dtGH.PrimaryKey = new DataColumn[] { Global.dtGH.Columns["MaSP"] };
            }
        }

        private void LoadDanhMuc()
        {
            cbDM.Items.Clear();
            cbDM.Items.Add(""); // dòng trống đầu tiên

            DataTable dtDM = GetDanhMuc();
            foreach (DataRow row in dtDM.Rows)
            {
                cbDM.Items.Add(row["DanhMuc"].ToString());
            }

            cbDM.SelectedIndex = 0;
        }

        private DataTable GetDanhMuc()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBUtils.GetDBConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT DISTINCT DanhMuc FROM SanPham";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi load danh mục: " + ex.Message);
                }
            }
            return dt;
        }

        private void LoadSanPham(string tenSP = "", string maSP = "", string danhMuc = "")
        {
            using (SqlConnection conn = DBUtils.GetDBConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT MaSP, TenSP, SoLuongTon, Gia, DanhMuc FROM SanPham WHERE 1=1";
                    SqlCommand cmd = new SqlCommand
                    {
                        Connection = conn
                    };

                    if (!string.IsNullOrEmpty(tenSP))
                    {
                        query += " AND TenSP LIKE @tenSP";
                        cmd.Parameters.AddWithValue("@tenSP", "%" + tenSP + "%");
                    }

                    if (!string.IsNullOrEmpty(maSP))
                    {
                        query += " AND MaSP LIKE @maSP";
                        cmd.Parameters.AddWithValue("@maSP", "%" + maSP + "%");
                    }

                    if (!string.IsNullOrEmpty(danhMuc))
                    {
                        query += " AND DanhMuc=@danhMuc";
                        cmd.Parameters.AddWithValue("@danhMuc", danhMuc);
                    }

                    cmd.CommandText = query;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvSP.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi load sản phẩm: " + ex.Message);
                }
            }
        }

        private void btnTKiem_Click(object sender, EventArgs e)
        {
            string tenSP = txtSP.Text.Trim();
            string maSP = txtMaSP.Text.Trim();
            string dm = cbDM.SelectedItem != null ? cbDM.SelectedItem.ToString() : "";
            LoadSanPham(tenSP, maSP, dm);
        }

        private void btnThemGioHang_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Global.CurrentMaTK))
            {
                MessageBox.Show("Bạn chưa đăng nhập!");
                return;
            }

            bool daThem = false;
            using (SqlConnection conn = DBUtils.GetDBConnection())
            {
                try
                {
                    conn.Open();
                    foreach (DataGridViewRow row in dgvSP.Rows)
                    {
                        if (row.Cells["colChon"].Value != null && (bool)row.Cells["colChon"].Value)
                        {
                            string maSP = row.Cells["MaSP"].Value.ToString();
                            string tenSP = row.Cells["TenSP"].Value.ToString();
                            int soLuong = 1;
                            decimal gia = Convert.ToDecimal(row.Cells["Gia"].Value);

                            // Thêm vào Global.dtGH
                            DataRow exist = Global.dtGH.Rows.Find(maSP);
                            if (exist != null)
                            {
                                exist["SoLuong"] = Convert.ToInt32(exist["SoLuong"]) + soLuong;
                            }
                            else
                            {
                                DataRow newRow = Global.dtGH.NewRow();
                                newRow["MaSP"] = maSP;
                                newRow["TenSP"] = tenSP;
                                newRow["SoLuong"] = soLuong;
                                newRow["Gia"] = gia;
                                newRow["DanhMuc"] = row.Cells["DanhMuc"].Value.ToString();
                                Global.dtGH.Rows.Add(newRow);
                            }

                            // Lưu vào SQL GioHang
                            string sqlCheck = "SELECT SoLuong FROM GioHang WHERE MaTK=@matk AND MaSP=@masp";
                            SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn);
                            cmdCheck.Parameters.AddWithValue("@matk", Global.CurrentMaTK);
                            cmdCheck.Parameters.AddWithValue("@masp", maSP);
                            object result = cmdCheck.ExecuteScalar();

                            if (result != null)
                            {
                                int slCu = Convert.ToInt32(result);
                                string sqlUpdate = "UPDATE GioHang SET SoLuong=@sl WHERE MaTK=@matk AND MaSP=@masp";
                                SqlCommand cmdUpd = new SqlCommand(sqlUpdate, conn);
                                cmdUpd.Parameters.AddWithValue("@sl", slCu + soLuong);
                                cmdUpd.Parameters.AddWithValue("@matk", Global.CurrentMaTK);
                                cmdUpd.Parameters.AddWithValue("@masp", maSP);
                                cmdUpd.ExecuteNonQuery();
                            }
                            else
                            {
                                string sqlInsert = "INSERT INTO GioHang(MaTK, MaSP, SoLuong) VALUES(@matk,@masp,@sl)";
                                SqlCommand cmdIns = new SqlCommand(sqlInsert, conn);
                                cmdIns.Parameters.AddWithValue("@matk", Global.CurrentMaTK);
                                cmdIns.Parameters.AddWithValue("@masp", maSP);
                                cmdIns.Parameters.AddWithValue("@sl", soLuong);
                                cmdIns.ExecuteNonQuery();
                            }

                            daThem = true;
                        }
                    }

                    MessageBox.Show(daThem ? "Đã thêm vào giỏ hàng!" : "Bạn chưa chọn sản phẩm!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi thêm giỏ hàng: " + ex.Message);
                }
            }
        }

        private void ThanhToan(string hinhThuc)
        {
            if (Global.dtGH.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng rỗng!");
                return;
            }

            try
            {
                using (SqlConnection conn = DBUtils.GetDBConnection())
                {
                    conn.Open();
                    SqlTransaction tran = conn.BeginTransaction();

                    try
                    {
                        foreach (DataRow row in Global.dtGH.Rows)
                        {
                            string maSP = row["MaSP"].ToString();
                            int soLuong = Convert.ToInt32(row["SoLuong"]);
                            decimal gia = Convert.ToDecimal(row["Gia"]);

                            // 1. Thêm vào HoaDon
                            string sqlInsertHD = @"INSERT INTO HoaDon(MaTK, MaSP, SoLuong, Gia, HinhThucTT, NgayLap)
                                                   VALUES(@matk,@masp,@sl,@gia,@ht,@ngay)";
                            using (SqlCommand cmd = new SqlCommand(sqlInsertHD, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@matk", Global.CurrentMaTK);
                                cmd.Parameters.AddWithValue("@masp", maSP);
                                cmd.Parameters.AddWithValue("@sl", soLuong);
                                cmd.Parameters.AddWithValue("@gia", gia);
                                cmd.Parameters.AddWithValue("@ht", hinhThuc);
                                cmd.Parameters.AddWithValue("@ngay", DateTime.Now);
                                cmd.ExecuteNonQuery();
                            }

                            // 2. Trừ tồn kho SanPham
                            string sqlUpdateSP = "UPDATE SanPham SET SoLuongTon = SoLuongTon - @sl WHERE MaSP=@masp";
                            using (SqlCommand cmdSP = new SqlCommand(sqlUpdateSP, conn, tran))
                            {
                                cmdSP.Parameters.AddWithValue("@sl", soLuong);
                                cmdSP.Parameters.AddWithValue("@masp", maSP);
                                cmdSP.ExecuteNonQuery();
                            }

                            // 3. Xóa khỏi GioHang
                            string sqlDel = "DELETE FROM GioHang WHERE MaTK=@matk AND MaSP=@masp";
                            using (SqlCommand cmdDel = new SqlCommand(sqlDel, conn, tran))
                            {
                                cmdDel.Parameters.AddWithValue("@matk", Global.CurrentMaTK);
                                cmdDel.Parameters.AddWithValue("@masp", maSP);
                                cmdDel.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        Global.dtGH.Clear();
                        MessageBox.Show("Thanh toán thành công!");
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thanh toán: " + ex.Message);
            }
        }

        private void btnThanhToanTienMat_Click(object sender, EventArgs e)
        {
            ThanhToan("TienMat");
        }

        private void btnThanhToanQR_Click(object sender, EventArgs e)
        {
            ThanhToan("QR");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            mainmenu f = new mainmenu
            {
                StartPosition = FormStartPosition.CenterScreen
            };
            f.Show();
            this.Hide();
        }
    }
}
