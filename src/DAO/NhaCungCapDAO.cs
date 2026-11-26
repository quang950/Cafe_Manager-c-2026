using System.Data;
using QuanLyQuanCafe.Entities;
namespace QuanLyQuanCafe.DAO;

public class NhaCungCapDAO
{
    private MyConnection ketNoi;
    public NhaCungCapDAO(MyConnection ketNoi) { this.ketNoi = ketNoi; }

    private static NhaCungCap DocDong(DataRow r)
    {
        return new NhaCungCap(
            Convert.ToInt32(r["mancc"]),
            r["tenncc"].ToString(),
            r.Table.Columns.Contains("sdt") ? r["sdt"].ToString() : "",
            r.Table.Columns.Contains("diachi") ? r["diachi"].ToString() : "");
    }

    public List<NhaCungCap> DanhSach()
    {
        DataTable bang = ketNoi.Doc("SELECT mancc,tenncc,sdt,diachi FROM nhacungcap ORDER BY mancc");
        var ketQua = new List<NhaCungCap>(bang.Rows.Count);
        for (int i = 0; i < bang.Rows.Count; i++) ketQua.Add(DocDong(bang.Rows[i]));
        return ketQua;
    }

    public List<NhaCungCap> NhapHang()
    {
        DataTable bang = ketNoi.Doc("SELECT mancc,tenncc,sdt,diachi FROM nhacungcap ORDER BY tenncc");
        var ketQua = new List<NhaCungCap>(bang.Rows.Count);
        for (int i = 0; i < bang.Rows.Count; i++) ketQua.Add(DocDong(bang.Rows[i]));
        return ketQua;
    }

    public void Them(NhaCungCap ncc)
    {
        ketNoi.Ghi("INSERT INTO nhacungcap (tenncc,sdt,diachi) VALUES (@ten,@sdt,@diaChi)",
            new string[] { "@ten", "@sdt", "@diaChi" },
            new object[] { ncc.TenNCC, ncc.Sdt, ncc.DiaChi });
        ncc.MaNCC = ketNoi.MaVuaThem;
    }

    public int Sua(NhaCungCap ncc)
    {
        return ketNoi.Ghi("UPDATE nhacungcap SET tenncc=@ten,sdt=@sdt,diachi=@diaChi WHERE mancc=@ma",
            new string[] { "@ma", "@ten", "@sdt", "@diaChi" },
            new object[] { ncc.MaNCC, ncc.TenNCC, ncc.Sdt, ncc.DiaChi });
    }

    public int Xoa(int ma)
    {
        return ketNoi.Ghi("DELETE FROM nhacungcap WHERE mancc=@ma", new string[] { "@ma" }, new object[] { ma });
    }
}
