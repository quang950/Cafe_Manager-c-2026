namespace QuanLyQuanCafe.Entities;

public class ChiTietPhieuNhap
{
    public int MaPN { get; set; }
    public int MaMon { get; set; }
    public string TenMon { get; set; } = "";
    public MonNuoc MonNuoc { get; set; }
    public int SoLuong { get; private set; }
    public long DonGiaNhap { get; private set; }

    public long ThanhTien => TinhThanhTien();

    public ChiTietPhieuNhap() { }

    public ChiTietPhieuNhap(int maPN, int maMon, string tenMon, int soLuong, long donGiaNhap)
    {
        MaPN = maPN;
        MaMon = maMon;
        TenMon = tenMon ?? "";
        CapNhat(soLuong, donGiaNhap);
    }

    public void CapNhat(int soLuong, long donGiaNhap)
    {
        if (soLuong < 1 || soLuong > 99999 || donGiaNhap < 1 || donGiaNhap > 2_000_000_000)
            throw new InvalidOperationException("Số lượng hoặc đơn giá nhập không hợp lệ.");
        SoLuong = soLuong;
        DonGiaNhap = donGiaNhap;
    }

    public long TinhThanhTien() => (long)SoLuong * DonGiaNhap;

    public bool KiemTraHopLe() =>
        MaMon > 0 && SoLuong >= 1 && SoLuong <= 99999 && DonGiaNhap >= 1 && DonGiaNhap <= 2_000_000_000;
}
