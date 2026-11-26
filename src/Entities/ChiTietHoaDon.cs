namespace QuanLyQuanCafe.Entities;

public class ChiTietHoaDon
{
    public int MaHD { get; set; }
    public int MaMon { get; set; }
    public string TenMon { get; set; } = "";
    public MonNuoc MonNuoc { get; set; }
    public int SoLuong { get; private set; }
    public long DonGia { get; private set; }

    public long ThanhTien => TinhThanhTien();

    public ChiTietHoaDon() { }

    public ChiTietHoaDon(int maHD, int maMon, string tenMon, int soLuong, long donGia)
    {
        MaHD = maHD;
        MaMon = maMon;
        TenMon = tenMon ?? "";
        if (soLuong < 1 || soLuong > 99999)
            throw new InvalidOperationException("Số lượng phải từ 1 đến 99.999.");
        if (donGia <= 0)
            throw new InvalidOperationException("Đơn giá phải lớn hơn 0.");
        SoLuong = soLuong;
        DonGia = donGia;
    }

    public long TinhThanhTien() => (long)SoLuong * DonGia;

    public void CapNhatSoLuong(int soLuongMoi)
    {
        if (soLuongMoi < 1 || soLuongMoi > 99999)
            throw new InvalidOperationException("Một món có tối đa 99.999 phần trên hóa đơn.");
        SoLuong = soLuongMoi;
    }
}
