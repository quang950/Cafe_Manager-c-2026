namespace QuanLyQuanCafe.Entities;

public class NhaCungCap
{
    public int MaNCC { get; set; }
    public string TenNCC { get; private set; } = "";
    public string Sdt { get; private set; } = "";
    public string DiaChi { get; private set; } = "";

    public NhaCungCap() { }

    public NhaCungCap(int maNCC, string tenNCC, string sdt, string diaChi)
    {
        MaNCC = maNCC;
        TenNCC = (tenNCC ?? "").Trim();
        Sdt = (sdt ?? "").Trim();
        DiaChi = (diaChi ?? "").Trim();
    }

    public static NhaCungCap TaoMoi(string tenNCC, string sdt, string diaChi)
    {
        var ncc = new NhaCungCap();
        ncc.CapNhatThongTin(tenNCC, sdt, diaChi);
        return ncc;
    }

    public bool KiemTraHopLe()
    {
        if (string.IsNullOrWhiteSpace(TenNCC) || TenNCC.Trim().Length > 100) return false;
        if (string.IsNullOrWhiteSpace(DiaChi) || DiaChi.Trim().Length > 250) return false;
        string so = (Sdt ?? "").Trim();
        if (so.Length < 9 || so.Length > 15) return false;
        for (int i = 0; i < so.Length; i++)
            if (so[i] < '0' || so[i] > '9') return false;
        return true;
    }

    public void CapNhatThongTin(string ten, string sdt, string diaChi)
    {
        string t = (ten ?? "").Trim();
        string dt = (sdt ?? "").Trim();
        string dc = (diaChi ?? "").Trim();

        if (t == "" || t.Length > 100)
            throw new InvalidOperationException("Vui lòng nhập tên nhà cung cấp, tối đa 100 ký tự.");
        NhanVien.KiemTraDienThoai(dt);
        if (dc == "" || dc.Length > 250)
            throw new InvalidOperationException("Vui lòng nhập địa chỉ, tối đa 250 ký tự.");

        TenNCC = t;
        Sdt = dt;
        DiaChi = dc;
    }
}
