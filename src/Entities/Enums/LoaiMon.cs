namespace QuanLyQuanCafe.Entities;

public enum LoaiMon
{
    MonAn,
    NuocUong
}

public static class LoaiMonHelper
{
    public static string ToDbString(this LoaiMon loai) =>
        loai == LoaiMon.MonAn ? "Món ăn" : "Nước uống";

    public static LoaiMon FromString(string value)
    {
        string v = (value ?? "").Trim();
        if (v == "Món ăn" || v == nameof(LoaiMon.MonAn)) return LoaiMon.MonAn;
        if (v == "Nước uống" || v == nameof(LoaiMon.NuocUong)) return LoaiMon.NuocUong;
        throw new InvalidOperationException("Loại món/nước không hợp lệ.");
    }
}
