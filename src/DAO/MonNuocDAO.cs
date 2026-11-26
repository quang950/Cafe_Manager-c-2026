using System.Data;
using QuanLyQuanCafe.Entities;
namespace QuanLyQuanCafe.DAO;

public class MonNuocDAO
{
    private MyConnection ketNoi;
    public MonNuocDAO(MyConnection ketNoi) { this.ketNoi = ketNoi; }

    private static MonNuoc DocDong(DataRow r)
    {
        return new MonNuoc(
            Convert.ToInt32(r["mamon"]),
            r["tenmon"].ToString(),
            LoaiMonHelper.FromString(r["loai"].ToString()),
            r["donvi"].ToString(),
            Convert.ToInt64(r["gia"]),
            Convert.ToInt32(r["soluongton"]));
    }

    public List<MonNuoc> DanhSach()
    {
        DataTable bang = ketNoi.Doc("SELECT mamon,tenmon,loai,donvi,gia,soluongton FROM monnuoc ORDER BY mamon");
        var ketQua = new List<MonNuoc>(bang.Rows.Count);
        for (int i = 0; i < bang.Rows.Count; i++) ketQua.Add(DocDong(bang.Rows[i]));
        return ketQua;
    }

    public List<MonNuoc> DanhSachTheoTen()
    {
        DataTable bang = ketNoi.Doc("SELECT mamon,tenmon,loai,donvi,gia,soluongton FROM monnuoc ORDER BY tenmon");
        var ketQua = new List<MonNuoc>(bang.Rows.Count);
        for (int i = 0; i < bang.Rows.Count; i++) ketQua.Add(DocDong(bang.Rows[i]));
        return ketQua;
    }

    public MonNuoc KhoaVaLay(int ma)
    {
        DataTable bang = ketNoi.Doc("SELECT mamon,tenmon,loai,donvi,gia,soluongton FROM monnuoc WHERE mamon=@ma FOR UPDATE",
            new string[] { "@ma" }, new object[] { ma });
        return bang.Rows.Count == 0 ? null : DocDong(bang.Rows[0]);
    }

    public void CapNhatTon(MonNuoc mon)
    {
        ketNoi.Ghi("UPDATE monnuoc SET soluongton=@ton WHERE mamon=@ma",
            new string[] { "@ma", "@ton" }, new object[] { mon.MaMon, mon.SoLuongTon });
    }

    public void Them(MonNuoc mon)
    {
        ketNoi.Ghi("INSERT INTO monnuoc (tenmon,loai,donvi,gia) VALUES (@ten,@loai,@donvi,@gia)",
            new string[] { "@ten", "@loai", "@donvi", "@gia" },
            new object[] { mon.TenMon, mon.Loai.ToDbString(), mon.DonVi, (int)mon.Gia });
        mon.MaMon = ketNoi.MaVuaThem;
    }

    public int Sua(MonNuoc mon)
    {
        return ketNoi.Ghi("UPDATE monnuoc SET tenmon=@ten,loai=@loai,donvi=@donvi,gia=@gia WHERE mamon=@ma",
            new string[] { "@ma", "@ten", "@loai", "@donvi", "@gia" },
            new object[] { mon.MaMon, mon.TenMon, mon.Loai.ToDbString(), mon.DonVi, (int)mon.Gia });
    }

    public int Xoa(int ma)
    {
        return ketNoi.Ghi("DELETE FROM monnuoc WHERE mamon=@ma", new string[] { "@ma" }, new object[] { ma });
    }
}
