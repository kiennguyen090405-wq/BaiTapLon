using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAITAPLON
{
    public class Order
    {
        public string MaDH { get; set; }
        public DateTime NgayLap { get; set; }
        public string MaTK { get; set; }

        public string MaKH {  get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; } // "Chưa thanh toán" / "Đã thanh toán"
    }
}
