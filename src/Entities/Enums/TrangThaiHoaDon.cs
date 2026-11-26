namespace QuanLyQuanCafe.Entities;

public enum TrangThaiHoaDon
{
    ChuaThanhToan,
    DaThanhToan
}

public static class TrangThaiHoaDonHelper
{
    public static string ToDbString(this TrangThaiHoaDon trangThai) =>
        trangThai == TrangThaiHoaDon.ChuaThanhToan ? "Chưa thanh toán" : "Đã thanh toán";

    public static TrangThaiHoaDon FromString(string value)
    {
        string v = (value ?? "").Trim();
        if (v == "Chưa thanh toán" || v == nameof(TrangThaiHoaDon.ChuaThanhToan)) return TrangThaiHoaDon.ChuaThanhToan;
        if (v == "Đã thanh toán" || v == nameof(TrangThaiHoaDon.DaThanhToan)) return TrangThaiHoaDon.DaThanhToan;
        throw new InvalidOperationException("Trạng thái hóa đơn không hợp lệ.");
    }
}
