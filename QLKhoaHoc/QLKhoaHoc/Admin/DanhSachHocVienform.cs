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
    public partial class DanhSachHocVienform : UserControl
    {
        SqlDataAdapter BoDocGhi;
        SqlCommand BoLenh;
        SqlConnection KetNoi;
        DataSet DuLieu;
        public DanhSachHocVienform()
        {
            InitializeComponent();
        }

        private void DanhSachHocVienform_Load(object sender, EventArgs e)
        {
            string ChuoiKN = @"Data Source=DESKTOP-AHCPDKH;Initial Catalog=UDQLHocVien;Integrated Security=True;TrustServerCertificate=True";
            KetNoi = new SqlConnection(ChuoiKN);
            Load_DataHV();
            Load_CBGioiTinh();
            Load_TenLop();
        }
        private void Load_DataHV()
        {
            string selectHV = "SELECT HV.MaSoHocVien, HV.HoTen, HV.GioiTinh, HV.NgaySinh, HV.Email, HV.SoDienThoai, HV.DiaChi, LH.TenLopHoc FROM HocVien HV LEFT JOIN LopHoc LH ON HV.MaLopHoc = LH.MaLopHoc;";
            BoDocGhi = new SqlDataAdapter(selectHV,KetNoi);
            DuLieu = new DataSet();
            BoDocGhi.Fill(DuLieu);
            DGVDanhSachHV.DataSource = DuLieu.Tables[0];
        }
        private void Load_TenLop()
        {
            string selectTL = "select MaLopHoc, TenLopHoc from LopHoc";
            BoDocGhi = new SqlDataAdapter(selectTL, KetNoi);
            DuLieu = new DataSet();
            BoDocGhi.Fill(DuLieu);

            DataRow newRow = DuLieu.Tables[0].NewRow();
            newRow["MaLopHoc"] = DBNull.Value;  
            newRow["TenLopHoc"] = "--Chọn lớp--";  

            DuLieu.Tables[0].Rows.InsertAt(newRow, 0);

            CBTenLop.DataSource = DuLieu.Tables[0];
            CBTenLop.DisplayMember = "TenLopHoc";
            CBTenLop.ValueMember = "MaLopHoc";
        }

        private void DGVDanhSachHV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (DGVDanhSachHV.CurrentRow == null || DGVDanhSachHV.CurrentRow.Index < 0)
            return;
            txtMaSoHV.Text = DGVDanhSachHV.CurrentRow.Cells["MaSoHocVien"]?.Value?.ToString();
            txtHoTenHV.Text = DGVDanhSachHV.CurrentRow.Cells["HoTen"]?.Value?.ToString();
            CBGioiTinhHV.Text = DGVDanhSachHV.CurrentRow.Cells["GioiTinh"]?.Value?.ToString();
            txtEmail.Text = DGVDanhSachHV.CurrentRow.Cells["Email"]?.Value?.ToString();
            txtSoDienThoaiHV.Text = DGVDanhSachHV.CurrentRow.Cells["SoDienThoai"]?.Value?.ToString();
            txtDiaChiHV.Text = DGVDanhSachHV.CurrentRow.Cells["DiaChi"]?.Value?.ToString();
            CBTenLop.Text = DGVDanhSachHV.CurrentRow.Cells["TenLopHoc"]?.Value?.ToString();
            if (DGVDanhSachHV.CurrentRow?.Cells["NgaySinh"].Value != DBNull.Value && DateTime.TryParse(DGVDanhSachHV.CurrentRow.Cells["NgaySinh"].Value.ToString(), out DateTime ngaySinh))
            {
                DTPNgaySinhHV.Value = ngaySinh;
            }
            else
            {
                DTPNgaySinhHV.Value = DateTime.Today; 
            }
        }
        private void Load_CBGioiTinh()
        {
            string selectGT = "select distinct GioiTinh from HocVien";
            BoDocGhi = new SqlDataAdapter(selectGT, KetNoi);
            DuLieu = new DataSet();
            BoDocGhi.Fill(DuLieu);
            DataRow newRow = DuLieu.Tables[0].NewRow();
            newRow["GioiTinh"] = DBNull.Value;
            newRow["GioiTinh"] = "--Chọn giới tính--";

            DuLieu.Tables[0].Rows.InsertAt(newRow, 0);

            CBGioiTinhHV.DataSource = DuLieu.Tables[0];
            CBGioiTinhHV.DisplayMember = "GioiTinh";
            CBGioiTinhHV.ValueMember = "GioiTinh";
        }

        private void btnThemHV_Click(object sender, EventArgs e)
        {
            if(txtMaSoHV.Text == "" || txtHoTenHV.Text == "" || txtSoDienThoaiHV.Text == "" || txtDiaChiHV.Text == "")
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                    string sqlCheck = "SELECT COUNT(*) FROM HocVien WHERE MaSoHocVien = @mshv";
                    BoLenh = new SqlCommand(sqlCheck, KetNoi);
                    BoLenh.Parameters.AddWithValue("@mshv", txtMaSoHV.Text.Trim());
                    int count = (int)BoLenh.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Mã học viên đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string sqlThem = "INSERT INTO HocVien (MaSoHocVien, HoTen, GioiTinh, NgaySinh, Email, SoDienThoai, DiaChi,MaLopHoc) VALUES (@mshv,@hoten,@gioitinh,@ngaysinh,@email,@sodienthoai,@diachi,@malophoc)";
                    BoLenh = new SqlCommand(sqlThem, KetNoi);
                    BoLenh.Parameters.AddWithValue("@mshv", txtMaSoHV.Text.Trim());
                    BoLenh.Parameters.AddWithValue("@hoten",txtHoTenHV.Text.Trim());
                    BoLenh.Parameters.AddWithValue("@gioitinh",CBGioiTinhHV.SelectedValue);
                    BoLenh.Parameters.AddWithValue("@ngaysinh",DTPNgaySinhHV.Value);
                    BoLenh.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    BoLenh.Parameters.AddWithValue("@sodienthoai",txtSoDienThoaiHV.Text.Trim());
                    BoLenh.Parameters.AddWithValue("@diachi", txtDiaChiHV.Text.Trim());
                    BoLenh.Parameters.AddWithValue("@malophoc",CBTenLop.SelectedValue);
                    int cmd = BoLenh.ExecuteNonQuery();
                    if (cmd > 0)
                    {
                        MessageBox.Show("Thêm học viên thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Load_DataHV();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi" + ex.Message);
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

        private void btnXoaHV_Click(object sender, EventArgs e)
        {
            if(DGVDanhSachHV.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn học viên cần xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa học viên này không", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if(result == DialogResult.Yes)
                {
                    try
                    {
                        if (KetNoi.State != ConnectionState.Open)
                        {
                            KetNoi.Open();
                        }
                        string XoaHV = "delete from HocVien where MaSoHocVien = @MSHV";
                        BoLenh = new SqlCommand(XoaHV, KetNoi);
                        BoLenh.Parameters.AddWithValue("@MSHV", txtMaSoHV.Text.Trim());
                        int cmd = BoLenh.ExecuteNonQuery();
                        if (cmd > 0)
                        {
                            MessageBox.Show("Xóa thành công học viên có mã số " + txtMaSoHV.Text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Load_DataHV();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi " + ex.Message);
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
        }
        private void TimKiemHocVien()
        {
            try
            {
                if (KetNoi.State != ConnectionState.Open)
                {
                    KetNoi.Open();
                }
                string maHV = txtMaSoHV.Text.Trim();
                string hoTen = txtHoTenHV.Text.Trim();
                string email = txtEmail.Text.Trim();
                string soDienThoai = txtSoDienThoaiHV.Text.Trim();
                string diaChi = txtDiaChiHV.Text.Trim();
                string maLop = CBTenLop.SelectedValue.ToString();

                string timkiem = "select HocVien.*, LopHoc.TenLopHoc from HocVien left join LopHoc on HocVien.MaLopHoc = LopHoc.MaLopHoc where" +
                       "(MaSoHocVien like @maHV or @maHV = '') and " +
                       "(HoTen like @hoTen or @hoTen = '') and " +
                       "(Email like @email or @email = '') and " +
                       "(SoDienThoai like @soDT or @soDT = '') and " +
                       "(DiaChi like @diaChi or @diaChi = '') and " +
                       "(@maLop = '' OR HocVien.MaLopHoc = @maLop)";
                BoLenh = new SqlCommand(timkiem, KetNoi);
               

                BoLenh.Parameters.AddWithValue("@maHV", "%" + maHV + "%");
                BoLenh.Parameters.AddWithValue("@hoTen", "%" + hoTen + "%");
                BoLenh.Parameters.AddWithValue("@email", "%" + email + "%");
                BoLenh.Parameters.AddWithValue("@soDT", "%" + soDienThoai + "%");
                BoLenh.Parameters.AddWithValue("@diaChi", "%" + diaChi + "%");
                BoLenh.Parameters.AddWithValue("@maLop", string.IsNullOrEmpty(maLop) ? "" : maLop);

                BoDocGhi = new SqlDataAdapter(BoLenh);
                DuLieu = new DataSet();
                BoDocGhi.Fill(DuLieu);
                DGVDanhSachHV.DataSource = DuLieu.Tables[0];

                if (DGVDanhSachHV.Columns.Count > 0)
                {
                    DGVDanhSachHV.Columns["MaSoHocVien"].DisplayIndex = 0;
                    DGVDanhSachHV.Columns["HoTen"].DisplayIndex = 1;
                    DGVDanhSachHV.Columns["GioiTinh"].DisplayIndex = 2;
                    DGVDanhSachHV.Columns["NgaySinh"].DisplayIndex = 3;
                    DGVDanhSachHV.Columns["Email"].DisplayIndex = 4;
                    DGVDanhSachHV.Columns["SoDienThoai"].DisplayIndex = 5;
                    DGVDanhSachHV.Columns["DiaChi"].DisplayIndex = 6;
                    DGVDanhSachHV.Columns["TenLopHoc"].DisplayIndex= 7;
                }
                if (DGVDanhSachHV.Columns.Contains("MaLopHoc") || DGVDanhSachHV.Columns.Contains("MaHocVien"))
                {
                    DGVDanhSachHV.Columns["MaLopHoc"].Visible = false;
                    DGVDanhSachHV.Columns["MaHocVien"].Visible = false;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Lỗi+ "+ex.Message);
            }
            finally
            {
                if(KetNoi.State == ConnectionState.Open)
                {
                    KetNoi.Close();
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiemHocVien();
        }

        private void btnLamSachHV_Click(object sender, EventArgs e)
        {
            txtMaSoHV.Clear();
            txtHoTenHV.Clear();
            if(CBGioiTinhHV.Items.Count > 0)
            {
                CBGioiTinhHV.SelectedIndex = 0;
            }
            if(CBTenLop.Items.Count >0)
            {
                CBTenLop.SelectedIndex = 0;
            }
            DTPNgaySinhHV.Value = DateTime.Today;
            txtEmail.Clear();
            txtSoDienThoaiHV.Clear();
            txtDiaChiHV.Clear();
            DGVDanhSachHV.ClearSelection();
            DGVDanhSachHV.CurrentCell = null;
            Load_DataHV();
        }

        private void btnSuaHV_Click(object sender, EventArgs e)
        {
            if(DGVDanhSachHV.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn học viên cần sửa đổi", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                try
                {
                    if(KetNoi.State != ConnectionState.Open)
                    {
                        KetNoi.Open();
                    }
                    string sqlSua = "update HocVien set HoTen = @hoten, GioiTinh =@gioitinh, NgaySinh =@ngaysinh, Email =@email, SoDienThoai = @sodienthoai,DiaChi = @diachi,MaLopHoc =@malophoc where MaSoHocVien = @mshv";
                    BoLenh = new SqlCommand(sqlSua, KetNoi);
                    BoLenh.Parameters.AddWithValue("@mshv", txtMaSoHV.Text.Trim());
                    BoLenh.Parameters.AddWithValue("@hoten", txtHoTenHV.Text.Trim());
                    BoLenh.Parameters.AddWithValue("@gioitinh", CBGioiTinhHV.SelectedValue);
                    BoLenh.Parameters.AddWithValue("@ngaysinh", DTPNgaySinhHV.Value);
                    BoLenh.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    BoLenh.Parameters.AddWithValue("@sodienthoai", txtSoDienThoaiHV.Text.Trim());
                    BoLenh.Parameters.AddWithValue("@diachi", txtDiaChiHV.Text.Trim());
                    BoLenh.Parameters.AddWithValue("@malophoc", CBTenLop.SelectedValue);

                    int cmd = BoLenh.ExecuteNonQuery();
                    if(cmd > 0)
                    {
                        MessageBox.Show("Sửa thành công thông tin học viên " + txtHoTenHV.Text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Load_DataHV();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi " + ex.Message);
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

        private void btnExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel Files|*.xlsx";
            saveFileDialog.Title = "Lưu file Excel";
            saveFileDialog.FileName = "DanhSach.xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                XuatExcel exporter = new XuatExcel();
                exporter.ExportToExcel(DGVDanhSachHV, saveFileDialog.FileName, "Danh Sách Học Viên");
            }
        }
    }
}
