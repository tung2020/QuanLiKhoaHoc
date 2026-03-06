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
    public partial class DangKyThiControl : UserControl
    {
        SqlDataAdapter BoDocGhi;
        SqlCommand BoLenh;
        SqlConnection KetNoi;
        DataSet DuLieu;
        public DangKyThiControl()
        {
            InitializeComponent();
        }

        private void DangKyThiControl_Load(object sender, EventArgs e)
        {
            string ChuoiKN = @"Data Source=DESKTOP-AHCPDKH;Initial Catalog=UDQLHocVien;Integrated Security=True;TrustServerCertificate=True";
            KetNoi = new SqlConnection(ChuoiKN);
            Load_DataHV();
            Load_TenLop();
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
        private void Load_DataHV()
        {
            string selectHV = @"SELECT 
                                hv.MaSoHocVien, 
                                hv.HoTen, 
                                lh.TenLopHoc, 
                                dk.NgayThi
                            FROM DangKyThi dk
                            JOIN HocVien hv ON dk.MaHocVien = hv.MaHocVien
                            JOIN LopHoc lh ON dk.MaLopHoc = lh.MaLopHoc
                            ORDER BY dk.NgayThi DESC";
            BoDocGhi = new SqlDataAdapter(selectHV, KetNoi);
            DuLieu = new DataSet();
            BoDocGhi.Fill(DuLieu);
            DGVDanhSachDKT.DataSource = DuLieu.Tables[0];
        }

        private void btnThemHV_Click(object sender, EventArgs e)
        {
            DangKy frm = new DangKy();

          
            frm.DanhSachDaDangKy = GetDanhSachDaDangKy();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                Load_DataHV(); 
            }
        }
        private List<int> GetDanhSachDaDangKy()
        {
            List<int> danhSach = new List<int>();
            try
            {
                if(KetNoi.State != ConnectionState.Open)
                {
                    KetNoi.Open();
                }
                string sqlSelect = "select MaHocVien from DangKyThi";
                BoLenh = new SqlCommand(sqlSelect, KetNoi);
               
                SqlDataReader reader = BoLenh.ExecuteReader();
                    while (reader.Read())
                    {
                        danhSach.Add(reader.GetInt32(0));
                    }
             
            }
            catch(Exception ex)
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
            return danhSach;

        }

        private void DGVDanhSachDKT_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
            CBTenLop.Text = DGVDanhSachDKT.CurrentRow.Cells["TenLopHoc"]?.Value?.ToString();
        }

        private void btnLamSachHV_Click(object sender, EventArgs e)
        {
            if(CBTenLop.Items.Count > 0)
            {
                CBTenLop.SelectedIndex = 0;
            }
            Load_DataHV();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                if (KetNoi.State != ConnectionState.Open)
                {
                    KetNoi.Open();
                }
                string tenlop = CBTenLop.SelectedValue?.ToString() ?? "";
                string sql = @"
                     select  hv. MaHocVien, hv.MaSoHocVien, hv.HoTen, l.TenLopHoc, l.MaLopHoc, dk.NgayThi
                     from HocVien hv
                     join LopHoc l on hv.MaLopHoc = l.MaLopHoc
                     left join DangKyThi dk on hv.MaHocVien = dk.MaHocVien
                     where (TenLopHoc like @tenlop or @tenlop = '')";
                BoLenh = new SqlCommand(sql, KetNoi);
                BoLenh.Parameters.AddWithValue("@tenlop", string.IsNullOrEmpty(tenlop) ? "%" : "%" + tenlop + "%");

                BoDocGhi = new SqlDataAdapter(BoLenh);
                DuLieu = new DataSet();
                BoDocGhi.Fill(DuLieu);
                DGVDanhSachDKT.DataSource = DuLieu.Tables[0];
                if (DGVDanhSachDKT.Columns.Count > 0)
                {
                    if (DGVDanhSachDKT.Columns.Contains("MaSoHocVien"))
                    {
                        DGVDanhSachDKT.Columns["MaSoHocVien"].DisplayIndex = 0;
                    }
                    if (DGVDanhSachDKT.Columns.Contains("HoTen"))
                    {
                        DGVDanhSachDKT.Columns["HoTen"].DisplayIndex = 1;
                    }
                    if (DGVDanhSachDKT.Columns.Contains("TenLopHoc"))
                    {
                        DGVDanhSachDKT.Columns["TenLopHoc"].DisplayIndex = 2;
                    }
                    if (DGVDanhSachDKT.Columns.Contains("NgayThi"))
                    {
                        DGVDanhSachDKT.Columns["NgayThi"].DisplayIndex = 3;
                    }
                }

                if (DGVDanhSachDKT.Columns.Contains("MaLopHoc") || DGVDanhSachDKT.Columns.Contains("MaHocVien"))
                {
                    DGVDanhSachDKT.Columns["MaLopHoc"].Visible = false;
                    DGVDanhSachDKT.Columns["MaHocVien"].Visible = false;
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
                exporter.ExportToExcel(DGVDanhSachDKT, saveFileDialog.FileName, "Danh Sách Đăng Ký Thi Cuối Khóa ");
            }
        }
    }
}
