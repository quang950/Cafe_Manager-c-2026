namespace QuanLyQuanCafe.Entities;

public class MonNuoc
{
    public int MaMon { get; set; }
    public string TenMon { get; private set; } = "";
    public LoaiMon Loai { get; private set; } = LoaiMon.NuocUong;
    public string DonVi { get; private set; } = "";
    public long Gia { get; private set; }
    public int SoLuongTon { get; private set; }

    // Thuộc tính hỗ trợ hiển thị trên WinForms
    public string LoaiHienThi => Loai.ToDbString();
    public string HienThiGoiMon => $"{TenMon} · {Gia} đ / {DonVi} · tồn: {SoLuongTon}";
    public string HienThiNhapHang => $"{TenMon} · tồn: {SoLuongTon} {DonVi}";

    public MonNuoc() { }

    public MonNuoc(int maMon, string tenMon, LoaiMon loai, string donVi, long gia, int soLuongTon)
    {
        MaMon = maMon;
        TenMon = (tenMon ?? "").Trim();
        Loai = loai;
        DonVi = (donVi ?? "").Trim();
        Gia = gia;
        SoLuongTon = soLuongTon;
    }

    public static MonNuoc TaoMoi(string tenMon, LoaiMon loai, string donVi, long gia)
    {
        var mon = new MonNuoc();
        mon.CapNhatThongTin(tenMon, loai, donVi, gia);
        mon.SoLuongTon = 0;
        return mon;
    }

    public bool KiemTraHopLe()
    {
        return !string.IsNullOrWhiteSpace(TenMon) && TenMon.Trim().Length <= 100
            && !string.IsNullOrWhiteSpace(DonVi) && DonVi.Trim().Length <= 30
            && Gia > 0 && Gia <= 2_000_000_000
            && SoLuongTon >= 0;
    }

    public void CapNhatThongTin(string ten, LoaiMon loai, string donVi, long gia)
    {
        string t = (ten ?? "").Trim();
        string dv = (donVi ?? "").Trim();
        if (t == "" || t.Length > 100)
            throw new InvalidOperationException("Vui lòng nhập tên món / nước, tối đa 100 ký tự.");
        if (dv == "" || dv.Length > 30)
            throw new InvalidOperationException("Vui lòng nhập đơn vị, tối đa 30 ký tự.");
        if (gia <= 0 || gia > 2_000_000_000)
            throw new InvalidOperationException("Giá phải từ 1 đến 2.000.000.000 đ.");

        TenMon = t;
        Loai = loai;
        DonVi = dv;
        Gia = gia;
    }

    public void TangTon(int soLuong)
    {
        if (soLuong <= 0)
            throw new InvalidOperationException("Số lượng tăng tồn phải lớn hơn 0.");
        long tonMoi = (long)SoLuongTon + soLuong;
        if (tonMoi > int.MaxValue)
            throw new InvalidOperationException("Tồn kho vượt giới hạn int.");
        SoLuongTon = (int)tonMoi;
    }

    public void GiamTon(int soLuong)
    {
        if (soLuong <= 0)
            throw new InvalidOperationException("Số lượng giảm tồn phải lớn hơn 0.");
        if (soLuong > SoLuongTon)
            throw new InvalidOperationException($"{TenMon}: số lượng thêm vượt quá tồn. Còn {SoLuongTon}, cần thêm {soLuong}.");
        SoLuongTon -= soLuong;
    }
}
