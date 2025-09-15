using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BAITAPLON
{
    public partial class GioHang : Form
    {
        public GioHang()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();
        }

        private void GioHang_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Global.CurrentRole))
            {
                MessageBox.Show("Bạn cần đăng nhập để vào giỏ hàng!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            // Nếu là KH -> ẩn nút Chuyển
            if (Global.CurrentRole == "KhachHang")
            {
                btnCD.Visible = false;
                Global.XemCaNhan = true;  // luôn luôn chỉ xem cá nhân
            }
            else
            {
                btnCD.Visible = true;
                Global.XemCaNhan = true; // mặc định vẫn xem cá nhân
            }

            LoadGioHang();

            dgvGH.CellValueChanged += dgvGH_CellValueChanged;
            dgvGH.EditingControlShowing += dgvGH_EditingControlShowing;
            dgvGH.CellFormatting += dgvGH_CellFormatting;
            dgvGH.CellContentClick += dgvGH_CellContentClick;

            TinhTongTien();
        }




        private void dgvGH_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvGH.Columns["colChon"].Index && e.RowIndex >= 0)
            {
                dgvGH.CommitEdit(DataGridViewDataErrorContexts.Commit); // để cập nhật giá trị check ngay
                TinhTongTien();
            }
        }




        // Hiển thị "Thành Tiền" tạm trên dgv
        private void dgvGH_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvGH.Columns[e.ColumnIndex].Name == "ThanhTien")
            {
                var row = dgvGH.Rows[e.RowIndex];
                if (row.Cells["colGia"].Value != DBNull.Value && row.Cells["colSoLuong"].Value != DBNull.Value)
                {
                    decimal gia = Convert.ToDecimal(row.Cells["colGia"].Value);
                    int sl = Convert.ToInt32(row.Cells["colSoLuong"].Value);
                    e.Value = (gia * sl).ToString("N0");
                }
            }
        }

        private void dgvGH_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            e.Control.KeyPress -= SoChiNhapSo;
            if (dgvGH.CurrentCell.OwningColumn.Name == "SoLuong")
            {
                e.Control.KeyPress += SoChiNhapSo;
            }
        }
        private void LoadGioHang()
        {
            using (SqlConnection conn = DBUtils.GetDBConnection())
            {
                conn.Open();

                string sql = @"
            SELECT gh.MaSP, sp.TenSP, gh.SoLuong, sp.Gia,
                   (gh.SoLuong * sp.Gia) AS ThanhTien
            FROM GioHang gh
            JOIN SanPham sp ON gh.MaSP = sp.MaSP ";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                if (Global.CurrentRole == "KhachHang")
                {
                    sql += " WHERE gh.MaTK = @matk";
                    cmd.Parameters.AddWithValue("@matk", Global.CurrentMaTK);
                }
                else if (Global.XemCaNhan)
                {
                    sql += " WHERE gh.MaTK = @matk";
                    cmd.Parameters.AddWithValue("@matk", Global.CurrentMaTK);
                }

                // nếu là NV/AD + Global.XemCaNhan == false thì giữ nguyên SQL → xem tất cả

                cmd.CommandText = sql;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvGH.DataSource = dt;

                if (dgvGH.Columns.Contains("ThanhTien"))
                    dgvGH.Columns["ThanhTien"].HeaderText = "Thành Tiền";

                if (dgvGH.Columns["colChon"] == null)
                {
                    DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
                    chk.Name = "colChon";
                    chk.HeaderText = "Chọn";
                    dgvGH.Columns.Insert(0, chk);
                }
            }

            TinhTongTien();
        }




        // Khi chỉnh số lượng
        private void dgvGH_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvGH.Columns[e.ColumnIndex].Name != "colSoLuong") return;

            var row = dgvGH.Rows[e.RowIndex];
            if (!int.TryParse(row.Cells["colSoLuong"].Value?.ToString(), out int soLuongMoi)) return;

            string maSP = row.Cells["colMaSP"].Value.ToString();
            int soLuongTon = 0;

            using (SqlConnection conn = DBUtils.GetDBConnection())
            {
                conn.Open();

                // Kiểm tra tồn kho
                string sqlCheck = "SELECT SoLuongTon FROM SanPham WHERE MaSP=@masp";
                SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn);
                cmdCheck.Parameters.AddWithValue("@masp", maSP);
                object result = cmdCheck.ExecuteScalar();
                if (result != null) soLuongTon = Convert.ToInt32(result);

                if (soLuongMoi > soLuongTon)
                {
                    MessageBox.Show($"Sản phẩm chỉ còn {soLuongTon} cái.");
                    soLuongMoi = soLuongTon;
                    row.Cells["colSoLuong"].Value = soLuongTon;
                }

                // Cập nhật vào DB
                string update = "UPDATE GioHang SET SoLuong=@soluong WHERE MaTK=@matk AND MaSP=@masp";
                SqlCommand cmdUpdate = new SqlCommand(update, conn);
                cmdUpdate.Parameters.AddWithValue("@soluong", soLuongMoi);
                cmdUpdate.Parameters.AddWithValue("@matk", Global.CurrentMaTK);
                cmdUpdate.Parameters.AddWithValue("@masp", maSP);
                cmdUpdate.ExecuteNonQuery();
            }

            // Cập nhật cột Thành Tiền
            if (decimal.TryParse(row.Cells["colGia"].Value.ToString(), out decimal gia))
                row.Cells["ThanhTien"].Value = gia * soLuongMoi;

            TinhTongTien();
        }

        private void TinhTongTien()
        {
            decimal tong = 0;
            foreach (DataGridViewRow row in dgvGH.Rows)
            {
                if (row.IsNewRow) continue;

                bool duocChon = row.Cells["colChon"].Value != null && (bool)row.Cells["colChon"].Value;
                if (duocChon && row.Cells["ThanhTien"].Value != null &&
                    decimal.TryParse(row.Cells["ThanhTien"].Value.ToString(), out decimal tt))
                {
                    tong += tt;
                }
            }
            lblTongTien.Text = $"Tổng cộng: {tong:N0} VNĐ";
        }


        // Xóa sản phẩm
        private void btnXoa_Click(object sender, EventArgs e)
        {
            for (int i = dgvGH.Rows.Count - 1; i >= 0; i--)
            {
                DataGridViewRow row = dgvGH.Rows[i];
                if (row.Cells["colChon"].Value != null && (bool)row.Cells["colChon"].Value)
                {
                    string maSP = row.Cells["colMaSP"].Value.ToString();

                    using (SqlConnection conn = DBUtils.GetDBConnection())
                    {
                        conn.Open();
                        string sql = "DELETE FROM GioHang WHERE MaTK=@matk AND MaSP=@masp";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@matk", Global.CurrentMaTK);
                        cmd.Parameters.AddWithValue("@masp", maSP);
                        cmd.ExecuteNonQuery();
                    }

                    dgvGH.Rows.RemoveAt(i);
                }
            }
            TinhTongTien();
        }


        private void SoChiNhapSo(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        // Khi thay đổi số lượng


        private void btnBack_Click(object sender, EventArgs e)
        {
            mainmenu f = new mainmenu();
            f.Show();
            f.StartPosition = FormStartPosition.CenterScreen;
            this.Hide();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            DataTable dt = dgvGH.DataSource as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng trống!");
                return;
            }

            decimal tongTien = 0;
            List<DataRow> dsSanPhamChon = new List<DataRow>();

            foreach (DataGridViewRow row in dgvGH.Rows)
            {
                if (row.Cells["colChon"].Value != null && (bool)row.Cells["colChon"].Value)
                {
                    if (row.Cells["colGia"].Value != null && row.Cells["colSoLuong"].Value != null)
                    {
                        decimal gia = Convert.ToDecimal(row.Cells["colGia"].Value);
                        int sl = Convert.ToInt32(row.Cells["colSoLuong"].Value);
                        tongTien += gia * sl;

                        // lấy DataRow tương ứng trong dt
                        DataRowView drv = row.DataBoundItem as DataRowView;
                        if (drv != null)
                            dsSanPhamChon.Add(drv.Row);
                    }
                }
            }

            if (dsSanPhamChon.Count == 0)
            {
                MessageBox.Show("Bạn chưa chọn sản phẩm nào để thanh toán!");
                return;
            }

            // Tạo đơn hàng mới
            Order donHangMoi = new Order
            {
                MaDH = "DH" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                MaTK = Global.CurrentMaTK,     // 🔑 dùng MaTK thay vì MaTK
                NgayLap = DateTime.Now,
                TongTien = tongTien,
                TrangThai = "Chưa thanh toán"
            };


            // Hỏi người dùng chọn phương thức thanh toán
            DialogResult result = MessageBox.Show(
                "Bạn muốn thanh toán bằng Tiền mặt hay QR?\n\n" +
                "Chọn YES để thanh toán bằng QR.\n" +
                "Chọn NO để thanh toán bằng Tiền mặt.",
                "Chọn phương thức thanh toán",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes) // Thanh toán QR
            {
                FormQR fqr = new FormQR(donHangMoi); // truyền đơn hàng qua form QR
                this.Hide();
                fqr.ShowDialog();
                this.Show();
            }
            else if (result == DialogResult.No) // Thanh toán tiền mặt
            {
                MessageBox.Show("Bạn đã chọn thanh toán bằng TIỀN MẶT.\nVui lòng trả tiền cho nhân viên giao hàng!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DonHang f = new DonHang(donHangMoi);
                this.Hide();
                f.ShowDialog();
                this.Show();
            }
            else
            {
                // Cancel → không làm gì
                return;
            }
        }


        private void btnCD_Click(object sender, EventArgs e)
        {
            // Đảo trạng thái
            Global.XemCaNhan = !Global.XemCaNhan;

            if (Global.XemCaNhan)
            {
                MessageBox.Show("Chế độ: Xem giỏ hàng cá nhân",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Chế độ: Xem tất cả giỏ hàng",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // Load lại dữ liệu giỏ hàng theo chế độ mới
            LoadGioHang();
        }

    }
}
