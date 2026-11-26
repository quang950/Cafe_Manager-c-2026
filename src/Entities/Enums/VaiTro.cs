namespace QuanLyQuanCafe.Entities;

public enum VaiTro
{
    QuanLy,
    NhanVien
}

public static class VaiTroHelper
{
    public static string ToDbString(this VaiTro vaiTro) =>
        vaiTro == VaiTro.QuanLy ? "Quản lý" : "Nhân viên";

    public static VaiTro FromString(string value)
    {
        string v = (value ?? "").Trim();
        if (v == "Quản lý" || v == nameof(VaiTro.QuanLy)) return VaiTro.QuanLy;
        if (v == "Nhân viên" || v == nameof(VaiTro.NhanVien)) return VaiTro.NhanVien;
        throw new InvalidOperationException("Vai trò không hợp lệ.");
    }
}
