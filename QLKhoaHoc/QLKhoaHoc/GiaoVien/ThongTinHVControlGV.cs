using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLKhoaHoc.GiaoVien
{
    public partial class ThongTinHVControlGV : UserControl
    {
        SqlDataAdapter BoDocGhi;
        SqlCommand BoLenh;
        SqlConnection KetNoi;
        DataSet DuLieu;
        public ThongTinHVControlGV()
        {
            InitializeComponent();
        }

        private void ThongTinHVControlGV_Load(object sender, EventArgs e)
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
            BoDocGhi = new SqlDataAdapter(selectHV, KetNoi);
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
            CBTenLop.DataSource = DuLieu.Tables[0];
            CBTenLop.DisplayMember = "TenLopHoc";
            CBTenLop.ValueMember = "MaLopHoc";
        }
        private void Load_CBGioiTinh()
        {
            string selectGT = "select distinct GioiTinh from HocVien";
            BoDocGhi = new SqlDataAdapter(selectGT, KetNoi);
            DuLieu = new DataSet();
            BoDocGhi.Fill(DuLieu);
            CBGioiTinhHV.DataSource = DuLieu.Tables[0];
            CBGioiTinhHV.DisplayMember = "GioiTinh";
            CBGioiTinhHV.ValueMember = "GioiTinh";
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

                string timkiem = "select HocVien.*, LopHoc.TenLopHoc from HocVien left join LopHoc on HocVien.MaLopHoc = LopHoc.MaLopHoc where" +
                       "(MaSoHocVien like @maHV or @maHV = '') and " +
                       "(HoTen like @hoTen or @hoTen = '') and " +
                       "(Email like @email or @email = '') and " +
                       "(SoDienThoai like @soDT or @soDT = '') and " +
                       "(DiaChi like @diaChi or @diaChi = '')";
                BoLenh = new SqlCommand(timkiem, KetNoi);


                BoLenh.Parameters.AddWithValue("@maHV", "%" + maHV + "%");
                BoLenh.Parameters.AddWithValue("@hoTen", "%" + hoTen + "%");
                BoLenh.Parameters.AddWithValue("@email", "%" + email + "%");
                BoLenh.Parameters.AddWithValue("@soDT", "%" + soDienThoai + "%");
                BoLenh.Parameters.AddWithValue("@diaChi", "%" + diaChi + "%");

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
                    DGVDanhSachHV.Columns["TenLopHoc"].DisplayIndex = 7;
                }
                if (DGVDanhSachHV.Columns.Contains("MaLopHoc") || DGVDanhSachHV.Columns.Contains("MaHocVien"))
                {
                    DGVDanhSachHV.Columns["MaLopHoc"].Visible = false;
                    DGVDanhSachHV.Columns["MaHocVien"].Visible = false;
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

        private void btnLamSachHV_Click_1(object sender, EventArgs e)
        {
            txtMaSoHV.Clear();
            txtHoTenHV.Clear();
            if (CBGioiTinhHV.Items.Count > 0)
            {
                CBGioiTinhHV.SelectedItem = 0;
            }
            if (CBTenLop.Items.Count > 0)
            {
                CBTenLop.SelectedItem = 0;
            }
            DTPNgaySinhHV.Value = DateTime.Today;
            txtEmail.Clear();
            txtSoDienThoaiHV.Clear();
            txtDiaChiHV.Clear();
            DGVDanhSachHV.ClearSelection();
            DGVDanhSachHV.CurrentCell = null;
            Load_DataHV();
        }

        private void btnTimKiem_Click_1(object sender, EventArgs e)
        {
            TimKiemHocVien();
        }

        private void DGVDanhSachHV_CellClick_1(object sender, DataGridViewCellEventArgs e)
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
