using QuanLyQuanCafe.BUS;
using QuanLyQuanCafe.Entities;
namespace QuanLyQuanCafe;

public partial class FrmNhapHang : Form
{
    private PhieuNhap phieuDangLap = new();
    private int maPhieu = 0;
    private int maMonDangChon = 0;
    private bool daGhiNhan = false;
    private bool dangTai = false;

    public FrmNhapHang()
    {
        InitializeComponent();
        phieuDangLap = NhapHangBUS.TaoPhieuMoi();
    }
    private void Form_Load(object sender, EventArgs e)
    {
        if (NhanVienBUS.VaiTro != "Quản lý") return;
        TaiDanhMuc(); TaiPhieu(); TaoMoi();
    }
    private void Form_Shown(object sender, EventArgs e)
    {
        if (NhanVienBUS.VaiTro != "Quản lý") Close();
    }
    private void TaiDanhMuc()
    {
        try
        {
            cboNcc.DisplayMember = "TenNCC"; cboNcc.ValueMember = "MaNCC";
            cboNcc.DataSource = NhaCungCapBUS.NhapHang();
            cboMon.DisplayMember = "HienThiNhapHang"; cboMon.ValueMember = "MaMon";
            cboMon.DataSource = MonNuocBUS.NhapHang();
        }
        catch (InvalidOperationException ex) { lblTrangThai.Text = ex.Message; }
    }
    private void TaiPhieu(int chonMa = 0)
    {
        dangTai = true;
        try
        {
            dgvPhieu.DataSource = NhapHangBUS.DanhSach(txtTim.Text);
            dgvPhieu.ClearSelection();
            for (int i = 0; i < dgvPhieu.Rows.Count; i++)
                if (dgvPhieu.Rows[i].DataBoundItem is PhieuNhap pn && pn.MaPN == chonMa)
                { dgvPhieu.Rows[i].Selected = true; break; }
        }
        catch (InvalidOperationException ex) { lblTrangThai.Text = ex.Message; }
        finally { dangTai = false; }
        if (chonMa > 0) XemPhieu(chonMa);
    }
    private void ChoNhap(bool choPhep)
    {
        cboNcc.Enabled = choPhep; dtNgayNhap.Enabled = choPhep;
        cboMon.Enabled = choPhep; numSoLuong.Enabled = choPhep; numGiaNhap.Enabled = choPhep;
        btnThem.Enabled = choPhep; btnSua.Enabled = choPhep; btnXoa.Enabled = choPhep; btnGhiNhan.Enabled = choPhep;
    }
    private void CapNhatLuoiChiTiet()
    {
        dgvChiTiet.DataSource = null;
        dgvChiTiet.DataSource = new List<ChiTietPhieuNhap>(phieuDangLap.ChiTiet);
        dgvChiTiet.ClearSelection();
    }
    private void TaoMoi()
    {
        maPhieu = 0; maMonDangChon = 0; daGhiNhan = false;
        phieuDangLap = NhapHangBUS.TaoPhieuMoi();
        CapNhatLuoiChiTiet();
        dtNgayNhap.Value = DateTime.Now; numSoLuong.Value = 1; numGiaNhap.Value = 10000;
        lblPhieu.Text = "PHIẾU NHẬP MỚI\nChọn nhà cung cấp, thêm các dòng hàng rồi ghi nhận.";
        lblTong.Text = "TỔNG NHẬP: 0 đ";
        lblTrangThai.Text = "Chưa ghi nhận: tồn kho chưa thay đổi.";
        ChoNhap(true);
    }
    private void btnMoi_Click(object sender, EventArgs e)
    {
        if (!daGhiNhan && phieuDangLap.ChiTiet.Count > 0 && MessageBox.Show("Bỏ các dòng chưa ghi nhận để tạo phiếu mới?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        TaiDanhMuc(); TaoMoi(); dgvPhieu.ClearSelection();
    }
    private void txtTim_TextChanged(object sender, EventArgs e) { TaiPhieu(); }
    private void dgvPhieu_SelectionChanged(object sender, EventArgs e)
    {
        if (dangTai || dgvPhieu.SelectedRows.Count == 0) return;
        if (!daGhiNhan && phieuDangLap.ChiTiet.Count > 0 && MessageBox.Show("Bỏ các dòng chưa ghi nhận để xem phiếu đã nhập?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        { dangTai = true; dgvPhieu.ClearSelection(); dangTai = false; return; }
        if (dgvPhieu.SelectedRows[0].DataBoundItem is PhieuNhap pn) XemPhieu(pn.MaPN);
    }
    private void XemPhieu(int ma)
    {
        try
        {
            PhieuNhap phieu = NhapHangBUS.ThongTin(ma);
            if (phieu == null) { lblTrangThai.Text = "Phiếu không còn tồn tại."; return; }
            maPhieu = ma; daGhiNhan = true; maMonDangChon = 0;
            phieuDangLap = NhapHangBUS.TaoPhieuMoi();
            cboNcc.SelectedValue = phieu.MaNCC;
            dtNgayNhap.Value = phieu.NgayNhap;
            dgvChiTiet.DataSource = phieu.ChiTiet;
            lblPhieu.Text = "PHIẾU NHẬP #" + ma + " · ĐÃ GHI NHẬN\nNhân viên: " + phieu.HoTen;
            lblTong.Text = "TỔNG NHẬP: " + phieu.TongTien.ToString("N0") + " đ";
            lblTrangThai.Text = "Phiếu đã tăng tồn. Chỉ xem; không sửa, xóa hoặc ghi nhận lại.";
            ChoNhap(false);
        }
        catch (InvalidOperationException ex) { lblTrangThai.Text = ex.Message; }
    }
    private void dgvChiTiet_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvChiTiet.SelectedRows.Count == 0) return;
        if (dgvChiTiet.SelectedRows[0].DataBoundItem is not ChiTietPhieuNhap ct) return;
        maMonDangChon = ct.MaMon;
        cboMon.SelectedValue = maMonDangChon;
        numSoLuong.Value = ct.SoLuong;
        numGiaNhap.Value = ct.DonGiaNhap;
    }
    private void btnThem_Click(object sender, EventArgs e) { ThemSuaDong(true); }
    private void btnSua_Click(object sender, EventArgs e) { ThemSuaDong(false); }
    private void ThemSuaDong(bool them)
    {
        if (daGhiNhan) return;
        if (cboMon.SelectedItem is not MonNuoc monChon) { lblTrangThai.Text = "Cần có món/nước trước khi nhập hàng."; return; }
        int mon = them ? monChon.MaMon : maMonDangChon;
        try
        {
            NhapHangBUS.ThemSuaDong(phieuDangLap, mon, monChon.TenMon, Convert.ToInt32(numSoLuong.Value), Convert.ToInt64(numGiaNhap.Value), them);
            CapNhatLuoiChiTiet();
            lblTong.Text = "TỔNG NHẬP: " + phieuDangLap.TinhTongTien().ToString("N0") + " đ";
            lblTrangThai.Text = "Đã cập nhật dòng. Bấm Ghi nhận để tăng tồn.";
        }
        catch (InvalidOperationException ex) { lblTrangThai.Text = ex.Message; }
    }
    private void btnXoa_Click(object sender, EventArgs e)
    {
        if (daGhiNhan) return;
        try
        {
            NhapHangBUS.XoaDong(phieuDangLap, maMonDangChon);
            maMonDangChon = 0; CapNhatLuoiChiTiet();
            lblTong.Text = "TỔNG NHẬP: " + phieuDangLap.TinhTongTien().ToString("N0") + " đ";
            lblTrangThai.Text = "Đã bỏ dòng chưa ghi nhận. Tồn kho chưa thay đổi.";
        }
        catch (InvalidOperationException ex) { lblTrangThai.Text = ex.Message; }
    }
    private void btnGhiNhan_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("Ghi nhận phiếu và tăng tồn kho? Phiếu đã ghi nhận sẽ không được sửa/xóa.", "Xác nhận nhập hàng", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        GhiNhan();
    }
    private void GhiNhan()
    {
        if (daGhiNhan) { lblTrangThai.Text = "Phiếu này đã ghi nhận; không tăng tồn lần nữa."; return; }
        if (cboNcc.SelectedValue == null) { lblTrangThai.Text = "Chọn nhà cung cấp trước."; return; }
        try
        {
            phieuDangLap.MaNCC = Convert.ToInt32(cboNcc.SelectedValue);
            phieuDangLap.NgayNhap = dtNgayNhap.Value;
            int daLuu = NhapHangBUS.GhiNhan(phieuDangLap);
            maPhieu = daLuu; daGhiNhan = true; ChoNhap(false);
            txtTim.Clear(); TaiDanhMuc(); TaiPhieu(daLuu);
            lblTrangThai.Text = "Đã ghi nhận phiếu và tăng tồn kho.";
        }
        catch (InvalidOperationException ex) { lblTrangThai.Text = ex.Message; }
    }
}
