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
using System.Net.NetworkInformation;
using System.Net.Http.Headers;

namespace QLKhoaHoc
{
    public partial class DanhSachLopControl : UserControl
    {
        SqlDataAdapter BoDocGhi;
        SqlCommand BoLenh;
        SqlConnection KetNoi;
        DataSet DuLieu;
        public DanhSachLopControl()
        {
            InitializeComponent();
        }

        private void DanhSachLopControl_Load(object sender, EventArgs e)
        {
            string ChuoiKN = @"Data Source=DESKTOP-AHCPDKH;Initial Catalog=UDQLHocVien;Integrated Security=True;TrustServerCertificate=True";
            KetNoi = new SqlConnection(ChuoiKN);
            Load_Khoa();
            load_DSLop();
            lblSL.Text = "Số lượng học viên: 0";
        }
        private void Load_Khoa()
        {
            string sqlKhoa = "SELECT MaKhoa, TenKhoa FROM Khoa";

            BoDocGhi = new SqlDataAdapter(sqlKhoa, KetNoi);
            DuLieu = new DataSet();
            BoDocGhi.Fill(DuLieu, "Khoa");
            CBKhoa.DataSource = DuLieu.Tables["Khoa"];
            CBKhoa.DisplayMember = "TenKhoa";
            CBKhoa.ValueMember = "MaKhoa";
            
        }
        private void load_DSLop()
        {
            string sqlLopKhoa = "SELECT LopHoc.TenLopHoc, Khoa.TenKhoa, Khoa.MaKhoa, LopHoc.MaLopHoc " +
                        "FROM LopHoc " +
                        "JOIN Khoa ON LopHoc.MaKhoa = Khoa.MaKhoa";
            BoDocGhi = new SqlDataAdapter(sqlLopKhoa, KetNoi);
            DuLieu=new DataSet();
            BoDocGhi.Fill(DuLieu);
            DGVDanhSachLop.DataSource = DuLieu.Tables[0];
            DGVDanhSachLop.Columns["MaKhoa"].Visible = false;
            DGVDanhSachLop.Columns["MaLopHoc"].Visible=false;
        }

        private void DGVDanhSachLop_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (DGVDanhSachLop.Rows.Count == 0 || DGVDanhSachLop.CurrentRow == null || DGVDanhSachLop.CurrentRow.Index < 0)
            {
                MessageBox.Show("Không có dữ liệu để chọn!");
                return;
            }
            CBKhoa.Text = DGVDanhSachLop.CurrentRow.Cells["TenKhoa"]?.Value?.ToString();
            txtTenLop.Text = DGVDanhSachLop.CurrentRow.Cells["TenLopHoc"]?.Value?.ToString();
        }

        private void btnThemHV_Click(object sender, EventArgs e)
        {
                        string tenlop = DGVDanhSachLop.CurrentRow.Cells["TenLopHoc"].Value.ToString();
            if (txtTenLop.Text == "")
            {
                MessageBox.Show("Vui lòng điền tên lớp " + txtTenLop.Text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            else if(txtTenLop.Text == tenlop)
            {
                MessageBox.Show("Lớp đã tồn tại", "thông báo",MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                try
                {
                    if (KetNoi.State != ConnectionState.Open)
                    {
                        KetNoi.Open();
                    }
                    string sqlADD = "insert into LopHoc (TenLopHoc, MaKhoa) values (@tenlophoc,@makhoa)";
                    BoLenh = new SqlCommand(sqlADD, KetNoi);
                    BoLenh.Parameters.AddWithValue("@tenlophoc", txtTenLop.Text);
                    BoLenh.Parameters.AddWithValue("@makhoa", CBKhoa.SelectedValue);
                    int cmd = BoLenh.ExecuteNonQuery();
                    if (cmd > 0)
                    {
                        MessageBox.Show("Thêm thành công lớp: " + txtTenLop.Text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        load_DSLop();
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
            if (DGVDanhSachLop.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn lớp cần xóa " , "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa lớp này không", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        if (KetNoi.State != ConnectionState.Open)
                        {
                            KetNoi.Open();
                        }
                        string XoaHV = "delete from LopHoc where TenLopHoc = @tenlophoc";
                        BoLenh = new SqlCommand(XoaHV, KetNoi);
                        BoLenh.Parameters.AddWithValue("@tenlophoc", txtTenLop.Text);
                        int cmd = BoLenh.ExecuteNonQuery();
                        if (cmd > 0)
                        {
                            MessageBox.Show("Xóa thành công lớp" + txtTenLop.Text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            load_DSLop();
                        }
                    }
                    catch
                    {
                        MessageBox.Show("Vui lòng xóa toàn bộ học viên trong lớp trước khi xóa lớp", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnSuaHV_Click(object sender, EventArgs e)
        {
            if (DGVDanhSachLop.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn lớp cần chỉnh sửa ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    string maLopHoc = DGVDanhSachLop.CurrentRow.Cells["MaLopHoc"].Value.ToString();
                    string XoaHV = "update LopHoc set TenLopHoc = @tenlophoc, MaKhoa = @makhoa where MaLopHoc = @malophoc ";
                    BoLenh = new SqlCommand(XoaHV, KetNoi);
                    BoLenh.Parameters.AddWithValue("@tenlophoc", txtTenLop.Text);
                    BoLenh.Parameters.AddWithValue("@makhoa", CBKhoa.SelectedValue);
                    BoLenh.Parameters.AddWithValue("@malophoc", maLopHoc);
                    int cmd = BoLenh.ExecuteNonQuery();
                    if (cmd > 0)
                    {
                        MessageBox.Show("Sửa thành công lớp" + txtTenLop.Text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        load_DSLop();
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

       

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                if (KetNoi.State != ConnectionState.Open)
                {
                    KetNoi.Open();
                }
                string tenLop = txtTenLop.Text.Trim();
                string maKhoa = CBKhoa.SelectedValue?.ToString() ?? "";
                string timkiem = "select LopHoc.TenLopHoc, Khoa.TenKhoa from LopHoc " +
                                 "join Khoa on LopHoc.MaKhoa = Khoa.MaKhoa " +
                                 "where (@tenlophoc = '' or TenLopHoc LIKE @tenlophoc) " +
                                 "and (@makhoa = '' or Khoa.MaKhoa = @makhoa)";
                BoLenh = new SqlCommand(timkiem, KetNoi);


                BoLenh.Parameters.AddWithValue("@tenlophoc", string.IsNullOrEmpty(tenLop) ? "%" : "%" + tenLop + "%");
                BoLenh.Parameters.AddWithValue("@makhoa", string.IsNullOrEmpty(maKhoa) ? "%" : maKhoa);

                BoDocGhi = new SqlDataAdapter(BoLenh);
                DuLieu = new DataSet();
                BoDocGhi.Fill(DuLieu);
                DGVDanhSachLop.DataSource = DuLieu.Tables[0];

                if (DGVDanhSachHV.Columns.Count > 0)
                {
                    if (DGVDanhSachLop.Columns.Contains("TenLopHoc"))
                        DGVDanhSachLop.Columns["TenLopHoc"].DisplayIndex = 0;

                    if (DGVDanhSachLop.Columns.Contains("TenKhoa"))
                        DGVDanhSachLop.Columns["TenKhoa"].DisplayIndex = 1;
                }
                if (DGVDanhSachLop.Columns.Contains("MaKhoa") )
                {     
                    DGVDanhSachLop.Columns["MaKhoa"].Visible = false;
                }
                if (DGVDanhSachHV.Columns.Count > 0)
                {
                    if (DGVDanhSachHV.Columns.Contains("MaSoHocVien"))
                    {
                        DGVDanhSachHV.Columns["MaSoHocVien"].DisplayIndex = 0;
                    }
                    if (DGVDanhSachHV.Columns.Contains("HoTen"))
                    {
                        DGVDanhSachHV.Columns["HoTen"].DisplayIndex = 1;
                    }
                    if (DGVDanhSachHV.Columns.Contains("GioiTinh"))
                    {
                        DGVDanhSachHV.Columns["GioiTinh"].DisplayIndex = 2;
                    }
                    if (DGVDanhSachHV.Columns.Contains("NgaySinh"))
                    {
                        DGVDanhSachHV.Columns["NgaySinh"].DisplayIndex = 3; 
                    }
                    if (DGVDanhSachHV.Columns.Contains("Email"))
                    {
                        DGVDanhSachHV.Columns["Email"].DisplayIndex = 4;                       
                    }
                    if (DGVDanhSachHV.Columns.Contains("SoDienThoai"))
                    {
                        DGVDanhSachHV.Columns["SoDienThoai"].DisplayIndex = 5;                     
                    }
                    if (DGVDanhSachHV.Columns.Contains("DiaChi"))
                    {
                        DGVDanhSachHV.Columns["DiaChi"].DisplayIndex = 6;
                    }                  
                    if (DGVDanhSachHV.Columns.Contains("TenLopHoc"))
                    {
                        DGVDanhSachHV.Columns["TenLopHoc"].DisplayIndex = 7;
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
        private void Load_DataHV()
        {
            if (string.IsNullOrWhiteSpace(txtTenLop.Text))
            {
                DGVDanhSachHV.DataSource = null;
                return;
            }
            try
            {
                if(KetNoi.State != ConnectionState.Open)
                {
                    KetNoi.Open();
                }
                string selectHV = "SELECT HV.MaSoHocVien, HV.HoTen, HV.GioiTinh, HV.NgaySinh, HV.Email, HV.SoDienThoai, HV.DiaChi, LH.TenLopHoc FROM HocVien HV LEFT JOIN LopHoc LH ON HV.MaLopHoc = LH.MaLopHoc where TenLopHoc =@tenlophoc";
                BoLenh = new SqlCommand(selectHV, KetNoi);
                BoLenh.Parameters.AddWithValue("@tenlophoc", txtTenLop.Text);

                BoDocGhi = new SqlDataAdapter(BoLenh);
                DuLieu = new DataSet();
                BoDocGhi.Fill(DuLieu);
                DGVDanhSachHV.DataSource = DuLieu.Tables[0];

                CapNhatSoLuong();

                if (DuLieu.Tables[0].Rows.Count > 0)
                {
                    DGVDanhSachHV.DataSource = DuLieu.Tables[0];
                }
                else
                {
                    DGVDanhSachHV.DataSource = null;
                }
            }
            catch(Exception ex) 
            {
                MessageBox.Show("Lỗi"+ex.Message);
            }
            finally
            {
                if (KetNoi.State == ConnectionState.Open)
                {
                    KetNoi.Close();
                }
            }
        }

        private void btnRefesh_Click(object sender, EventArgs e)
        {
            if (CBKhoa.Items.Count > 0)
            {
                CBKhoa.SelectedItem = 0;
            }
            txtTenLop.Clear();
            load_DSLop();
            CapNhatSoLuong();
        }

        private void txtTenLop_TextChanged(object sender, EventArgs e)
        {
            Load_DataHV();
        }
        private void CapNhatSoLuong()
        {
            int soLuong = DGVDanhSachHV.Rows.Cast<DataGridViewRow>()
                           .Count(row => !row.IsNewRow);
            lblSL.Text = "Số lượng học viên: " + soLuong.ToString();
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
                exporter.ExportToExcel(DGVDanhSachHV, saveFileDialog.FileName, "Danh Sách Học Viên " + txtTenLop.Text);
            }
        }
    }
}
