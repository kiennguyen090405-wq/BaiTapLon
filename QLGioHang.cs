using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAITAPLON
{
    internal class QLGioHang
    {
        public class GioHangItem
        {
            public string MaSP { get; set; }
            public string TenSP { get; set; }
            public int SoLuong { get; set; }
            public decimal Gia { get; set; }
            public string DanhMuc { get; set; }

            public decimal ThanhTien
            {
                get { return SoLuong * Gia; }
            }
        }
    }
}
