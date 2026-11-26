namespace QuanLyQuanCafe.Entities;

public class HoaDon
{
    public int MaHD { get; set; }
    public int MaBan { get; set; }
    public string TenBan { get; set; } = "";
    public int MaNV { get; set; }
    public string HoTen { get; set; } = "";
    public Ban Ban { get; set; }
    public NhanVien NhanVien { get; set; }
    public DateTime NgayLap { get; set; } = DateTime.Now;
    public DateTime? NgayThanhToan { get; private set; }
    public TrangThaiHoaDon TrangThai { get; private set; } = TrangThaiHoaDon.ChuaThanhToan;
    public long TongTien { get; private set; }
    public List<ChiTietHoaDon> ChiTiet { get; set; } = new();

    // Thuộc tính hỗ trợ hiển thị tiếng Việt trên WinForms DataGridView
    public string TrangThaiHienThi => TrangThai.ToDbString();

    public HoaDon() { }

    public HoaDon(int maHD, int maBan, int maNV, DateTime ngayLap, DateTime? ngayThanhToan, TrangThaiHoaDon trangThai, long tongTien, string tenBan = "", string hoTen = "")
    {
        MaHD = maHD;
        MaBan = maBan;
        MaNV = maNV;
        NgayLap = ngayLap;
        NgayThanhToan = ngayThanhToan;
        TrangThai = trangThai;
        TongTien = tongTien;
        TenBan = tenBan ?? "";
        HoTen = hoTen ?? "";
    }

    public bool DangMo() => TrangThai == TrangThaiHoaDon.ChuaThanhToan;

    public long TinhTongTien()
    {
        long tong = 0;
        for (int i = 0; i < ChiTiet.Count; i++)
            tong += ChiTiet[i].TinhThanhTien();
        return tong;
    }

    public void CapNhatTongTien(long tongMoi)
    {
        if (tongMoi < 0 || tongMoi > int.MaxValue)
            throw new InvalidOperationException("Tổng tiền vượt giới hạn int (2.147.483.647 đ). Hãy giảm số lượng.");
        TongTien = tongMoi;
    }

    public void ChotThanhToan(DateTime thoiDiem)
    {
        if (!DangMo())
            throw new InvalidOperationException("Hóa đơn đã thanh toán hoặc không còn tồn tại.");
        long tong = TinhTongTien();
        if (tong <= 0)
            throw new InvalidOperationException("Không thể thanh toán hóa đơn chưa có món.");
        if (tong > int.MaxValue)
            throw new InvalidOperationException("Tổng tiền vượt giới hạn int.");

        TongTien = tong;
        NgayThanhToan = thoiDiem;
        TrangThai = TrangThaiHoaDon.DaThanhToan;
    }
}
