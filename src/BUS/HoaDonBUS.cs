using QuanLyQuanCafe.DAO;
using QuanLyQuanCafe.Entities;
namespace QuanLyQuanCafe.BUS;

public static class HoaDonBUS
{
    public static List<HoaDon> DanhSach(string tim)
    {
        NhanVienBUS.YeuCauDangNhap();
        using (MyConnection kn = new MyConnection())
        {
            List<HoaDon> tatCa = new HoaDonDAO(kn).DanhSach();
            string tuKhoa = (tim ?? "").Trim().ToLowerInvariant();
            if (tuKhoa == "") return tatCa;
            return tatCa.FindAll(h =>
                h.MaHD.ToString().Contains(tuKhoa) ||
                h.TenBan.ToLowerInvariant().Contains(tuKhoa) ||
                h.HoTen.ToLowerInvariant().Contains(tuKhoa) ||
                h.TrangThaiHienThi.ToLowerInvariant().Contains(tuKhoa));
        }
    }

    public static HoaDon ThongTin(int ma)
    {
        NhanVienBUS.YeuCauDangNhap();
        using (MyConnection kn = new MyConnection()) return new HoaDonDAO(kn).ThongTin(ma);
    }

    public static List<ChiTietHoaDon> ChiTiet(int ma)
    {
        NhanVienBUS.YeuCauDangNhap();
        using (MyConnection kn = new MyConnection()) return new HoaDonDAO(kn).ChiTiet(ma);
    }

    private static HoaDon KiemTraDangMo(HoaDonDAO dao, int ma)
    {
        HoaDon hd = dao.KhoaVaLay(ma);
        if (hd == null || !hd.DangMo())
            throw new InvalidOperationException("Hóa đơn đã thanh toán hoặc không còn tồn tại.");
        return hd;
    }

    public static int MoBan(int ban)
    {
        NhanVienBUS.YeuCauDangNhap();
        if (ban <= 0) throw new InvalidOperationException("Chọn bàn trước khi mở hóa đơn.");
        using (MyConnection kn = new MyConnection())
        {
            kn.BatDauGiaoDich();
            HoaDonDAO hd = new HoaDonDAO(kn);
            if (new BanDAO(kn).KhoaVaLay(ban) == null) throw new InvalidOperationException("Bàn không còn tồn tại.");
            if (hd.DemDangMo(ban, 0) > 0) throw new InvalidOperationException("Bàn đang phục vụ. Hãy chọn hóa đơn hiện có.");
            int ma = hd.Tao(ban, NhanVienBUS.MaNhanVien);
            kn.ChapNhanGiaoDich();
            return ma;
        }
    }

    public static void SuaBan(int ma, int ban)
    {
        NhanVienBUS.YeuCauDangNhap();
        if (ma <= 0 || ban <= 0) throw new InvalidOperationException("Chọn hóa đơn và bàn muốn sửa.");
        using (MyConnection kn = new MyConnection())
        {
            kn.BatDauGiaoDich();
            HoaDonDAO hd = new HoaDonDAO(kn);
            KiemTraDangMo(hd, ma);
            if (new BanDAO(kn).KhoaVaLay(ban) == null) throw new InvalidOperationException("Bàn không còn tồn tại.");
            if (hd.DemDangMo(ban, ma) > 0) throw new InvalidOperationException("Bàn được chọn đang phục vụ hóa đơn khác.");
            hd.SuaBan(ma, ban);
            kn.ChapNhanGiaoDich();
        }
    }

    public static void LuuChiTiet(int ma, int mon, int soLuong, string thaoTac)
    {
        NhanVienBUS.YeuCauDangNhap();
        if (ma <= 0) throw new InvalidOperationException("Chọn hóa đơn trước.");
        if (mon <= 0) throw new InvalidOperationException("Chọn món trong bảng chi tiết hoặc danh mục trước.");
        if (thaoTac != "Them" && thaoTac != "Sua" && thaoTac != "Xoa") throw new InvalidOperationException("Thao tác không hợp lệ.");
        if (thaoTac != "Xoa" && (soLuong < 1 || soLuong > 99999)) throw new InvalidOperationException("Số lượng phải từ 1 đến 99.999.");

        using (MyConnection kn = new MyConnection())
        {
            kn.BatDauGiaoDich();
            HoaDonDAO hdDao = new HoaDonDAO(kn);
            MonNuocDAO monDao = new MonNuocDAO(kn);

            HoaDon hd = KiemTraDangMo(hdDao, ma);
            MonNuoc monObj = monDao.KhoaVaLay(mon);
            if (monObj == null) throw new InvalidOperationException("Món không còn tồn tại.");

            int slCu = hdDao.SoLuong(ma, mon);
            if (thaoTac != "Them" && slCu == 0) throw new InvalidOperationException("Dòng món đã thay đổi. Hãy tải lại.");

            int slMoi = thaoTac == "Them" ? slCu + soLuong : thaoTac == "Sua" ? soLuong : 0;
            if (slMoi > 0)
            {
                var chiTietTam = new ChiTietHoaDon(ma, mon, monObj.TenMon, 1, monObj.Gia);
                chiTietTam.CapNhatSoLuong(slMoi);
            }

            int chenhLech = slMoi - slCu;
            if (chenhLech > 0) monObj.GiamTon(chenhLech);
            else if (chenhLech < 0) monObj.TangTon(-chenhLech);

            monDao.CapNhatTon(monObj);
            if (thaoTac == "Them") hdDao.ThemMon(ma, mon, soLuong, monObj.Gia);
            else if (thaoTac == "Sua") hdDao.SuaMon(ma, mon, soLuong);
            else hdDao.XoaMon(ma, mon);

            hd.ChiTiet = hdDao.ChiTiet(ma);
            if (hd.TinhTongTien() > int.MaxValue)
                throw new InvalidOperationException("Tổng tiền vượt giới hạn int (2.147.483.647 đ). Hãy giảm số lượng.");
            kn.ChapNhanGiaoDich();
        }
    }

    public static void ThanhToan(int ma)
    {
        NhanVienBUS.YeuCauDangNhap();
        using (MyConnection kn = new MyConnection())
        {
            kn.BatDauGiaoDich();
            HoaDonDAO hdDao = new HoaDonDAO(kn);
            HoaDon hd = KiemTraDangMo(hdDao, ma);
            hd.ChiTiet = hdDao.ChiTiet(ma);
            // Tồn đã trừ lúc gọi món; Entity tự kiểm tra và chốt tổng tiền, trạng thái, thời điểm thanh toán.
            hd.ChotThanhToan(DateTime.Now);
            hdDao.ThanhToan(hd);
            kn.ChapNhanGiaoDich();
        }
    }

    public static void Xoa(int ma)
    {
        NhanVienBUS.YeuCauDangNhap();
        using (MyConnection kn = new MyConnection())
        {
            kn.BatDauGiaoDich();
            HoaDonDAO hdDao = new HoaDonDAO(kn);
            MonNuocDAO monDao = new MonNuocDAO(kn);

            HoaDon hd = KiemTraDangMo(hdDao, ma);
            hd.ChiTiet = hdDao.ChiTiet(ma);
            for (int i = 0; i < hd.ChiTiet.Count; i++)
            {
                ChiTietHoaDon ct = hd.ChiTiet[i];
                MonNuoc monObj = monDao.KhoaVaLay(ct.MaMon);
                monObj.TangTon(ct.SoLuong);
                monDao.CapNhatTon(monObj);
            }
            hdDao.XoaChiTiet(ma);
            hdDao.Xoa(ma);
            kn.ChapNhanGiaoDich();
        }
    }
}
