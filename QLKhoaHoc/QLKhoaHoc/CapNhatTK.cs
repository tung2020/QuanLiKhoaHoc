using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace QLKhoaHoc
{
    public class HienTk
    {
        private string KetNoi = @"Data Source=DESKTOP-AHCPDKH;Initial Catalog=UDQLHocVien;Integrated Security=True;TrustServerCertificate=True";

        public DataTable GetAccounts()
        {
            using (SqlConnection conn = new SqlConnection(KetNoi))
            {
                conn.Open();
                string query = "SELECT MaTaiKhoan, TenDangNhap, MatKhauGoc, LoaiTaiKhoan, MaGiaoVien FROM TaiKhoan";
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }
        public DataTable MGV()
        {
            using (SqlConnection KN = new SqlConnection(KetNoi))
            {
                KN.Open();
                string sql = "select HoTen, MaGiaoVien from GiaoVien";
                using (SqlDataAdapter mgv = new SqlDataAdapter(sql,KN))
                {
                    DataTable dt = new DataTable();
                    mgv.Fill(dt);
                    DataRow row = dt.NewRow();
                    row["MaGiaoVien"] = DBNull.Value;
                    row["HoTen"] = "admin";
                    dt.Rows.InsertAt(row, 0);
                    return dt;
                }

            }
        }
        public DataTable LTK()
        {
            using (SqlConnection KN = new SqlConnection(KetNoi))
            {
                KN.Open();
                string sqlltk = "SELECT DISTINCT LoaiTaiKhoan FROM TaiKhoan WHERE LoaiTaiKhoan IN (N'Admin', N'Giáo Viên')";
                using (SqlDataAdapter ltk = new SqlDataAdapter(sqlltk, KN))
                {
                    DataTable dt = new DataTable();
                    ltk.Fill(dt);
                    return dt;
                }

            }
        }
        public void AddAccount(string tendangnhap, string matkhau, string loaitaikhoan, int? magiaovien)
        {
            string matkhauMaHoa = SHA256Pass.HashPassword(matkhau); 

            using (SqlConnection conn = new SqlConnection(KetNoi))
            {
                conn.Open();
                string query = "INSERT INTO TaiKhoan (TenDangNhap, MatKhau, MatKhauGoc, LoaiTaiKhoan, MaGiaoVien) " +
                               "VALUES (@tendangnhap, @matkhau, @matkhaugoc, @loaitaikhoan, @magiaovien)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@tendangnhap", tendangnhap);
                    cmd.Parameters.AddWithValue("@matkhau", matkhauMaHoa);
                    cmd.Parameters.AddWithValue("@matkhaugoc", matkhau);
                    cmd.Parameters.AddWithValue("@loaitaikhoan", loaitaikhoan);
                    cmd.Parameters.AddWithValue("@magiaovien", (object)magiaovien ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateAccount(int mataikhoan, string tendangnhap, string matkhau, string loaitaikhoan, int? magiaovien)
        {
            string matkhauMaHoa = SHA256Pass.HashPassword(matkhau);

            using (SqlConnection conn = new SqlConnection(KetNoi))
            {
                try { 
                conn.Open();
                string query = "UPDATE TaiKhoan SET TenDangNhap = @tendangnhap, MatKhau = @matkhau, MatKhauGoc = @matkhaugoc, " +
                               "LoaiTaiKhoan = @loaitaikhoan, MaGiaoVien = @magiaovien WHERE MaTaiKhoan = @ma";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@tendangnhap", tendangnhap);
                    cmd.Parameters.AddWithValue("@matkhau", matkhauMaHoa);
                    cmd.Parameters.AddWithValue("@matkhaugoc", matkhau);
                    cmd.Parameters.AddWithValue("@loaitaikhoan", loaitaikhoan);
                    cmd.Parameters.AddWithValue("@magiaovien", (object)magiaovien ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ma", mataikhoan);
                    cmd.ExecuteNonQuery();
                }
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        public void DeleteAccount(int mataikhoan)
        {
            using (SqlConnection conn = new SqlConnection(KetNoi))
            {
                conn.Open();
                string query = "DELETE FROM TaiKhoan WHERE MaTaiKhoan = @ma";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ma", mataikhoan);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }

}
