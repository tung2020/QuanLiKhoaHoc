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

namespace QLKhoaHoc
{
    public partial class NhapDiemControl : UserControl
    {
        SqlDataAdapter BoDocGhi;
        SqlCommand BoLenh;
        SqlConnection KetNoi;
        DataSet DuLieu;
        public NhapDiemControl()
        {
            InitializeComponent();
        }

        private void NhapDiemControl_Load(object sender, EventArgs e)
        {
            string ChuoiKN = @"Data Source=DESKTOP-AHCPDKH;Initial Catalog=UDQLHocVien;Integrated Security=True;TrustServerCertificate=True";
            KetNoi = new SqlConnection(ChuoiKN);
            Load_Diem();
            Load_TenLop();
        }
        private void Load_Diem()
        {
            string sql = @"select hv.MaSoHocVien,hv.HoTen, lh.TenLopHoc, kqt.DiemThi, kqt.NgayThi
                        from KetQuaThi kqt
                        left join HocVien hv on kqt.MaHocVien = hv.MaHocVien
                        left join LopHoc lh on kqt.MaLopHoc = lh.MaLopHoc";
            BoDocGhi = new SqlDataAdapter(sql, KetNoi);
            DuLieu = new DataSet();
            BoDocGhi.Fill(DuLieu);
            DGVNhapDiem.DataSource = DuLieu.Tables[0];
        }
        private void Load_TenLop()
        {
            string selectTL = "select MaLopHoc, TenLopHoc from LopHoc";
            BoDocGhi = new SqlDataAdapter(selectTL, KetNoi);
            DuLieu = new DataSet();
            BoDocGhi.Fill(DuLieu);
            CBTenLop.DataSource = DuLieu.Tables[0];
            CBTenLop.DisplayMember = "TenLopHoc";
            CBTenLop.ValueMember = "TenLopHoc";
        }

        private void btnNhapDiem_Click(object sender, EventArgs e)
        {
            Dictionary<int, decimal> danhSachDiem = new Dictionary<int, decimal>();

            foreach (DataGridViewRow row in DGVNhapDiem.Rows)
            {
                if (row.Cells["DiemThi"].Value != null)
                {
                    int maSoHocVien = Convert.ToInt32(row.Cells["MaSoHocVien"].Value);
                    decimal diemThi = Convert.ToDecimal(row.Cells["DiemThi"].Value);

                    danhSachDiem[maSoHocVien] = diemThi; 
                }
            }

            NhapDiembutton NhapDiem = new NhapDiembutton(danhSachDiem);
            NhapDiem.DiemDaLuu += Load_Diem; 
            NhapDiem.ShowDialog();
        }

     

        private void btnLamSachHV_Click(object sender, EventArgs e)
        {
            if(CBTenLop.Items.Count > 0)
            {
                CBTenLop.SelectedItem = 0;
            }
            Load_Diem();
        }

        private void btnTimKiem_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (KetNoi.State != ConnectionState.Open)
                {
                    KetNoi.Open();
                }
                string tenlop = CBTenLop.SelectedValue?.ToString() ?? "";
                string sql = @"select hv.MaSoHocVien,hv.HoTen, lh.TenLopHoc, kqt.DiemThi, kqt.NgayThi
                        from KetQuaThi kqt
                        left join HocVien hv on kqt.MaHocVien = hv.MaHocVien
                        left join LopHoc lh on kqt.MaLopHoc = lh.MaLopHoc
                        where (TenLopHoc like @tenlophoc or @tenlophoc = '')";
                BoLenh = new SqlCommand(sql, KetNoi);
                BoLenh.Parameters.AddWithValue("@tenlophoc", string.IsNullOrEmpty(tenlop) ? "%" : "%" + tenlop + "%");

                BoDocGhi = new SqlDataAdapter(BoLenh);
                DuLieu = new DataSet();
                BoDocGhi.Fill(DuLieu);
                DGVNhapDiem.DataSource = DuLieu.Tables[0];
                if (DGVNhapDiem.Columns.Count > 0)
                {
                    if (DGVNhapDiem.Columns.Contains("MaHocVien"))
                    {
                        DGVNhapDiem.Columns["MaHocVien"].DisplayIndex = 0;
                    }
                    if (DGVNhapDiem.Columns.Contains("HoTen"))
                    {
                        DGVNhapDiem.Columns["HoTen"].DisplayIndex = 1;
                    }
                    if (DGVNhapDiem.Columns.Contains("TenLopHoc"))
                    {
                        DGVNhapDiem.Columns["TenLopHoc"].DisplayIndex = 2;
                    }
                    if (DGVNhapDiem.Columns.Contains("NgayThi"))
                    {
                        DGVNhapDiem.Columns["NgayThi"].DisplayIndex = 3;
                    }
                    if (DGVNhapDiem.Columns.Contains("DiemThi"))
                    {
                        DGVNhapDiem.Columns["DiemThi"].DisplayIndex = 4;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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
                exporter.ExportToExcel(DGVNhapDiem, saveFileDialog.FileName, "Danh Sách Điểm");
            }
        }
    }
}
