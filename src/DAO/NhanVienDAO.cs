using System.Data;
using QuanLyQuanCafe.Entities;
namespace QuanLyQuanCafe.DAO;

public class NhanVienDAO
{
    private MyConnection ketNoi;
    public NhanVienDAO(MyConnection ketNoi) { this.ketNoi = ketNoi; }

    private static NhanVien DocDong(DataRow r)
    {
        string matKhau = r.Table.Columns.Contains("matkhau") ? r["matkhau"].ToString() : "";
        return new NhanVien(
            Convert.ToInt32(r["manv"]),
            r["hoten"].ToString(),
            r["sdt"].ToString(),
            r["tendangnhap"].ToString(),
            matKhau,
            VaiTroHelper.FromString(r["vaitro"].ToString()));
    }

    public List<NhanVien> DanhSach()
    {
        DataTable bang = ketNoi.Doc("SELECT manv,hoten,sdt,tendangnhap,vaitro FROM nhanvien ORDER BY manv");
        var ketQua = new List<NhanVien>(bang.Rows.Count);
        for (int i = 0; i < bang.Rows.Count; i++) ketQua.Add(DocDong(bang.Rows[i]));
        return ketQua;
    }

    public NhanVien TheoTen(string ten)
    {
        DataTable bang = ketNoi.Doc("SELECT * FROM nhanvien WHERE tendangnhap=@ten", new string[] { "@ten" }, new object[] { ten });
        return bang.Rows.Count == 0 ? null : DocDong(bang.Rows[0]);
    }

    public NhanVien TheoMa(int ma)
    {
        DataTable bang = ketNoi.Doc("SELECT * FROM nhanvien WHERE manv=@ma", new string[] { "@ma" }, new object[] { ma });
        return bang.Rows.Count == 0 ? null : DocDong(bang.Rows[0]);
    }

    public void Them(NhanVien nv)
    {
        ketNoi.Ghi("INSERT INTO nhanvien (hoten,sdt,tendangnhap,vaitro,matkhau) VALUES (@hoten,@sdt,@ten,@vaiTro,@matKhau)",
            new string[] { "@hoten", "@sdt", "@ten", "@vaiTro", "@matKhau" },
            new object[] { nv.HoTen, nv.Sdt, nv.TenDangNhap, nv.VaiTro.ToDbString(), nv.MatKhau });
        nv.MaNV = ketNoi.MaVuaThem;
    }

    public int Sua(NhanVien nv)
    {
        return ketNoi.Ghi("UPDATE nhanvien SET hoten=@hoten,sdt=@sdt,tendangnhap=@ten,vaitro=@vaiTro WHERE manv=@ma",
            new string[] { "@ma", "@hoten", "@sdt", "@ten", "@vaiTro" },
            new object[] { nv.MaNV, nv.HoTen, nv.Sdt, nv.TenDangNhap, nv.VaiTro.ToDbString() });
    }

    public int Xoa(int ma)
    {
        return ketNoi.Ghi("DELETE FROM nhanvien WHERE manv=@ma", new string[] { "@ma" }, new object[] { ma });
    }

    public int DoiMatKhau(int ma, string cu, string moi)
    {
        return ketNoi.Ghi("UPDATE nhanvien SET matkhau=@moi WHERE manv=@ma AND matkhau=@cu",
            new string[] { "@ma", "@cu", "@moi" }, new object[] { ma, cu, moi });
    }
}
