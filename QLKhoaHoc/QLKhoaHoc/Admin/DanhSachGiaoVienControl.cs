using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QLKhoaHoc
{
    public partial class DanhSachGiaoVienControl : UserControl
    {
        SqlDataAdapter BoDocGhi;
        SqlCommand BoLenh;
        SqlConnection KetNoi;
        DataSet DuLieu;
        public DanhSachGiaoVienControl()
        {
            InitializeComponent();
        }

        private void DanhSachGiaoVienControl_Load(object sender, EventArgs e)
        {
            string ChuoiKN = @"Data Source=DESKTOP-AHCPDKH;Initial Catalog=UDQLHocVien;Integrated Security=True;TrustServerCertificate=True";
            KetNoi = new SqlConnection(ChuoiKN);
            Load_CBGioiTinh();
            Load_dataGV();
            load_CM();
        }
        private void Load_CBGioiTinh()
        {
            string selectGT = "select distinct GioiTinh from HocVien";
            BoDocGhi = new SqlDataAdapter(selectGT, KetNoi);
            DuLieu = new DataSet();
            BoDocGhi.Fill(DuLieu);
            CBGioiTinhGV.DataSource = DuLieu.Tables[0];
            CBGioiTinhGV.DisplayMember = "GioiTinh";
            CBGioiTinhGV.ValueMember = "GioiTinh";
        }
       
        private void Load_dataGV()
        {
            string sqlLoad = @"
                    select gv.MaGiaoVien, gv.HoTen, gv.GioiTinh, gv.Email, gv.SoDienThoai, gv.ChuyenMon,
                    coalesce(
                       stuff((select distinct ', ' + lh.TenLopHoc
                              from ThoiKhoaBieu tkb
                              left join LopHoc lh on tkb.MaLopHoc = lh.MaLopHoc
                              where tkb.MaGiaoVien = gv.MaGiaoVien
                              for xml path(''), type).value('.', 'nvarchar(max)'), 1, 2, ''), N'Trống') as LopHoc,
                    coalesce(
                       stuff((select distinct ', ' + mh.TenMonHoc
                              from ThoiKhoaBieu tkb
                              left join MonHoc mh on tkb.MaMonHoc = mh.MaMonHoc
                              where tkb.MaGiaoVien = gv.MaGiaoVien
                              for xml path(''), type).value('.', 'nvarchar(max)'), 1, 2, ''), N'Trống') as MonHoc
                    from GiaoVien gv
                    order by gv.HoTen;
";
            BoDocGhi = new SqlDataAdapter(sqlLoad, KetNoi);
            DuLieu = new DataSet();
            BoDocGhi.Fill(DuLieu);
            DGVDanhSachGV.DataSource = DuLieu.Tables[0];
            DGVDanhSachGV.Columns["MaGiaoVien"].Visible = false;
        }

        private void DGVDanhSachGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (DGVDanhSachGV.CurrentRow == null || DGVDanhSachGV.CurrentRow.Index < 0)
                return;
            txtHoTenGV.Text = DGVDanhSachGV.CurrentRow.Cells["HoTen"]?.Value?.ToString();
            CBGioiTinhGV.Text = DGVDanhSachGV.CurrentRow.Cells["GioiTinh"]?.Value?.ToString();
            txtEmailGV.Text = DGVDanhSachGV.CurrentRow.Cells["Email"]?.Value?.ToString();
            txtSoDienThoaiGV.Text = DGVDanhSachGV.CurrentRow.Cells["SoDienThoai"]?.Value?.ToString();
            CbChuyenMon.Text = DGVDanhSachGV.CurrentRow.Cells["ChuyenMon"]?.Value?.ToString();
        }
        private bool KiemTraTrungThongTin()
        {
            foreach (DataGridViewRow row in DGVDanhSachGV.Rows)
            {
                if (row.IsNewRow)
                    continue;
                if (row.Cells["HoTen"].Value?.ToString().Trim() == txtHoTenGV.Text.Trim() &&
                    row.Cells["Email"].Value?.ToString().Trim() == txtEmailGV.Text.Trim() &&
                    row.Cells["ChuyenMon"].Value?.ToString().Trim() == CbChuyenMon.SelectedValue?.ToString().Trim() &&
                    row.Cells["SoDienThoai"].Value?.ToString().Trim() == txtSoDienThoaiGV.Text.Trim() &&
                    row.Cells["GioiTinh"].Value?.ToString().Trim() == CBGioiTinhGV.SelectedValue?.ToString().Trim())
                {
                    return true; 
                }
            }
            return false;
        }

        private void btnThemHV_Click(object sender, EventArgs e)
        {
            if(txtHoTenGV.Text == "" || txtEmailGV.Text == "" || txtSoDienThoaiGV.Text == "")
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin","Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else if (KiemTraTrungThongTin())
            {
                MessageBox.Show("Giáo viên đã tồn tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                try
                {
                    if (KetNoi.State != ConnectionState.Open)
                    {
                        KetNoi.Open();
                    }
                    string sqladd = "INSERT INTO GiaoVien (HoTen, GioiTinh, Email, SoDienThoai, ChuyenMon) VALUES (@HoTen, @GioiTinh, @Email, @SoDienThoai, @ChuyenMon)";
                    BoLenh = new SqlCommand(sqladd, KetNoi);
                    BoLenh.Parameters.AddWithValue("@HoTen", txtHoTenGV.Text);
                    BoLenh.Parameters.AddWithValue("@GioiTinh", CBGioiTinhGV.SelectedValue);
                    BoLenh.Parameters.AddWithValue("@Email", txtEmailGV.Text);
                    BoLenh.Parameters.AddWithValue("@SoDienThoai", txtSoDienThoaiGV.Text);
                    BoLenh.Parameters.AddWithValue("@ChuyenMon", CbChuyenMon.SelectedValue);
                    int cmd = BoLenh.ExecuteNonQuery();
                    if (cmd > 0)
                    {
                        MessageBox.Show("Thêm thành công giáo viên: " + txtHoTenGV.Text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Load_dataGV();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
                finally
                {
                    if (KetNoi.State == ConnectionState.Open)
                    {
                        KetNoi.Close();
                    }
                }
            }
        }

        private void btnSuaHV_Click(object sender, EventArgs e)
        {
            if (DGVDanhSachGV.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn giáo viên cần chỉnh sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                if (KetNoi.State != ConnectionState.Open)
                {
                    KetNoi.Open();
                }

                string magiaovien = DGVDanhSachGV.CurrentRow.Cells["MaGiaoVien"].Value.ToString();

                string sqlupdate = "UPDATE GiaoVien SET HoTen=@HoTen, GioiTinh=@GioiTinh, Email=@Email, SoDienThoai=@SoDienThoai, ChuyenMon=@ChuyenMon WHERE MaGiaoVien=@MaGiaoVien";
                BoLenh = new SqlCommand(sqlupdate, KetNoi);
                BoLenh.Parameters.AddWithValue("@MaGiaoVien", magiaovien);
                BoLenh.Parameters.AddWithValue("@HoTen", txtHoTenGV.Text);
                BoLenh.Parameters.AddWithValue("@GioiTinh", CBGioiTinhGV.SelectedValue);
                BoLenh.Parameters.AddWithValue("@Email", txtEmailGV.Text);
                BoLenh.Parameters.AddWithValue("@SoDienThoai", txtSoDienThoaiGV.Text);
                BoLenh.Parameters.AddWithValue("@ChuyenMon", CbChuyenMon.SelectedValue);
                int cmd = BoLenh.ExecuteNonQuery();
                if (cmd > 0)
                {
                    MessageBox.Show("Sửa thành công giáo viên: " + txtHoTenGV.Text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Load_dataGV();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                if (KetNoi.State == ConnectionState.Open)
                {
                    KetNoi.Close();
                }
            }
        }

        private void btnXoaHV_Click(object sender, EventArgs e)
        {
           if(DGVDanhSachGV.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn giáo viên cần xóa","Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa giáo viên này không","Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if(result == DialogResult.Yes)
                {
                    try
                    {
                        if(KetNoi.State != ConnectionState.Open)
                        {
                            KetNoi.Open();
                        }
                        string magv = DGVDanhSachGV.CurrentRow.Cells["MaGiaoVien"].Value.ToString();
                        string sqlDL = "delete from GiaoVien where MaGiaoVien = @magiaovien";
                        BoLenh = new SqlCommand(sqlDL,KetNoi);
                        BoLenh.Parameters.AddWithValue("@magiaovien", magv);
                        int cmd = BoLenh.ExecuteNonQuery();
                        if(cmd > 0)
                        {
                            MessageBox.Show("Xóa thành công giáo viên: " + txtHoTenGV.Text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Load_dataGV();
                        }
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message);
                    }
                    finally
                    {
                        if(KetNoi.State == ConnectionState.Open)
                        {
                            KetNoi.Close();
                        }
                    }
                }
            }
        }
        private void load_CM()
        {
            string sqlCM = "select TenKhoa from khoa";
            BoDocGhi = new SqlDataAdapter(sqlCM, KetNoi);
            DuLieu = new DataSet();
            BoDocGhi.Fill(DuLieu);
            CbChuyenMon.DataSource = DuLieu.Tables[0];
            CbChuyenMon.DisplayMember= "TenKhoa";
            CbChuyenMon.ValueMember= "TenKhoa";
        }

        private void btnLamSachGV_Click(object sender, EventArgs e)
        {
            txtHoTenGV.Clear();
            txtEmailGV.Clear();
            txtSoDienThoaiGV.Clear();
            if (CbChuyenMon.Items.Count > 0)
            {
                CbChuyenMon.SelectedItem = 0;
            }
            if (CBGioiTinhGV.Items.Count > 0)
            {
                CBGioiTinhGV.SelectedItem = 0;
            }
            Load_dataGV(); 

        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                if (KetNoi.State != ConnectionState.Open)
                {
                    KetNoi.Open();
                }
                string hoten = txtHoTenGV.Text.Trim();
                string email = txtEmailGV.Text.Trim();
                string sodienthoai = txtSoDienThoaiGV.Text.Trim();
                string chuyenmon = CbChuyenMon.SelectedValue?.ToString() ?? "";
                string timkiem = @"select gv.MaGiaoVien, gv.HoTen, gv.GioiTinh, gv.Email, gv.SoDienThoai, gv.ChuyenMon,
                                coalesce(
                                       stuff((select distinct ', ' + lh.TenLopHoc
                                              from ThoiKhoaBieu tkb
                                              left join LopHoc lh on tkb.MaLopHoc = lh.MaLopHoc
                                              where tkb.MaGiaoVien = gv.MaGiaoVien
                                              for xml path(''), type).value('.', 'nvarchar(max)'), 1, 2, ''), N'Trống') as LopHoc,
                                coalesce(
                                       stuff((select distinct ', ' + mh.TenMonHoc
                                              from ThoiKhoaBieu tkb
                                              left join MonHoc mh on tkb.MaMonHoc = mh.MaMonHoc
                                              where tkb.MaGiaoVien = gv.MaGiaoVien
                                              for xml path(''), type).value('.', 'nvarchar(max)'), 1, 2, ''), N'Trống') as MonHoc
                                              from GiaoVien gv
                                            where
                                            (gv.HoTen like @hoten or @hoten = '') and 
                                            (gv.Email like @email or @email = '') and 
                                            (gv.SoDienThoai like @sodienthoai or @sodienthoai = '')
                                       group by gv.MaGiaoVien, gv.HoTen, gv.GioiTinh, gv.Email, gv.SoDienThoai, gv.ChuyenMon
                                       order by gv.HoTen ";

                BoLenh = new SqlCommand(timkiem, KetNoi);

                BoLenh.Parameters.AddWithValue("@hoten", string.IsNullOrEmpty(hoten) ? "%" : "%" + hoten + "%");
                BoLenh.Parameters.AddWithValue("@email", string.IsNullOrEmpty(email) ? "%" :"%" + email + "%");
                BoLenh.Parameters.AddWithValue("@sodienthoai", string.IsNullOrEmpty(sodienthoai) ? "%" : "%" + sodienthoai + "%");
                BoLenh.Parameters.AddWithValue("@chuyenmon", string.IsNullOrEmpty(chuyenmon) ? "%" : chuyenmon);

                BoDocGhi = new SqlDataAdapter(BoLenh);
                DuLieu = new DataSet();
                BoDocGhi.Fill(DuLieu);
                DGVDanhSachGV.DataSource = DuLieu.Tables[0];
                if (DGVDanhSachGV.Columns.Count > 0)
                {
                    if (DGVDanhSachGV.Columns.Contains("HoTen"))
                    {
                        DGVDanhSachGV.Columns["HoTen"].DisplayIndex = 0;
                    }
                    if (DGVDanhSachGV.Columns.Contains("GioiTinh"))
                    {
                        DGVDanhSachGV.Columns["GioiTinh"].DisplayIndex = 1;
                    }
                    if (DGVDanhSachGV.Columns.Contains("Email"))
                    {
                        DGVDanhSachGV.Columns["Email"].DisplayIndex = 2;
                    }
                    if (DGVDanhSachGV.Columns.Contains("SoDienThoai"))
                    {
                        DGVDanhSachGV.Columns["SoDienThoai"].DisplayIndex = 3;
                    }
                    if (DGVDanhSachGV.Columns.Contains("ChuyenMon"))
                    {
                        DGVDanhSachGV.Columns["ChuyenMon"].DisplayIndex = 4;
                    }
                    if (DGVDanhSachGV.Columns.Contains("LopHoc"))
                    {
                        DGVDanhSachGV.Columns["LopHoc"].DisplayIndex = 5;
                    }
                    if (DGVDanhSachGV.Columns.Contains("MonHoc"))
                    {
                        DGVDanhSachGV.Columns["MonHoc"].DisplayIndex = 6;
                    }                  
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi+ " + ex.Message);
            }
            finally
            {
                if (KetNoi.State == ConnectionState.Open)
                {
                    KetNoi.Close();
                }
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel Files|*.xlsx";
            saveFileDialog.Title = "Lưu file Excel";
            saveFileDialog.FileName = "DanhSach.xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                XuatExcel exporter = new XuatExcel();
                exporter.ExportToExcel(DGVDanhSachGV, saveFileDialog.FileName, "Danh Sách Giáo Viên");
            }
        }
    }
}
