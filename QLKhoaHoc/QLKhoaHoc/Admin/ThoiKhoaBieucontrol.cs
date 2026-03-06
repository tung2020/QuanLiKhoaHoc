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
    public partial class ThoiKhoaBieucontrol : UserControl
    {
        SqlDataAdapter BoDocGhi;
        SqlCommand BoLenh;
        SqlConnection KetNoi;
        DataSet DuLieu;
        public ThoiKhoaBieucontrol()
        {
            InitializeComponent();
        }

        private void ThoiKhoaBieucontrol_Load(object sender, EventArgs e)
        {
            string ChuoiKN = @"Data Source=DESKTOP-AHCPDKH;Initial Catalog=UDQLHocVien;Integrated Security=True;TrustServerCertificate=True";
            KetNoi = new SqlConnection(ChuoiKN);
            Load_TKB();
            Load_CBLop();
            Load_CBMon();
            Load_CBTenGV();
            Load_CBmaLop();
            load_Phong();
        }
        private void load_Phong()
        {
            string sql = "select MaPhong, TenPhongHoc from PhongHoc";
            BoDocGhi = new SqlDataAdapter(sql, KetNoi);
            DuLieu = new DataSet();
            BoDocGhi.Fill(DuLieu);
            CBPhong.DataSource = DuLieu.Tables[0];
            CBPhong.DisplayMember = "TenPhongHoc";
            CBPhong.ValueMember = "MaPhong";
            
        }
        private void Load_TKB()
        {
            string sql = @"select lh.TenLopHoc, lh.MaLopHoc, mh.TenMonHoc , gv.HoTen, tkb.NgayHoc, tkb.GioBatDau, tkb.GioKetThuc, tkb.LaBuoiDayBu,gv.MaGiaoVien , tkb.MaTKB, ph.TenPhongHoc
                    from ThoiKhoaBieu tkb
                    join LopHoc lh on tkb.MaLopHoc = lh.MaLopHoc
                    join MonHoc mh on tkb.MaMonHoc = mh.MaMonHoc
                    left join PhongHoc ph on tkb.MaPhong = ph.MaPhong
                    join GiaoVien gv on tkb.MaGiaoVien = gv.MaGiaoVien
                    ORDER BY tkb.NgayHoc ASC";

            BoDocGhi = new SqlDataAdapter(sql, KetNoi);
            DuLieu = new DataSet();
            BoDocGhi.Fill(DuLieu);
            DGVDanhSachTKB.DataSource = DuLieu.Tables[0];
            DGVDanhSachTKB.Columns["MaGiaoVien"].Visible = false;
            DGVDanhSachTKB.Columns["MaTKB"].Visible=false;
            DGVDanhSachTKB.Columns["MaLopHoc"].Visible=false ;
            DTPGioBD.Value = DateTime.Today.Date;
            DTPGioKT.Value = DateTime.Today.Date;
        }
        private void Load_CBMon()
        {
            string sql = "select MaMonHoc, TenMonHoc from MonHoc";
            BoDocGhi = new SqlDataAdapter(sql, KetNoi);
            DuLieu = new DataSet();
            BoDocGhi.Fill(DuLieu);
            CBMon.DataSource = DuLieu.Tables[0];
            CBMon.DisplayMember = "TenMonHoc";
            CBMon.ValueMember = "MaMonHoc";
        }
        private void Load_CBTenGV()
        {
            string sql = "select MaGiaoVien, HoTen + ' - ' + ChuyenMon AS HoTenChuyenMon from GiaoVien";
            BoDocGhi = new SqlDataAdapter(sql, KetNoi);
            DuLieu = new DataSet();
            BoDocGhi.Fill(DuLieu);
            CBTenGV.DataSource = DuLieu.Tables[0];
            CBTenGV.DisplayMember = "HoTenChuyenMon" ;
            CBTenGV.ValueMember = "MaGiaoVien";
        }
        private void Load_CBLop()
        {
            string sql = "select TenLopHoc, TenLopHoc + ' - ' + cast(MaLopHoc as varchar) as lophoc from LopHoc";
            BoDocGhi = new SqlDataAdapter(sql, KetNoi);
            DuLieu = new DataSet();
            BoDocGhi.Fill(DuLieu);
            CBTenLop.DataSource = DuLieu.Tables[0];
            CBTenLop.DisplayMember = "lophoc";
            CBTenLop.ValueMember = "TenLopHoc";
        }
        private void Load_CBmaLop()
        {
            string sql = "select MaLopHoc from LopHoc";
            BoDocGhi = new SqlDataAdapter(sql, KetNoi);
            DuLieu = new DataSet();
            BoDocGhi.Fill(DuLieu);
            CBmalop.DataSource = DuLieu.Tables[0];
            CBmalop.DisplayMember = "MaLopHoc";
            CBmalop.ValueMember = "MaLopHoc";
        }

        private void DGVDanhSachTKB_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            CBTenLop.Text = DGVDanhSachTKB.CurrentRow.Cells["TenLopHoc"]?.Value?.ToString();
            CBMon.Text = DGVDanhSachTKB.CurrentRow.Cells["TenMonHoc"]?.Value?.ToString();
            CBTenGV.Text = DGVDanhSachTKB.CurrentRow.Cells["HoTen"]?.Value?.ToString();
            CBmalop.Text = DGVDanhSachTKB.CurrentRow.Cells["MaLopHoc"]?.Value?.ToString();
            CBPhong.Text = DGVDanhSachTKB.CurrentRow.Cells["TenPhongHoc"]?.Value?.ToString();
            if (DGVDanhSachTKB.CurrentRow.Cells["LaBuoiDayBu"].Value != null)
            {
                CkDayBu.Checked = Convert.ToBoolean(DGVDanhSachTKB.CurrentRow.Cells["LaBuoiDayBu"].Value);
            }
            else
            {
                CkDayBu.Checked = false; 
            }
            if (DGVDanhSachTKB.CurrentRow?.Cells["GioBatDau"].Value != DBNull.Value && DateTime.TryParse(DGVDanhSachTKB.CurrentRow.Cells["GioBatDau"].Value.ToString(), out DateTime gioBD))
            {
                DTPGioBD.Value = gioBD;
            }
            else
            {
                DTPGioBD.Value = DateTime.Today;
            }
            if (DGVDanhSachTKB.CurrentRow?.Cells["GioKetThuc"].Value != DBNull.Value && DateTime.TryParse(DGVDanhSachTKB.CurrentRow.Cells["GioKetThuc"].Value.ToString(), out DateTime gioKT))
            {
                DTPGioKT.Value = gioKT;
            }
            else
            {
                DTPGioKT.Value = DateTime.Today;
            }
            if (DGVDanhSachTKB.CurrentRow?.Cells["NgayHoc"].Value != DBNull.Value && DateTime.TryParse(DGVDanhSachTKB.CurrentRow.Cells["NgayHoc"].Value.ToString(), out DateTime ngayHoc))
            {
                DTPNgayHoc.Value = ngayHoc;
            }
            else
            {
                DTPNgayHoc.Value = DateTime.Today;
            }
        }

        private void btnThemTKB_Click(object sender, EventArgs e)
        {
            try
            {
                if(KetNoi.State != ConnectionState.Open)
                {
                    KetNoi.Open();
                }
                string sql = "insert into ThoiKhoaBieu (MaLopHoc, MaMonHoc, MaGiaoVien, NgayHoc, GioBatDau, GioKetThuc,MaPhong,LaBuoiDayBu) values (@malophoc,@mamonhoc,@magiaovien,@ngayhoc,@giobatdau,@gioketthuc,@maphong,@daybu)";
                BoLenh = new SqlCommand(sql, KetNoi);

                BoLenh.Parameters.AddWithValue("@malophoc", CBmalop.SelectedValue);
                BoLenh.Parameters.AddWithValue("@mamonhoc", CBMon.SelectedValue);
                BoLenh.Parameters.AddWithValue("@magiaovien", CBTenGV.SelectedValue);
                BoLenh.Parameters.AddWithValue("@ngayhoc", DTPNgayHoc.Value);
                BoLenh.Parameters.AddWithValue("@giobatdau", DTPGioBD.Value.TimeOfDay);
                BoLenh.Parameters.AddWithValue("@gioketthuc", DTPGioKT.Value.TimeOfDay);
                BoLenh.Parameters.AddWithValue("@maphong",CBPhong.SelectedValue);
                BoLenh.Parameters.AddWithValue("@daybu", CkDayBu.Checked ? 1 :0);

                int cmd = BoLenh.ExecuteNonQuery();
                if(cmd > 0)
                {
                    MessageBox.Show("Thêm thành công", "Thông báo ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Load_TKB();
                }
            }
            catch(Exception ex)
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

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                if (KetNoi.State != ConnectionState.Open)
                {
                    KetNoi.Open();
                }
                string tenlop = CBTenLop.SelectedValue?.ToString() ?? "";
                string sql = @"select lh.TenLopHoc, lh.MaLopHoc, mh.TenMonHoc , gv.HoTen, tkb.NgayHoc, tkb.GioBatDau, tkb.GioKetThuc, tkb.LaBuoiDayBu,gv.MaGiaoVien , tkb.MaTKB, ph.TenPhongHoc
                    from ThoiKhoaBieu tkb
                    join LopHoc lh on tkb.MaLopHoc = lh.MaLopHoc
                    join MonHoc mh on tkb.MaMonHoc = mh.MaMonHoc
                    left join PhongHoc ph on tkb.MaPhong = ph.MaPhong
                    join GiaoVien gv on tkb.MaGiaoVien = gv.MaGiaoVien
                    where (TenLopHoc like @tenlophoc or @tenlophoc = '' )";
                BoLenh = new SqlCommand(sql, KetNoi);
                BoLenh.Parameters.AddWithValue("@tenlophoc", string.IsNullOrEmpty(tenlop) ? "%" : "%" + tenlop + "%");

                BoDocGhi = new SqlDataAdapter(BoLenh);
                DuLieu = new DataSet();
                BoDocGhi.Fill(DuLieu);
                DGVDanhSachTKB.DataSource = DuLieu.Tables[0];
                if (DGVDanhSachTKB.Columns.Count > 0)
                {
                    if (DGVDanhSachTKB.Columns.Contains("TenLopHoc"))
                    {
                        DGVDanhSachTKB.Columns["TenLopHoc"].DisplayIndex = 0;
                    }
                    if (DGVDanhSachTKB.Columns.Contains("TenMonHoc"))
                    {
                        DGVDanhSachTKB.Columns["TenMonHoc"].DisplayIndex = 1;
                    }
                    if (DGVDanhSachTKB.Columns.Contains("HoTen"))
                    {
                        DGVDanhSachTKB.Columns["HoTen"].DisplayIndex = 2;
                    }
                    if (DGVDanhSachTKB.Columns.Contains("NgayHoc"))
                    {
                        DGVDanhSachTKB.Columns["NgayHoc"].DisplayIndex = 3;
                    }
                    if (DGVDanhSachTKB.Columns.Contains("GioBatDau"))
                    {
                        DGVDanhSachTKB.Columns["GioBatDau"].DisplayIndex = 4;
                    }
                    if (DGVDanhSachTKB.Columns.Contains("GioKetThuc"))
                    {
                        DGVDanhSachTKB.Columns["GioKetThuc"].DisplayIndex = 5;
                    }
                    if (DGVDanhSachTKB.Columns.Contains("TenPhongHoc"))
                    {
                        DGVDanhSachTKB.Columns["TenPhongHoc"].DisplayIndex = 6;
                    }
                    if (DGVDanhSachTKB.Columns.Contains("LaBuoiDayBu"))
                    {
                        DGVDanhSachTKB.Columns["LaBuoiDayBu"].DisplayIndex = 7;
                    }
                }

                if (DGVDanhSachTKB.Columns.Contains("MaGiaoVien") || DGVDanhSachTKB.Columns.Contains("MaTKB") || DGVDanhSachTKB.Columns.Contains("MaLopHoc"))
                {
                    DGVDanhSachTKB.Columns["MaLopHoc"].Visible = false;
                    DGVDanhSachTKB.Columns["MaTKB"].Visible = false;
                    DGVDanhSachTKB.Columns["MaGiaoVien"].Visible = false;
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

        private void btnLamSachHV_Click(object sender, EventArgs e)
        {
            if(CBTenLop.Items.Count >0)
            {
                CBTenLop.SelectedItem = 0;
            }
            if(CBMon.Items.Count >0)
            {
                CBMon.SelectedItem = 0;
            }
            if(CBTenGV.Items.Count > 0)
            {
                CBTenGV.SelectedItem = 0;
            }
            if(CBPhong.Items.Count > 0)
            {
                CBPhong.SelectedItem = 0;
            }
            Load_TKB();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (DGVDanhSachTKB.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn lớp cần chỉnh sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                if (KetNoi.State != ConnectionState.Open)
                {
                    KetNoi.Open();
                }

                string maTKB = DGVDanhSachTKB.CurrentRow.Cells["MaTKB"].Value.ToString();

                string sqlupdate = "update ThoiKhoaBieu set MaLopHoc =@malophoc, MaMonHoc =@mamonhoc, MaGiaoVien =@magiaovien,NgayHoc =@ngayhoc,GioBatDau =@giobatdau, GioKetThuc =@gioketthuc,MaPhong =@maphong,LaBuoiDayBu = @daybu where MaTKB =@matkb";
                BoLenh = new SqlCommand(sqlupdate, KetNoi);
                BoLenh.Parameters.AddWithValue("@matkb", maTKB);
                BoLenh.Parameters.AddWithValue("@malophoc", CBmalop.SelectedValue);
                BoLenh.Parameters.AddWithValue("@mamonhoc", CBMon.SelectedValue);
                BoLenh.Parameters.AddWithValue("@magiaovien", CBTenGV.SelectedValue);
                BoLenh.Parameters.AddWithValue("@ngayhoc", DTPNgayHoc.Value);
                BoLenh.Parameters.AddWithValue("@giobatdau", DTPGioBD.Value.TimeOfDay);
                BoLenh.Parameters.AddWithValue("@gioketthuc", DTPGioKT.Value.TimeOfDay);
                BoLenh.Parameters.AddWithValue("@maphong",CBPhong.SelectedValue);
                BoLenh.Parameters.AddWithValue("@daybu", CkDayBu.Checked ? 1 : 0);
                int cmd = BoLenh.ExecuteNonQuery();
                if (cmd > 0)
                {
                    MessageBox.Show("Sửa thành công giáo viên: " + CBTenLop.Text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Load_TKB();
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

        private void btnExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel Files|*.xlsx";
            saveFileDialog.Title = "Lưu file Excel";
            saveFileDialog.FileName = "DanhSach.xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                XuatExcel exporter = new XuatExcel();
                exporter.ExportToExcel(DGVDanhSachTKB, saveFileDialog.FileName, "Danh Sách Thời Khóa Biểu");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string KN = @"Data Source=DESKTOP-AHCPDKH;Initial Catalog=UDQLHocVien;Integrated Security=True;TrustServerCertificate=True";
            int maTKB = Convert.ToInt32(DGVDanhSachTKB.SelectedRows[0].Cells["MaTKB"].Value);
            DialogResult result = MessageBox.Show("nhấn yes để xóa ", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(KN))
                    {
                        conn.Open();
                        string query = "DELETE FROM ThoiKhoaBieu WHERE MaTKB = @ma";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@ma", maTKB);
                            cmd.ExecuteNonQuery();
                            Load_TKB();
                        }
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
