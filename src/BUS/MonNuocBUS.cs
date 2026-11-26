using QuanLyQuanCafe.DAO;
using QuanLyQuanCafe.Entities;
namespace QuanLyQuanCafe.BUS;

public static class MonNuocBUS
{
    public static List<MonNuoc> DanhSach(string tim)
    {
        NhanVienBUS.YeuCauQuanLy();
        using (MyConnection kn = new MyConnection())
        {
            List<MonNuoc> tatCa = new MonNuocDAO(kn).DanhSach();
            string tuKhoa = (tim ?? "").Trim().ToLowerInvariant();
            if (tuKhoa == "") return tatCa;
            return tatCa.FindAll(m =>
                m.MaMon.ToString().Contains(tuKhoa) ||
                m.TenMon.ToLowerInvariant().Contains(tuKhoa) ||
                m.LoaiHienThi.ToLowerInvariant().Contains(tuKhoa) ||
                m.DonVi.ToLowerInvariant().Contains(tuKhoa));
        }
    }

    public static List<MonNuoc> GoiMon()
    {
        NhanVienBUS.YeuCauDangNhap();
        using (MyConnection kn = new MyConnection()) return new MonNuocDAO(kn).DanhSachTheoTen();
    }

    public static List<MonNuoc> NhapHang()
    {
        NhanVienBUS.YeuCauQuanLy();
        using (MyConnection kn = new MyConnection()) return new MonNuocDAO(kn).DanhSachTheoTen();
    }

    public static void Them(string ten, string loai, string donvi, int gia)
    {
        NhanVienBUS.YeuCauQuanLy();
        MonNuoc mon = MonNuoc.TaoMoi(ten, LoaiMonHelper.FromString(loai), donvi, gia);
        using (MyConnection kn = new MyConnection()) new MonNuocDAO(kn).Them(mon);
    }

    public static void Sua(int ma, string ten, string loai, string donvi, int gia)
    {
        NhanVienBUS.YeuCauQuanLy();
        if (ma <= 0) throw new InvalidOperationException("Chọn một dòng cần sửa.");
        var mon = new MonNuoc { MaMon = ma };
        mon.CapNhatThongTin(ten, LoaiMonHelper.FromString(loai), donvi, gia);
        using (MyConnection kn = new MyConnection())
            if (new MonNuocDAO(kn).Sua(mon) == 0) throw new InvalidOperationException("Món không còn tồn tại.");
    }

    public static void Xoa(int ma)
    {
        NhanVienBUS.YeuCauQuanLy();
        if (ma <= 0) throw new InvalidOperationException("Chọn một dòng cần xóa.");
        using (MyConnection kn = new MyConnection())
            if (new MonNuocDAO(kn).Xoa(ma) == 0) throw new InvalidOperationException("Món không còn tồn tại.");
    }
}
