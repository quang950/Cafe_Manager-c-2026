using QuanLyQuanCafe.DAO;
using QuanLyQuanCafe.Entities;
namespace QuanLyQuanCafe.BUS;

public static class NhaCungCapBUS
{
    public static List<NhaCungCap> DanhSach(string tim)
    {
        NhanVienBUS.YeuCauQuanLy();
        using (MyConnection kn = new MyConnection())
        {
            List<NhaCungCap> tatCa = new NhaCungCapDAO(kn).DanhSach();
            string tuKhoa = (tim ?? "").Trim().ToLowerInvariant();
            if (tuKhoa == "") return tatCa;
            return tatCa.FindAll(n =>
                n.MaNCC.ToString().Contains(tuKhoa) ||
                n.TenNCC.ToLowerInvariant().Contains(tuKhoa) ||
                n.Sdt.ToLowerInvariant().Contains(tuKhoa) ||
                n.DiaChi.ToLowerInvariant().Contains(tuKhoa));
        }
    }

    public static List<NhaCungCap> NhapHang()
    {
        NhanVienBUS.YeuCauQuanLy();
        using (MyConnection kn = new MyConnection()) return new NhaCungCapDAO(kn).NhapHang();
    }

    public static void Them(string ten, string sdt, string diaChi)
    {
        NhanVienBUS.YeuCauQuanLy();
        NhaCungCap ncc = NhaCungCap.TaoMoi(ten, sdt, diaChi);
        using (MyConnection kn = new MyConnection()) new NhaCungCapDAO(kn).Them(ncc);
    }

    public static void Sua(int ma, string ten, string sdt, string diaChi)
    {
        NhanVienBUS.YeuCauQuanLy();
        if (ma <= 0) throw new InvalidOperationException("Chọn một dòng cần sửa.");
        var ncc = new NhaCungCap { MaNCC = ma };
        ncc.CapNhatThongTin(ten, sdt, diaChi);
        using (MyConnection kn = new MyConnection())
            if (new NhaCungCapDAO(kn).Sua(ncc) == 0) throw new InvalidOperationException("Nhà cung cấp không còn tồn tại.");
    }

    public static void Xoa(int ma)
    {
        NhanVienBUS.YeuCauQuanLy();
        if (ma <= 0) throw new InvalidOperationException("Chọn một dòng cần xóa.");
        using (MyConnection kn = new MyConnection())
            if (new NhaCungCapDAO(kn).Xoa(ma) == 0) throw new InvalidOperationException("Nhà cung cấp không còn tồn tại.");
    }
}
