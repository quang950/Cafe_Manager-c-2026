using QuanLyQuanCafe.DAO;
using QuanLyQuanCafe.Entities;
namespace QuanLyQuanCafe.BUS;

public static class NhapHangBUS
{
    public static List<PhieuNhap> DanhSach(string tim)
    {
        NhanVienBUS.YeuCauQuanLy();
        using (MyConnection kn = new MyConnection())
        {
            List<PhieuNhap> tatCa = new NhapHangDAO(kn).DanhSach();
            string tuKhoa = (tim ?? "").Trim().ToLowerInvariant();
            if (tuKhoa == "") return tatCa;
            return tatCa.FindAll(p =>
                p.MaPN.ToString().Contains(tuKhoa) ||
                p.TenNCC.ToLowerInvariant().Contains(tuKhoa));
        }
    }

    public static PhieuNhap ThongTin(int ma)
    {
        NhanVienBUS.YeuCauQuanLy();
        using (MyConnection kn = new MyConnection()) return new NhapHangDAO(kn).ThongTin(ma);
    }

    public static List<ChiTietPhieuNhap> ChiTiet(int ma)
    {
        NhanVienBUS.YeuCauQuanLy();
        using (MyConnection kn = new MyConnection()) return new NhapHangDAO(kn).ChiTiet(ma);
    }

    public static PhieuNhap TaoPhieuMoi()
    {
        return new PhieuNhap
        {
            NgayNhap = DateTime.Now,
            MaXacNhan = Guid.NewGuid().ToString("N")
        };
    }

    public static void ThemSuaDong(PhieuNhap phieu, int maMon, string tenMon, int sl, long gia, bool them)
    {
        NhanVienBUS.YeuCauQuanLy();
        if (maMon <= 0) throw new InvalidOperationException("Chọn món cần nhập.");
        var dongMoi = new ChiTietPhieuNhap(0, maMon, tenMon, sl, gia);

        int viTri = phieu.ChiTiet.FindIndex(c => c.MaMon == maMon);
        if (them && viTri >= 0) throw new InvalidOperationException("Món đã có trong phiếu. Chọn dòng rồi bấm Sửa dòng.");
        if (!them && viTri < 0) throw new InvalidOperationException("Chọn dòng cần sửa số lượng hoặc đơn giá.");

        long tongMoi = phieu.TinhTongTien() + dongMoi.TinhThanhTien();
        if (viTri >= 0) tongMoi -= phieu.ChiTiet[viTri].TinhThanhTien();
        if (tongMoi > int.MaxValue) throw new InvalidOperationException("Tổng phiếu nhập vượt giới hạn int (2.147.483.647 đ).");

        if (them) phieu.ChiTiet.Add(dongMoi);
        else phieu.ChiTiet[viTri].CapNhat(sl, gia);
    }

    public static void XoaDong(PhieuNhap phieu, int maMon)
    {
        NhanVienBUS.YeuCauQuanLy();
        if (maMon <= 0) throw new InvalidOperationException("Chọn dòng cần xóa khỏi phiếu chưa ghi nhận.");
        int viTri = phieu.ChiTiet.FindIndex(c => c.MaMon == maMon);
        if (viTri < 0) throw new InvalidOperationException("Dòng không còn tồn tại.");
        phieu.ChiTiet.RemoveAt(viTri);
    }

    public static int GhiNhan(PhieuNhap phieu)
    {
        NhanVienBUS.YeuCauQuanLy();
        phieu.MaNV = NhanVienBUS.MaNhanVien;
        phieu.ChotTongTien();
        try
        {
            using (MyConnection kn = new MyConnection())
            {
                kn.BatDauGiaoDich();
                NhapHangDAO phieuDao = new NhapHangDAO(kn);
                MonNuocDAO monDao = new MonNuocDAO(kn);

                int? maCu = phieuDao.TheoXacNhan(phieu.MaXacNhan);
                if (maCu.HasValue) return maCu.Value;

                int ma = phieuDao.Them(phieu);
                for (int i = 0; i < phieu.ChiTiet.Count; i++)
                {
                    ChiTietPhieuNhap ct = phieu.ChiTiet[i];
                    MonNuoc monObj = monDao.KhoaVaLay(ct.MaMon);
                    if (monObj == null) throw new InvalidOperationException("Một món không còn tồn tại. Hãy tạo lại phiếu.");
                    monObj.TangTon(ct.SoLuong);
                    monDao.CapNhatTon(monObj);
                    phieuDao.ThemChiTiet(ma, ct);
                }
                kn.ChapNhanGiaoDich();
                return ma;
            }
        }
        catch (InvalidOperationException)
        {
            // Nếu lần lưu trước đã commit nhưng mất phản hồi, lấy lại phiếu cũ, không nhập lặp.
            using (MyConnection kn = new MyConnection())
            {
                int? maCu = new NhapHangDAO(kn).TheoXacNhan(phieu.MaXacNhan);
                if (maCu.HasValue) return maCu.Value;
            }
            throw;
        }
    }
}
