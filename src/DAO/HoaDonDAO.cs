using System.Data;
using QuanLyQuanCafe.Entities;
namespace QuanLyQuanCafe.DAO;

public class HoaDonDAO
{
    private MyConnection ketNoi;
    public HoaDonDAO(MyConnection ketNoi) { this.ketNoi = ketNoi; }

    private static HoaDon DocHoaDon(DataRow r)
    {
        DateTime? ngayTT = r["ngaythanhtoan"] == DBNull.Value ? null : Convert.ToDateTime(r["ngaythanhtoan"]);
        string tenBan = r.Table.Columns.Contains("tenban") ? r["tenban"].ToString() : "";
        string hoTen = r.Table.Columns.Contains("hoten") ? r["hoten"].ToString() : "";
        int maNV = r.Table.Columns.Contains("manv") ? Convert.ToInt32(r["manv"]) : 0;
        return new HoaDon(
            Convert.ToInt32(r["mahd"]),
            Convert.ToInt32(r["maban"]),
            maNV,
            Convert.ToDateTime(r["ngaylap"]),
            ngayTT,
            TrangThaiHoaDonHelper.FromString(r["trangthai"].ToString()),
            Convert.ToInt64(r["tongtien"]),
            tenBan,
            hoTen);
    }

    private static ChiTietHoaDon DocChiTiet(int maHD, DataRow r)
    {
        return new ChiTietHoaDon(
            maHD,
            Convert.ToInt32(r["mamon"]),
            r["tenmon"].ToString(),
            Convert.ToInt32(r["soluong"]),
            Convert.ToInt64(r["dongia"]));
    }

    public List<HoaDon> DanhSach()
    {
        DataTable bang = ketNoi.Doc("SELECT h.mahd,h.maban,h.manv,b.tenban,n.hoten,h.ngaylap,h.ngaythanhtoan,h.trangthai,h.tongtien FROM hoadon h JOIN ban b ON h.maban=b.maban JOIN nhanvien n ON h.manv=n.manv ORDER BY h.mahd DESC");
        var ketQua = new List<HoaDon>(bang.Rows.Count);
        for (int i = 0; i < bang.Rows.Count; i++) ketQua.Add(DocHoaDon(bang.Rows[i]));
        return ketQua;
    }

    public HoaDon ThongTin(int ma)
    {
        DataTable bang = ketNoi.Doc("SELECT h.*,b.tenban,n.hoten FROM hoadon h JOIN ban b ON h.maban=b.maban JOIN nhanvien n ON h.manv=n.manv WHERE h.mahd=@ma",
            new string[] { "@ma" }, new object[] { ma });
        return bang.Rows.Count == 0 ? null : DocHoaDon(bang.Rows[0]);
    }

    public HoaDon KhoaVaLay(int ma)
    {
        DataTable bang = ketNoi.Doc("SELECT * FROM hoadon WHERE mahd=@ma FOR UPDATE",
            new string[] { "@ma" }, new object[] { ma });
        return bang.Rows.Count == 0 ? null : DocHoaDon(bang.Rows[0]);
    }

    public int DemDangMo(int ban, int boQua)
    {
        return Convert.ToInt32(ketNoi.Doc("SELECT COUNT(*) FROM hoadon WHERE maban=@ban AND trangthai='Chưa thanh toán' AND mahd<>@boQua",
            new string[] { "@ban", "@boQua" }, new object[] { ban, boQua }).Rows[0][0]);
    }

    public int Tao(int ban, int nv)
    {
        ketNoi.Ghi("INSERT INTO hoadon (maban,manv) VALUES (@ban,@nv)",
            new string[] { "@ban", "@nv" }, new object[] { ban, nv });
        return ketNoi.MaVuaThem;
    }

    public void SuaBan(int ma, int ban)
    {
        ketNoi.Ghi("UPDATE hoadon SET maban=@ban WHERE mahd=@ma",
            new string[] { "@ma", "@ban" }, new object[] { ma, ban });
    }

    public List<ChiTietHoaDon> ChiTiet(int ma)
    {
        DataTable bang = ketNoi.Doc("SELECT c.mamon,m.tenmon,c.soluong,c.dongia FROM chitiethoadon c JOIN monnuoc m ON c.mamon=m.mamon WHERE c.mahd=@ma ORDER BY c.mamon",
            new string[] { "@ma" }, new object[] { ma });
        var ketQua = new List<ChiTietHoaDon>(bang.Rows.Count);
        for (int i = 0; i < bang.Rows.Count; i++) ketQua.Add(DocChiTiet(ma, bang.Rows[i]));
        return ketQua;
    }

    public int SoLuong(int ma, int mon)
    {
        return Convert.ToInt32(ketNoi.Doc("SELECT COALESCE(SUM(soluong),0) FROM chitiethoadon WHERE mahd=@ma AND mamon=@mon",
            new string[] { "@ma", "@mon" }, new object[] { ma, mon }).Rows[0][0]);
    }

    public void ThemMon(int ma, int mon, int sl, long gia)
    {
        ketNoi.Ghi("INSERT INTO chitiethoadon (mahd,mamon,soluong,dongia) VALUES (@ma,@mon,@sl,@gia) ON DUPLICATE KEY UPDATE soluong=soluong+@sl",
            new string[] { "@ma", "@mon", "@sl", "@gia" }, new object[] { ma, mon, sl, (int)gia });
    }

    public void SuaMon(int ma, int mon, int sl)
    {
        ketNoi.Ghi("UPDATE chitiethoadon SET soluong=@sl WHERE mahd=@ma AND mamon=@mon",
            new string[] { "@ma", "@mon", "@sl" }, new object[] { ma, mon, sl });
    }

    public void XoaMon(int ma, int mon)
    {
        ketNoi.Ghi("DELETE FROM chitiethoadon WHERE mahd=@ma AND mamon=@mon",
            new string[] { "@ma", "@mon" }, new object[] { ma, mon });
    }

    public void CapNhatTong(int ma, long tong)
    {
        ketNoi.Ghi("UPDATE hoadon SET tongtien=@tong WHERE mahd=@ma",
            new string[] { "@ma", "@tong" }, new object[] { ma, (int)tong });
    }

    public void ThanhToan(HoaDon hd)
    {
        ketNoi.Ghi("UPDATE hoadon SET tongtien=@tong,trangthai=@tt,ngaythanhtoan=@ngay WHERE mahd=@ma",
            new string[] { "@ma", "@tong", "@tt", "@ngay" },
            new object[] { hd.MaHD, (int)hd.TongTien, hd.TrangThai.ToDbString(), hd.NgayThanhToan ?? DateTime.Now });
    }

    public void XoaChiTiet(int ma)
    {
        ketNoi.Ghi("DELETE FROM chitiethoadon WHERE mahd=@ma", new string[] { "@ma" }, new object[] { ma });
    }

    public void Xoa(int ma)
    {
        ketNoi.Ghi("DELETE FROM hoadon WHERE mahd=@ma", new string[] { "@ma" }, new object[] { ma });
    }
}
