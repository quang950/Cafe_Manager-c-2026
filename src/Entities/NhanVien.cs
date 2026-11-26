using System.Security.Cryptography;

namespace QuanLyQuanCafe.Entities;

public class NhanVien
{
    public int MaNV { get; set; }
    public string HoTen { get; private set; } = "";
    public string Sdt { get; private set; } = "";
    public string TenDangNhap { get; private set; } = "";
    public string MatKhau { get; private set; } = "";
    public VaiTro VaiTro { get; private set; } = VaiTro.NhanVien;

    // Thuộc tính hỗ trợ hiển thị tiếng Việt trên WinForms DataGridView
    public string VaiTroHienThi => VaiTro.ToDbString();

    public NhanVien() { }

    public NhanVien(int maNV, string hoTen, string sdt, string tenDangNhap, string matKhau, VaiTro vaiTro)
    {
        MaNV = maNV;
        HoTen = (hoTen ?? "").Trim();
        Sdt = (sdt ?? "").Trim();
        TenDangNhap = (tenDangNhap ?? "").Trim();
        MatKhau = matKhau ?? "";
        VaiTro = vaiTro;
    }

    public static NhanVien TaoMoi(string hoTen, string sdt, string tenDangNhap, VaiTro vaiTro, string matKhauTho)
    {
        var nv = new NhanVien();
        nv.CapNhatHoSo(hoTen, sdt, tenDangNhap, vaiTro);
        KiemTraDoDaiMatKhau(matKhauTho);
        nv.MatKhau = BamMatKhau(matKhauTho);
        return nv;
    }

    public bool XacThucMatKhau(string matKhau)
    {
        return KiemTraMatKhau(matKhau, MatKhau);
    }

    public void DoiMatKhau(string matKhauMoi)
    {
        KiemTraDoDaiMatKhau(matKhauMoi);
        if (!string.IsNullOrEmpty(MatKhau) && XacThucMatKhau(matKhauMoi))
            throw new InvalidOperationException("Mật khẩu mới cần khác mật khẩu hiện tại.");
        MatKhau = BamMatKhau(matKhauMoi);
    }

    public bool LaQuanLy() => VaiTro == VaiTro.QuanLy;

    public void CapNhatHoSo(string hoTen, string sdt, string tenDangNhap, VaiTro vaiTro)
    {
        string ht = (hoTen ?? "").Trim();
        string dt = (sdt ?? "").Trim();
        string dn = (tenDangNhap ?? "").Trim();

        if (ht == "" || ht.Length > 100)
            throw new InvalidOperationException("Vui lòng nhập họ và tên, tối đa 100 ký tự.");
        KiemTraDienThoai(dt);
        if (dn == "" || dn.Length > 50)
            throw new InvalidOperationException("Vui lòng nhập tên đăng nhập, tối đa 50 ký tự.");
        for (int i = 0; i < dn.Length; i++)
        {
            char c = dn[i];
            if (!((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_' || c == '.'))
                throw new InvalidOperationException("Tên đăng nhập chỉ gồm chữ không dấu, số, dấu chấm và gạch dưới.");
        }

        HoTen = ht;
        Sdt = dt;
        TenDangNhap = dn;
        VaiTro = vaiTro;
    }

    public static void KiemTraDienThoai(string sdt)
    {
        string so = (sdt ?? "").Trim();
        if (so.Length < 9 || so.Length > 15)
            throw new InvalidOperationException("Số điện thoại cần từ 9 đến 15 chữ số.");
        for (int i = 0; i < so.Length; i++)
            if (so[i] < '0' || so[i] > '9')
                throw new InvalidOperationException("Số điện thoại chỉ gồm chữ số.");
    }

    private static void KiemTraDoDaiMatKhau(string matKhau)
    {
        if (string.IsNullOrEmpty(matKhau) || matKhau.Length < 6 || matKhau.Length > 100)
            throw new InvalidOperationException("Mật khẩu phải có từ 6 đến 100 ký tự.");
    }

    public static string BamMatKhau(string matKhau)
    {
        byte[] muoi = RandomNumberGenerator.GetBytes(16);
        byte[] bam = Rfc2898DeriveBytes.Pbkdf2(matKhau, muoi, 100000, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(muoi) + ":" + Convert.ToBase64String(bam);
    }

    public static bool KiemTraMatKhau(string matKhau, string daLuu)
    {
        if (string.IsNullOrEmpty(matKhau) || string.IsNullOrEmpty(daLuu)) return false;
        string[] phan = daLuu.Split(':');
        if (phan.Length != 2) return false;
        try
        {
            byte[] muoi = Convert.FromBase64String(phan[0]);
            byte[] cu = Convert.FromBase64String(phan[1]);
            byte[] moi = Rfc2898DeriveBytes.Pbkdf2(matKhau, muoi, 100000, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(cu, moi);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
