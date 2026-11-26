using QuanLyQuanCafe.BUS;
using QuanLyQuanCafe.Entities;
namespace QuanLyQuanCafe;

public partial class FrmMonNuoc : Form
{
    private int maDangChon=0;
    public FrmMonNuoc() { InitializeComponent(); }
    private void Form_Shown(object sender, EventArgs e)
    {
        if (NhanVienBUS.VaiTro!="Quản lý") Close();
    }
    private void Form_Load(object sender, EventArgs e)
    {
        if (NhanVienBUS.VaiTro != "Quản lý") return;
        TaiDuLieu();
        LamMoi();
    }
    private void TaiDuLieu()
    {
        try
        {
            dgvDuLieu.DataSource=MonNuocBUS.DanhSach(txtTim.Text);
            lblTrangThai.Text=dgvDuLieu.Rows.Count+" bản ghi. Chọn một dòng để sửa hoặc xóa.";
        }
        catch (InvalidOperationException ex) { lblTrangThai.Text=ex.Message; }
    }
    private void txtTim_TextChanged(object sender, EventArgs e) { TaiDuLieu(); }
    private void LamMoi()
    {
        maDangChon=0;
        dgvDuLieu.ClearSelection();
        txttenmon.Clear();
        txtloai.SelectedIndex=0;
        txtdonvi.Clear();
        txtgia.Value=1;
        txtTon.Value=0;
    }
    private void btnMoi_Click(object sender, EventArgs e) { LamMoi(); }
    private void dgvDuLieu_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvDuLieu.SelectedRows.Count==0) return;
        if (dgvDuLieu.SelectedRows[0].DataBoundItem is not MonNuoc mon) return;
        maDangChon=mon.MaMon;
        txttenmon.Text=mon.TenMon;
        txtloai.Text=mon.LoaiHienThi;
        txtdonvi.Text=mon.DonVi;
        txtgia.Value=mon.Gia;
        txtTon.Value=mon.SoLuongTon;
    }

    private void btnThem_Click(object sender, EventArgs e)
    {
        try
        {
            MonNuocBUS.Them(txttenmon.Text,txtloai.Text,txtdonvi.Text,Convert.ToInt32(txtgia.Value));
            TaiDuLieu(); LamMoi(); lblTrangThai.Text="Đã thêm thành công.";
        }
        catch (InvalidOperationException ex) { lblTrangThai.Text=ex.Message; }
    }
    private void btnSua_Click(object sender, EventArgs e)
    {
        try
        {
            MonNuocBUS.Sua(maDangChon,txttenmon.Text,txtloai.Text,txtdonvi.Text,Convert.ToInt32(txtgia.Value));
            TaiDuLieu(); LamMoi(); lblTrangThai.Text="Đã lưu thay đổi.";
        }
        catch (InvalidOperationException ex) { lblTrangThai.Text=ex.Message; }
    }
    private void btnXoa_Click(object sender, EventArgs e)
    {
        if (NhanVienBUS.VaiTro != "Quản lý") return;
        if (maDangChon==0) { lblTrangThai.Text="Chọn một dòng cần xóa."; return; }
        if (MessageBox.Show("Bạn có chắc muốn xóa bản ghi đang chọn?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question)!=DialogResult.Yes) return;
        XoaDaChon();
    }
    private void XoaDaChon()
    {
        try
        {
            MonNuocBUS.Xoa(maDangChon);
            TaiDuLieu(); LamMoi(); lblTrangThai.Text="Đã xóa thành công.";
        }
        catch (InvalidOperationException ex) { lblTrangThai.Text=ex.Message; }
    }

}
