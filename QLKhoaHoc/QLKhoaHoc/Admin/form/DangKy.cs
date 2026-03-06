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
    public partial class DangKy : Form
    {
        SqlDataAdapter BoDocGhi;
        SqlCommand BoLenh;
        SqlConnection KetNoi;
        DataSet DuLieu;
        public DangKy()
        {
            InitializeComponent();
        }
        public List<int> DanhSachDaDangKy { get; set; } = new List<int>();
        Dictionary<string, bool> selectedRows = new Dictionary<string, bool>(); //lưu check
        private void DangKy_Load(object sender, EventArgs e)
        {
            string ChuoiKN = @"Data Source=DESKTOP-AHCPDKH;Initial Catalog=UDQLHocVien;Integrated Security=True;TrustServerCertificate=True";
            KetNoi = new SqlConnection(ChuoiKN);
            LoadHocVien();
            load_Lop();
        }
        private void LoadHocVien()
        {
            try 
            {
                if(KetNoi.State != ConnectionState.Open)
                {
                    KetNoi.Open();
                }
                string Sqldangky = @"
                     select  hv. MaHocVien, hv.MaSoHocVien, hv.HoTen, l.TenLopHoc, l.MaLopHoc, dk.NgayThi
                     from HocVien hv
                     join LopHoc l on hv.MaLopHoc = l.MaLopHoc
                     left join DangKyThi dk on hv.MaHocVien = dk.MaHocVien";

                BoDocGhi = new SqlDataAdapter(Sqldangky, KetNoi);
                DuLieu = new DataSet();
                BoDocGhi.Fill(DuLieu);

                DGVDangKy.DataSource = DuLieu.Tables[0];

                DGVDangKy.Columns["MalopHoc"].Visible = false;
                DGVDangKy.Columns["MaHocVien"].Visible = false;
                
                if (!DGVDangKy.Columns.Contains("chkSelect"))
                {
                    DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
                    chk.HeaderText = "Chọn";
                    chk.Name = "chkSelect";
                    chk.Width = 50;
                    DGVDangKy.Columns.Insert(4, chk);
                }
                foreach (DataGridViewRow row in DGVDangKy.Rows)
                {
                    int maSoHocVien = Convert.ToInt32(row.Cells["MaHocVien"].Value);
                    if (DanhSachDaDangKy.Contains(maSoHocVien))
                    {
                        row.Cells["chkSelect"].Value = true;
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if(KetNoi.State == ConnectionState.Open)
                {
                    KetNoi.Close();
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
                if (KetNoi.State != ConnectionState.Open)
                {
                    KetNoi.Open();
                }
        
                SqlTransaction transaction = KetNoi.BeginTransaction();
                try
                {
                    string sqlDL = "delete from DangKyThi";
                    BoLenh = new SqlCommand(sqlDL,KetNoi,transaction);
                    BoLenh.ExecuteNonQuery();
               
                    string insertQuery = "insert into DangKyThi (MaHocVien, NgayThi, MaLopHoc) values (@mahocvien, @ngaythi, @malophoc)";
                    BoLenh = new SqlCommand(insertQuery, KetNoi, transaction);

                    int selectedCount = 0;
                    foreach (DataGridViewRow row in DGVDangKy.Rows)
                    {
                        if (row.Cells["chkSelect"].Value != null && (bool)row.Cells["chkSelect"].Value)
                        {
                            int maHocVien = Convert.ToInt32(row.Cells["MaHocVien"].Value);
                            DateTime ngayThi = Convert.ToDateTime(row.Cells["NgayThi"].Value);
                            int maLopHoc = Convert.ToInt32(row.Cells["MaLopHoc"].Value);

                            BoLenh = new SqlCommand(insertQuery, KetNoi , transaction);
                            BoLenh.Parameters.Clear();
                            BoLenh.Parameters.AddWithValue("@mahocvien", maHocVien);
                            BoLenh.Parameters.AddWithValue("@ngaythi", ngayThi);
                            BoLenh.Parameters.AddWithValue("@malophoc", maLopHoc);
                            BoLenh.ExecuteNonQuery();
                            selectedCount++;
                        }
                    }
                    if (selectedCount > 0)
                    {
                        transaction.Commit();
                        MessageBox.Show("Đăng ký thi thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK; 
                        this.Close();
                    }
                    else
                    {
                        transaction.Rollback();
                        MessageBox.Show("Vui lòng chọn ít nhất một học viên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Lỗi khi đăng ký thi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                LuuCheck();
                if(KetNoi.State != ConnectionState.Open)
                {
                    KetNoi.Open();
                }
                string tenlop = CBLop.SelectedValue?.ToString() ?? "";
                string sql = @"
                     select  hv. MaHocVien, hv.MaSoHocVien, hv.HoTen, l.TenLopHoc, l.MaLopHoc, dk.NgayThi
                     from HocVien hv
                     join LopHoc l on hv.MaLopHoc = l.MaLopHoc
                     left join DangKyThi dk on hv.MaHocVien = dk.MaHocVien
                     where (TenLopHoc like @tenlop or @tenlop = '')";
                BoLenh = new SqlCommand(sql,KetNoi);
                BoLenh.Parameters.AddWithValue("@tenlop", string.IsNullOrEmpty(tenlop) ? "%" : "%" + tenlop + "%");

                BoDocGhi = new SqlDataAdapter(BoLenh);
                DuLieu = new DataSet();
                BoDocGhi.Fill(DuLieu);
                DGVDangKy.DataSource = DuLieu.Tables[0];
                if (DGVDangKy.Columns.Count > 0)
                {
                    if (DGVDangKy.Columns.Contains("MaSoHocVien"))
                    {
                        DGVDangKy.Columns["MaSoHocVien"].DisplayIndex = 0;
                    }
                    if (DGVDangKy.Columns.Contains("HoTen"))
                    {
                        DGVDangKy.Columns["HoTen"].DisplayIndex = 1;
                    }
                    if (DGVDangKy.Columns.Contains("TenLopHoc"))
                    {
                        DGVDangKy.Columns["TenLopHoc"].DisplayIndex = 2;
                    }
                    if (DGVDangKy.Columns.Contains("NgayThi"))
                    {
                        DGVDangKy.Columns["NgayThi"].DisplayIndex = 3;
                    }
                    if (DGVDangKy.Columns.Contains("chkSelect"))
                    {
                        DGVDangKy.Columns["chkSelect"].DisplayIndex = 4;
                    }
                }
               
                if (DGVDangKy.Columns.Contains("MaLopHoc") || DGVDangKy.Columns.Contains("MaHocVien"))
                {
                    DGVDangKy.Columns["MaLopHoc"].Visible = false;
                    DGVDangKy.Columns["MaHocVien"].Visible = false;
                }
                KhoiPhucCheck();
            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if(KetNoi.State == ConnectionState.Open)
                {
                    KetNoi.Close();
                }
            }
        }
        private void load_Lop()
        {
            string sql = "select TenLopHoc from LopHoc";
            BoDocGhi = new SqlDataAdapter(sql, KetNoi);
            DuLieu = new DataSet();
            BoDocGhi.Fill(DuLieu);
            CBLop.DataSource = DuLieu.Tables[0];
            CBLop.DisplayMember = "TenLopHoc";
            CBLop.ValueMember = "TenLopHoc";
        }
        private void LuuCheck()
        {
            foreach (DataGridViewRow row in DGVDangKy.Rows)
            {
                if (row.Cells["MaSoHocVien"].Value != null)
                {
                    string maSo = row.Cells["MaSoHocVien"].Value.ToString();
                    bool isChecked = Convert.ToBoolean(row.Cells["chkSelect"].Value);
                    if (selectedRows.ContainsKey(maSo))
                    {
                        selectedRows[maSo] = isChecked;
                    }
                    else
                    {
                        selectedRows.Add(maSo, isChecked);
                    }
                }
            }
        }
        private void KhoiPhucCheck()
        {
            foreach (DataGridViewRow row in DGVDangKy.Rows)
            {
                if (row.Cells["MaSoHocVien"].Value != null)
                {
                    string maSo = row.Cells["MaSoHocVien"].Value.ToString();
                    if (selectedRows.ContainsKey(maSo))
                    {
                        row.Cells["chkSelect"].Value = selectedRows[maSo];
                    }
                    else
                    {
                        row.Cells["chkSelect"].Value = false;
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(CBLop.Items.Count > 0)
            {
                CBLop.SelectedIndex = 0;
            }
            LoadHocVien();
        }
    }
}
