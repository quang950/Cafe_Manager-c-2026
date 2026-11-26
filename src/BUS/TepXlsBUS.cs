using System.Data;
using System.Globalization;
using QuanLyQuanCafe.DAO;
using QuanLyQuanCafe.Entities;
namespace QuanLyQuanCafe.BUS;

public static class TepXlsBUS
{
    private static void KiemTraLoai(int loai) { NhanVienBUS.YeuCauQuanLy(); if (loai < 0 || loai > 3) throw new InvalidOperationException("Danh mục không hợp lệ."); }

    public static DataTable MauNhap(int loai)
    {
        KiemTraLoai(loai);
        DataTable b = new DataTable();
        string[] cot = loai == 0 ? new string[] { "Tên món", "Loại", "Đơn vị", "Giá bán" }
            : loai == 1 ? new string[] { "Tên bàn", "Số chỗ" }
            : loai == 2 ? new string[] { "Tên nhà cung cấp", "Số điện thoại", "Địa chỉ" }
            : new string[] { "Mã nhân viên", "Họ tên", "Số điện thoại", "Tên đăng nhập", "Vai trò" };
        for (int i = 0; i < cot.Length; i++) b.Columns.Add(cot[i]);
        return b;
    }

    public static DataTable DanhMuc(int loai)
    {
        KiemTraLoai(loai);
        DataTable b = MauNhap(loai);
        if (loai == 0)
            foreach (MonNuoc m in MonNuocBUS.DanhSach("")) b.Rows.Add(m.TenMon, m.LoaiHienThi, m.DonVi, m.Gia);
        else if (loai == 1)
            foreach (Ban ban in BanBUS.DanhSach("")) b.Rows.Add(ban.TenBan, ban.SoCho);
        else if (loai == 2)
            foreach (NhaCungCap ncc in NhaCungCapBUS.DanhSach("")) b.Rows.Add(ncc.TenNCC, ncc.Sdt, ncc.DiaChi);
        else
            foreach (NhanVien nv in NhanVienBUS.DanhSach("")) b.Rows.Add(nv.MaNV, nv.HoTen, nv.Sdt, nv.TenDangNhap, nv.VaiTroHienThi);
        return b;
    }

    public static void Xuat(string path, DataTable b)
    {
        NhanVienBUS.YeuCauQuanLy();
        if (!string.Equals(Path.GetExtension(path), ".xls", StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Hãy chọn định dạng .xls.");
        try { TepXlsDAO.Ghi(path, b); }
        catch (IOException ex) { throw new InvalidOperationException("Không ghi được file. Hãy đóng file đang mở và thử lại.", ex); }
        catch (UnauthorizedAccessException ex) { throw new InvalidOperationException("Không có quyền ghi vào thư mục này.", ex); }
    }

    public static DataTable Doc(string path, int loai)
    {
        KiemTraLoai(loai);
        if (loai == 3) throw new InvalidOperationException("Nhân viên chỉ cho phép xuất thông tin.");
        if (!string.Equals(Path.GetExtension(path), ".xls", StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Chỉ nhận file .xls.");
        DataTable b;
        try { b = TepXlsDAO.Doc(path); }
        catch (Exception ex) when (ex is not InvalidOperationException) { throw new InvalidOperationException("Không đọc được file XLS. Hãy dùng file mẫu của phần mềm.", ex); }
        KiemTraCot(b, loai); return b;
    }

    private static void KiemTraCot(DataTable b, int loai)
    {
        DataTable mau = MauNhap(loai);
        if (b.Columns.Count != mau.Columns.Count) throw new InvalidOperationException("Số cột không đúng file mẫu. Không nhập cột tồn kho hay chứng từ.");
        for (int i = 0; i < mau.Columns.Count; i++) if (b.Columns[i].ColumnName != mau.Columns[i].ColumnName) throw new InvalidOperationException("Cột " + (i + 1) + " phải là: " + mau.Columns[i].ColumnName);
    }

    public static int Nhap(int loai, DataTable b)
    {
        KiemTraLoai(loai); if (loai == 3) throw new InvalidOperationException("Không nhập nhân viên từ Excel.");
        KiemTraCot(b, loai); if (b.Rows.Count == 0 || b.Rows.Count > 5000) throw new InvalidOperationException("File cần có từ 1 đến 5000 dòng dữ liệu.");
        using (MyConnection kn = new MyConnection())
        {
            kn.BatDauGiaoDich();
            var tenHienCo = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (loai == 0) foreach (var m in new MonNuocDAO(kn).DanhSach()) tenHienCo.Add(m.TenMon);
            else if (loai == 1) foreach (var ban in new BanDAO(kn).DanhSach()) tenHienCo.Add(ban.TenBan);
            else foreach (var ncc in new NhaCungCapDAO(kn).DanhSach()) tenHienCo.Add(ncc.TenNCC);

            var tenTrongFile = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < b.Rows.Count; i++)
            {
                try
                {
                    string ten = b.Rows[i][0].ToString().Trim();
                    if (tenHienCo.Contains(ten)) throw new InvalidOperationException("Tên đã tồn tại: " + ten);
                    if (!tenTrongFile.Add(ten)) throw new InvalidOperationException("Tên bị trùng trong file: " + ten);
                    if (loai == 0)
                    {
                        if (!int.TryParse(b.Rows[i][3].ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int gia))
                            throw new InvalidOperationException("Giá bán phải là số nguyên, ví dụ 50000.");
                        LoaiMon loaiMon = LoaiMonHelper.FromString(b.Rows[i][1].ToString().Trim());
                        MonNuoc mon = MonNuoc.TaoMoi(ten, loaiMon, b.Rows[i][2].ToString().Trim(), gia);
                        new MonNuocDAO(kn).Them(mon);
                    }
                    else if (loai == 1)
                    {
                        if (!int.TryParse(b.Rows[i][1].ToString(), out int so))
                            throw new InvalidOperationException("Số chỗ phải là số nguyên.");
                        Ban ban = Ban.TaoMoi(ten, so);
                        new BanDAO(kn).Them(ban);
                    }
                    else
                    {
                        NhaCungCap ncc = NhaCungCap.TaoMoi(ten, b.Rows[i][1].ToString().Trim(), b.Rows[i][2].ToString().Trim());
                        new NhaCungCapDAO(kn).Them(ncc);
                    }
                }
                catch (InvalidOperationException ex) { throw new InvalidOperationException("Dòng Excel " + (i + 2) + ": " + ex.Message, ex); }
            }
            kn.ChapNhanGiaoDich(); return b.Rows.Count;
        }
    }
}
