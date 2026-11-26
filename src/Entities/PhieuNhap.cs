namespace QuanLyQuanCafe.Entities;

public class PhieuNhap
{
    public int MaPN { get; set; }
    public int MaNCC { get; set; }
    public string TenNCC { get; set; } = "";
    public int MaNV { get; set; }
    public string HoTen { get; set; } = "";
    public NhaCungCap NhaCungCap { get; set; }
    public NhanVien NhanVien { get; set; }
    public DateTime NgayNhap { get; set; } = DateTime.Now;
    public long TongTien { get; private set; }
    public string MaXacNhan { get; set; } = "";
    public List<ChiTietPhieuNhap> ChiTiet { get; set; } = new();

    public PhieuNhap() { }

    public PhieuNhap(int maPN, int maNCC, int maNV, DateTime ngayNhap, long tongTien, string maXacNhan, string tenNCC = "", string hoTen = "")
    {
        MaPN = maPN;
        MaNCC = maNCC;
        MaNV = maNV;
        NgayNhap = ngayNhap;
        TongTien = tongTien;
        MaXacNhan = maXacNhan ?? "";
        TenNCC = tenNCC ?? "";
        HoTen = hoTen ?? "";
    }

    public bool KiemTraNgayHopLe() => NgayNhap <= DateTime.Now.AddMinutes(1);

    public long TinhTongTien()
    {
        long tong = 0;
        for (int i = 0; i < ChiTiet.Count; i++)
            tong += ChiTiet[i].TinhThanhTien();
        return tong;
    }

    public void ChotTongTien()
    {
        if (MaNCC <= 0)
            throw new InvalidOperationException("Chọn nhà cung cấp trước.");
        if (ChiTiet.Count == 0)
            throw new InvalidOperationException("Cần thêm ít nhất một dòng món/nước.");
        if (!KiemTraNgayHopLe())
            throw new InvalidOperationException("Ngày nhập không được ở tương lai.");
        if (string.IsNullOrEmpty(MaXacNhan) || MaXacNhan.Length != 32)
            throw new InvalidOperationException("Mã xác nhận phiếu không hợp lệ.");

        for (int i = 0; i < ChiTiet.Count; i++)
            if (!ChiTiet[i].KiemTraHopLe())
                throw new InvalidOperationException("Dòng nhập có số lượng hoặc đơn giá không hợp lệ.");

        long tong = TinhTongTien();
        if (tong <= 0 || tong > int.MaxValue)
            throw new InvalidOperationException("Tổng phiếu nhập không hợp lệ hoặc vượt giới hạn int.");
        TongTien = tong;
    }
}
