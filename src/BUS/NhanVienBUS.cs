using QuanLyQuanCafe.DAO;
using QuanLyQuanCafe.Entities;
namespace QuanLyQuanCafe.BUS;

public static class NhanVienBUS
{
    public static bool SuDungPhienAsync { get; set; } = false;
    private static NhanVien _nguoiDungHienTai;
    private static readonly AsyncLocal<NhanVien> _asyncNguoiDung = new();

    public static NhanVien NguoiDungHienTai
    {
        get => SuDungPhienAsync ? _asyncNguoiDung.Value : _nguoiDungHienTai;
        private set { if (SuDungPhienAsync) _asyncNguoiDung.Value = value; else _nguoiDungHienTai = value; }
    }

    public static int MaNhanVien => NguoiDungHienTai?.MaNV ?? 0;
    public static string TenNhanVien => NguoiDungHienTai?.HoTen ?? "";
    public static string VaiTro => NguoiDungHienTai?.VaiTroHienThi ?? "";

    public static void DatPhien(int ma, string ten, string vaiTro)
    {
        NguoiDungHienTai = ma > 0 ? new NhanVien(ma, ten, "", "", "", VaiTroHelper.FromString(vaiTro)) : null;
    }

    public static void YeuCauDangNhap()
    {
        if (NguoiDungHienTai == null || NguoiDungHienTai.MaNV <= 0)
            throw new InvalidOperationException("Bạn cần đăng nhập trước.");
    }

    public static void YeuCauQuanLy()
    {
        YeuCauDangNhap();
        if (!NguoiDungHienTai.LaQuanLy())
            throw new InvalidOperationException("Chức năng này chỉ dành cho quản lý.");
    }

    public static void DangXuat() => NguoiDungHienTai = null;

    public static void DangNhap(string ten, string matKhau)
    {
        DangXuat();
        if ((ten ?? "").Trim() == "" || string.IsNullOrEmpty(matKhau))
            throw new InvalidOperationException("Vui lòng nhập tài khoản và mật khẩu.");
        using (MyConnection kn = new MyConnection())
        {
            NhanVien nv = new NhanVienDAO(kn).TheoTen(ten.Trim());
            if (nv == null || !nv.XacThucMatKhau(matKhau))
                throw new InvalidOperationException("Tài khoản hoặc mật khẩu không đúng.");
            NguoiDungHienTai = nv;
        }
    }

    public static List<NhanVien> DanhSach(string tim)
    {
        YeuCauQuanLy();
        using (MyConnection kn = new MyConnection())
        {
            List<NhanVien> tatCa = new NhanVienDAO(kn).DanhSach();
            string tuKhoa = (tim ?? "").Trim().ToLowerInvariant();
            if (tuKhoa == "") return tatCa;
            return tatCa.FindAll(n =>
                n.MaNV.ToString().Contains(tuKhoa) ||
                n.HoTen.ToLowerInvariant().Contains(tuKhoa) ||
                n.Sdt.ToLowerInvariant().Contains(tuKhoa) ||
                n.TenDangNhap.ToLowerInvariant().Contains(tuKhoa) ||
                n.VaiTroHienThi.ToLowerInvariant().Contains(tuKhoa));
        }
    }

    public static void Them(string hoten, string sdt, string ten, string vaiTro, string matKhau)
    {
        YeuCauQuanLy();
        NhanVien nv = NhanVien.TaoMoi(hoten, sdt, ten, VaiTroHelper.FromString(vaiTro), matKhau);
        using (MyConnection kn = new MyConnection()) new NhanVienDAO(kn).Them(nv);
    }

    public static void Sua(int ma, string hoten, string sdt, string ten, string vaiTro)
    {
        YeuCauQuanLy();
        if (ma <= 0) throw new InvalidOperationException("Chọn một dòng cần sửa.");
        VaiTro vt = VaiTroHelper.FromString(vaiTro);
        var nv = new NhanVien { MaNV = ma };
        nv.CapNhatHoSo(hoten, sdt, ten, vt);
        if (ma == MaNhanVien && !nv.LaQuanLy())
            throw new InvalidOperationException("Không được tự hạ vai trò tài khoản đang đăng nhập.");
        using (MyConnection kn = new MyConnection())
            if (new NhanVienDAO(kn).Sua(nv) == 0)
                throw new InvalidOperationException("Nhân viên không còn tồn tại. Hãy tải lại.");
    }

    public static void Xoa(int ma)
    {
        YeuCauQuanLy();
        if (ma <= 0) throw new InvalidOperationException("Chọn một dòng cần xóa.");
        if (ma == MaNhanVien) throw new InvalidOperationException("Không thể xóa tài khoản đang đăng nhập.");
        using (MyConnection kn = new MyConnection())
            if (new NhanVienDAO(kn).Xoa(ma) == 0) throw new InvalidOperationException("Nhân viên không còn tồn tại.");
    }

    public static void DoiMatKhau(string cu, string moi, string xacNhan)
    {
        YeuCauDangNhap();
        if (moi != xacNhan) throw new InvalidOperationException("Mật khẩu nhập lại chưa khớp.");
        using (MyConnection kn = new MyConnection())
        {
            NhanVienDAO dao = new NhanVienDAO(kn);
            NhanVien nv = dao.TheoMa(MaNhanVien);
            if (nv == null || !nv.XacThucMatKhau(cu))
                throw new InvalidOperationException("Mật khẩu hiện tại không đúng.");
            string matKhauCuBam = nv.MatKhau;
            nv.DoiMatKhau(moi);
            if (dao.DoiMatKhau(nv.MaNV, matKhauCuBam, nv.MatKhau) == 0)
                throw new InvalidOperationException("Mật khẩu đã thay đổi ở phiên khác. Hãy thử lại.");
        }
    }
}
