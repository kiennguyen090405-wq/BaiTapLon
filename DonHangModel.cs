namespace BAITAPLON
{
    public class DonHangModel
    {
        public string MaDH { get; set; }       // Mã đơn hàng
        public string MaKH { get; set; }       // Mã khách hàng
        public DateTime NgayLap { get; set; }  // Ngày lập đơn
        public decimal TongTien { get; set; }  // Tổng tiền
        public string TrangThai { get; set; }  // Trạng thái đơn
    }
}