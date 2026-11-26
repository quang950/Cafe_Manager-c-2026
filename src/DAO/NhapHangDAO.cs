using System.Data;
using QuanLyQuanCafe.Entities;
namespace QuanLyQuanCafe.DAO;

public class NhapHangDAO
{
    private MyConnection ketNoi;
    public NhapHangDAO(MyConnection ketNoi) { this.ketNoi = ketNoi; }

    private static PhieuNhap DocPhieu(DataRow r)
    {
        int maNCC = r.Table.Columns.Contains("mancc") ? Convert.ToInt32(r["mancc"]) : 0;
        int maNV = r.Table.Columns.Contains("manv") ? Convert.ToInt32(r["manv"]) : 0;
        string maXacNhan = r.Table.Columns.Contains("maxacnhan") ? r["maxacnhan"].ToString() : "";
        string tenNCC = r.Table.Columns.Contains("tenncc") ? r["tenncc"].ToString() : "";
        string hoTen = r.Table.Columns.Contains("hoten") ? r["hoten"].ToString() : "";
        return new PhieuNhap(
            Convert.ToInt32(r["mapn"]),
            maNCC,
            maNV,
            Convert.ToDateTime(r["ngaynhap"]),
            Convert.ToInt64(r["tongtien"]),
            maXacNhan,
            tenNCC,
            hoTen);
    }

    public List<PhieuNhap> DanhSach()
    {
        DataTable bang = ketNoi.Doc("SELECT p.mapn,p.mancc,p.manv,n.tenncc,p.ngaynhap,p.tongtien,p.maxacnhan FROM phieunhap p JOIN nhacungcap n ON p.mancc=n.mancc ORDER BY p.mapn DESC");
        var ketQua = new List<PhieuNhap>(bang.Rows.Count);
        for (int i = 0; i < bang.Rows.Count; i++) ketQua.Add(DocPhieu(bang.Rows[i]));
        return ketQua;
    }

    public PhieuNhap ThongTin(int ma)
    {
        DataTable bang = ketNoi.Doc("SELECT p.*,n.hoten,c.tenncc FROM phieunhap p JOIN nhanvien n ON p.manv=n.manv JOIN nhacungcap c ON p.mancc=c.mancc WHERE p.mapn=@ma",
            new string[] { "@ma" }, new object[] { ma });
        if (bang.Rows.Count == 0) return null;
        PhieuNhap pn = DocPhieu(bang.Rows[0]);
        pn.ChiTiet = ChiTiet(ma);
        return pn;
    }

    public List<ChiTietPhieuNhap> ChiTiet(int ma)
    {
        DataTable bang = ketNoi.Doc("SELECT c.mamon,m.tenmon,c.soluong,c.dongianhap FROM chitietphieunhap c JOIN monnuoc m ON c.mamon=m.mamon WHERE c.mapn=@ma ORDER BY c.mamon",
            new string[] { "@ma" }, new object[] { ma });
        var ketQua = new List<ChiTietPhieuNhap>(bang.Rows.Count);
        for (int i = 0; i < bang.Rows.Count; i++)
        {
            DataRow r = bang.Rows[i];
            ketQua.Add(new ChiTietPhieuNhap(ma, Convert.ToInt32(r["mamon"]), r["tenmon"].ToString(), Convert.ToInt32(r["soluong"]), Convert.ToInt64(r["dongianhap"])));
        }
        return ketQua;
    }

    public int? TheoXacNhan(string xacNhan)
    {
        DataTable bang = ketNoi.Doc("SELECT mapn FROM phieunhap WHERE maxacnhan=@xacNhan",
            new string[] { "@xacNhan" }, new object[] { xacNhan });
        return bang.Rows.Count == 0 ? null : Convert.ToInt32(bang.Rows[0]["mapn"]);
    }

    public int Them(PhieuNhap pn)
    {
        ketNoi.Ghi("INSERT INTO phieunhap (mancc,manv,ngaynhap,tongtien,maxacnhan) VALUES (@ncc,@nv,@ngay,@tong,@xacNhan)",
            new string[] { "@ncc", "@nv", "@ngay", "@tong", "@xacNhan" },
            new object[] { pn.MaNCC, pn.MaNV, pn.NgayNhap, (int)pn.TongTien, pn.MaXacNhan });
        pn.MaPN = ketNoi.MaVuaThem;
        return pn.MaPN;
    }

    public void ThemChiTiet(int ma, ChiTietPhieuNhap ct)
    {
        ketNoi.Ghi("INSERT INTO chitietphieunhap (mapn,mamon,soluong,dongianhap) VALUES (@ma,@mon,@sl,@gia)",
            new string[] { "@ma", "@mon", "@sl", "@gia" },
            new object[] { ma, ct.MaMon, ct.SoLuong, (int)ct.DonGiaNhap });
    }
}
