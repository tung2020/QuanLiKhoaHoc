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
    public partial class GiaoVienControlGV : UserControl
    {
        SqlDataAdapter BoDocGhi;
        SqlCommand BoLenh;
        SqlConnection KetNoi;
        DataSet DuLieu;
        public GiaoVienControlGV()
        {
            InitializeComponent();
        }

        private void LopControlGV_Load(object sender, EventArgs e)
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
                BoLenh.Parameters.AddWithValue("@email", string.IsNullOrEmpty(email) ? "%" : "%" + email + "%");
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
        private void load_CM()
        {
            string sqlCM = "select TenKhoa from khoa";
            BoDocGhi = new SqlDataAdapter(sqlCM, KetNoi);
            DuLieu = new DataSet();
            BoDocGhi.Fill(DuLieu);
            CbChuyenMon.DataSource = DuLieu.Tables[0];
            CbChuyenMon.DisplayMember = "TenKhoa";
            CbChuyenMon.ValueMember = "TenKhoa";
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
