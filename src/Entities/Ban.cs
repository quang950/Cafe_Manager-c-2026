namespace QuanLyQuanCafe.Entities;

public class Ban
{
    public int MaBan { get; set; }
    public string TenBan { get; private set; } = "";
    public int SoCho { get; private set; }
    public bool DangPhucVu { get; set; }

    // Thuộc tính hỗ trợ hiển thị trên WinForms
    public string TrangThai => LaBanTrong() ? "Trống" : "Đang phục vụ";
    public string HienThiGoiMon => $"{TenBan} · {SoCho} chỗ · {TrangThai}";

    public Ban() { }

    public Ban(int maBan, string tenBan, int soCho, bool dangPhucVu = false)
    {
        MaBan = maBan;
        TenBan = (tenBan ?? "").Trim();
        SoCho = soCho;
        DangPhucVu = dangPhucVu;
    }

    public static Ban TaoMoi(string tenBan, int soCho)
    {
        var ban = new Ban();
        ban.CapNhatThongTin(tenBan, soCho);
        return ban;
    }

    public bool KiemTraHopLe()
    {
        return !string.IsNullOrWhiteSpace(TenBan) && TenBan.Trim().Length <= 50
            && SoCho >= 1 && SoCho <= 100;
    }

    public void CapNhatThongTin(string tenBan, int soCho)
    {
        string t = (tenBan ?? "").Trim();
        if (t == "" || t.Length > 50)
            throw new InvalidOperationException("Vui lòng nhập tên bàn, tối đa 50 ký tự.");
        if (soCho < 1 || soCho > 100)
            throw new InvalidOperationException("Số chỗ cần từ 1 đến 100.");

        TenBan = t;
        SoCho = soCho;
    }

    public bool LaBanTrong() => !DangPhucVu;
}
