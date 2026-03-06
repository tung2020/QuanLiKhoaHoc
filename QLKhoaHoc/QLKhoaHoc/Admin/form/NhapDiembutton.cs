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
    public partial class NhapDiembutton : Form
    {
        SqlDataAdapter BoDocGhi;
        SqlCommand BoLenh;
        SqlConnection KetNoi;
        DataSet DuLieu;
        public NhapDiembutton()
        {
            InitializeComponent();
        }
        public event Action DiemDaLuu;
        private void NhapDiembutton_Load(object sender, EventArgs e)
        {
            string ChuoiKN = @"Data Source=DESKTOP-AHCPDKH;Initial Catalog=UDQLHocVien;Integrated Security=True;TrustServerCertificate=True";
            KetNoi = new SqlConnection(ChuoiKN);
            Load_DataHV();

            foreach (DataGridViewRow row in DGVNhap.Rows)
            {
                int maSoHocVien = Convert.ToInt32(row.Cells["MaSoHocVien"].Value);

                if (danhSachDiem.ContainsKey(maSoHocVien))
                {
                    row.Cells["DiemThi"].Value = danhSachDiem[maSoHocVien]; 
                }
            }
        }
        private Dictionary<int, decimal> danhSachDiem;

        public NhapDiembutton(Dictionary<int, decimal> diemThiList)
        {
            InitializeComponent();
            this.danhSachDiem = diemThiList;
        }
        private void Load_DataHV()
        {
            string selectHV = @"SELECT 
                                hv.MaSoHocVien, 
                                hv.HoTen, 
                                lh.MaLopHoc,
                                lh.TenLopHoc, 
                                dk.NgayThi,
                                hv.MaHocVien
                            FROM DangKyThi dk
                            JOIN HocVien hv ON dk.MaHocVien = hv.MaHocVien
                            JOIN LopHoc lh ON dk.MaLopHoc = lh.MaLopHoc
                            ORDER BY dk.NgayThi ASC, lh.TenLopHoc ASC";
            BoDocGhi = new SqlDataAdapter(selectHV, KetNoi);
            DuLieu = new DataSet();
            BoDocGhi.Fill(DuLieu);
            DGVNhap.DataSource = DuLieu.Tables[0];
            DGVNhap.Columns["MaHocVien"].Visible = false;
            DGVNhap.Columns["MaLopHoc"].Visible = false ;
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
                List<DataGridViewRow> luudongxoa = new List<DataGridViewRow>();
                foreach (DataGridViewRow row in DGVNhap.Rows)
                {
                    int maHocVien = Convert.ToInt32(row.Cells["MaHocVien"].Value);
                    int maLopHoc = Convert.ToInt32(row.Cells["MaLopHoc"].Value);

                    if (row.Cells["DiemThi"].Value == null || row.Cells["DiemThi"].Value == DBNull.Value || string.IsNullOrWhiteSpace(row.Cells["DiemThi"].Value.ToString()))
                    {
                        string deleteQuery = "DELETE FROM KetQuaThi WHERE MaHocVien = @MaHocVien AND MaLopHoc = @MaLopHoc";
                        BoLenh = new SqlCommand(deleteQuery, KetNoi, transaction);

                        BoLenh.Parameters.AddWithValue("@MaHocVien", maHocVien);
                        BoLenh.Parameters.AddWithValue("@MaLopHoc", maLopHoc);
                        BoLenh.ExecuteNonQuery();
                        luudongxoa.Add(row);
                    }
                    else
                    {
                        decimal diemThi = Convert.ToDecimal(row.Cells["DiemThi"].Value);
                        DateTime ngayThi = Convert.ToDateTime(row.Cells["NgayThi"].Value);
                        string checkQuery = "select count(*) from KetQuaThi where MaHocVien = @MaHocVien and MaLopHoc = @MaLopHoc";
                        BoLenh = new SqlCommand(checkQuery, KetNoi, transaction);
                        BoLenh.Parameters.AddWithValue("@MaHocVien", maHocVien);
                        BoLenh.Parameters.AddWithValue("@MaLopHoc", maLopHoc);
                        int count = (int)BoLenh.ExecuteScalar();
                        if (count > 0)
                        {
                            string updateQuery = "update KetQuaThi set DiemThi = @DiemThi, NgayThi = @NgayThi where MaHocVien = @MaHocVien and MaLopHoc = @MaLopHoc";
                            BoLenh = new SqlCommand(updateQuery, KetNoi, transaction);

                            BoLenh.Parameters.AddWithValue("@DiemThi", diemThi);
                            BoLenh.Parameters.AddWithValue("@NgayThi", ngayThi);
                            BoLenh.Parameters.AddWithValue("@MaHocVien", maHocVien);
                            BoLenh.Parameters.AddWithValue("@MaLopHoc", maLopHoc);
                            BoLenh.ExecuteNonQuery();

                        }
                        else
                        {
                            string insertQuery = "insert into KetQuaThi (MaHocVien, MaLopHoc, DiemThi, NgayThi) values (@MaHocVien, @MaLopHoc, @DiemThi, @NgayThi)";
                            BoLenh = new SqlCommand(insertQuery, KetNoi, transaction);

                            BoLenh.Parameters.AddWithValue("@MaHocVien", maHocVien);
                            BoLenh.Parameters.AddWithValue("@MaLopHoc", maLopHoc);
                            BoLenh.Parameters.AddWithValue("@DiemThi", diemThi);
                            BoLenh.Parameters.AddWithValue("@NgayThi", ngayThi);
                            BoLenh.ExecuteNonQuery();

                        }
                    }
                }
                Invoke(new Action(() =>
                {
                    if (DGVNhap.IsCurrentCellInEditMode)
                    {
                        DGVNhap.EndEdit();
                    }

                    foreach (var row in luudongxoa)
                    {
                        if (!row.IsNewRow) 
                        {
                            DGVNhap.Rows.Remove(row);
                        }
                    }
                }));
                transaction.Commit();
                    MessageBox.Show("Lưu điểm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DiemDaLuu?.Invoke();
                    this.Close();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                MessageBox.Show("Lỗi khi đăng ký thi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

       
    }
}
