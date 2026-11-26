using System.Data;
using QuanLyQuanCafe.Entities;
namespace QuanLyQuanCafe.DAO;

public class BanDAO
{
    private MyConnection ketNoi;
    public BanDAO(MyConnection ketNoi) { this.ketNoi = ketNoi; }

    private static Ban DocDong(DataRow r)
    {
        bool dangPhucVu = r.Table.Columns.Contains("trangthai") && r["trangthai"].ToString() == "Đang phục vụ";
        return new Ban(Convert.ToInt32(r["maban"]), r["tenban"].ToString(), Convert.ToInt32(r["socho"]), dangPhucVu);
    }

    public List<Ban> DanhSach()
    {
        DataTable bang = ketNoi.Doc("SELECT b.maban,b.tenban,b.socho,CASE WHEN EXISTS (SELECT 1 FROM hoadon h WHERE h.maban=b.maban AND h.trangthai='Chưa thanh toán') THEN 'Đang phục vụ' ELSE 'Trống' END AS trangthai FROM ban b ORDER BY b.maban");
        var ketQua = new List<Ban>(bang.Rows.Count);
        for (int i = 0; i < bang.Rows.Count; i++) ketQua.Add(DocDong(bang.Rows[i]));
        return ketQua;
    }

    public Ban KhoaVaLay(int ma)
    {
        DataTable bang = ketNoi.Doc("SELECT maban,tenban,socho FROM ban WHERE maban=@ma FOR UPDATE", new string[] { "@ma" }, new object[] { ma });
        return bang.Rows.Count == 0 ? null : DocDong(bang.Rows[0]);
    }

    public void Them(Ban ban)
    {
        ketNoi.Ghi("INSERT INTO ban (tenban,socho) VALUES (@ten,@soCho)", new string[] { "@ten", "@soCho" }, new object[] { ban.TenBan, ban.SoCho });
        ban.MaBan = ketNoi.MaVuaThem;
    }

    public int Sua(Ban ban)
    {
        return ketNoi.Ghi("UPDATE ban SET tenban=@ten,socho=@soCho WHERE maban=@ma", new string[] { "@ma", "@ten", "@soCho" }, new object[] { ban.MaBan, ban.TenBan, ban.SoCho });
    }

    public int Xoa(int ma)
    {
        return ketNoi.Ghi("DELETE FROM ban WHERE maban=@ma", new string[] { "@ma" }, new object[] { ma });
    }
}
