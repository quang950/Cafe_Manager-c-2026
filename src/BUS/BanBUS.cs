using QuanLyQuanCafe.DAO;
using QuanLyQuanCafe.Entities;
namespace QuanLyQuanCafe.BUS;

public static class BanBUS
{
    public static List<Ban> DanhSach(string tim)
    {
        NhanVienBUS.YeuCauQuanLy();
        using (MyConnection kn = new MyConnection())
        {
            List<Ban> tatCa = new BanDAO(kn).DanhSach();
            string tuKhoa = (tim ?? "").Trim().ToLowerInvariant();
            if (tuKhoa == "") return tatCa;
            return tatCa.FindAll(b =>
                b.MaBan.ToString().Contains(tuKhoa) ||
                b.TenBan.ToLowerInvariant().Contains(tuKhoa));
        }
    }

    public static List<Ban> GoiMon()
    {
        NhanVienBUS.YeuCauDangNhap();
        using (MyConnection kn = new MyConnection()) return new BanDAO(kn).DanhSach();
    }

    public static void Them(string ten, int soCho)
    {
        NhanVienBUS.YeuCauQuanLy();
        Ban ban = Ban.TaoMoi(ten, soCho);
        using (MyConnection kn = new MyConnection()) new BanDAO(kn).Them(ban);
    }

    public static void Sua(int ma, string ten, int soCho)
    {
        NhanVienBUS.YeuCauQuanLy();
        if (ma <= 0) throw new InvalidOperationException("Chọn một dòng cần sửa.");
        var ban = new Ban { MaBan = ma };
        ban.CapNhatThongTin(ten, soCho);
        using (MyConnection kn = new MyConnection())
            if (new BanDAO(kn).Sua(ban) == 0) throw new InvalidOperationException("Bàn không còn tồn tại.");
    }

    public static void Xoa(int ma)
    {
        NhanVienBUS.YeuCauQuanLy();
        if (ma <= 0) throw new InvalidOperationException("Chọn một dòng cần xóa.");
        using (MyConnection kn = new MyConnection())
            if (new BanDAO(kn).Xoa(ma) == 0) throw new InvalidOperationException("Bàn không còn tồn tại.");
    }
}
