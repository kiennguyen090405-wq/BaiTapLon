using System.Data;

namespace BAITAPLON
{
    internal class Global
    {
        public static bool XemCaNhan { get; set; } = false;

        public static string CurrentMaTK { get; set; } = null;
        public static string CurrentRole { get; set; } = "GUEST";
        public static string CurrentTen { get; set; } = "Khách hàng";

        public static bool IsLoggedIn => !string.IsNullOrEmpty(CurrentMaTK);

        public static void Logout()
        {
            CurrentMaTK = null;
            CurrentRole = "GUEST";
            CurrentTen = "Khách hàng";
        }

        public static DataTable dtGH = new DataTable();

        static Global()
        {
            // Định nghĩa cột
            dtGH.Columns.Add("MaSP", typeof(string));
            dtGH.Columns.Add("TenSP", typeof(string));
            dtGH.Columns.Add("Gia", typeof(decimal));
            dtGH.Columns.Add("SoLuong", typeof(int));
            dtGH.Columns.Add("DanhMuc", typeof(string));

            // Thiết lập khóa chính để tránh trùng sản phẩm
            dtGH.PrimaryKey = new DataColumn[] { dtGH.Columns["MaSP"] };
        }
    }
}
