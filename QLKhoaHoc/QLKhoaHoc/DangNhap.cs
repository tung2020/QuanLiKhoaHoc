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
using System.Runtime.InteropServices;

namespace QLKhoaHoc
{
    public partial class DangNhap : Form
    {
        SqlConnection KetNoi;
        SqlDataAdapter BoDocGhi;
        SqlCommand BoLenh;
        DataSet DuLieu;
        public DangNhap()
        {
            InitializeComponent();
            panelDangNhap();
        }
        private void panelDangNhap()
        {
           
            panel3.BackColor = Color.FromArgb(100, 255, 255, 255); 
        }

        private void label1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Nhấn OK để thoát", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                Application.Exit();
            }
        }

        private void CBshowMK_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.PasswordChar = CBshowMK.Checked ? '\0' : '*';
        }
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if(txtTenDangNhap.Text == "" || txtMatKhau.Text == "")
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản hoặc mật khẩu để đăng nhập ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
               if(CBLoaiTK.SelectedValue == null)
                {
                    MessageBox.Show("vui lòng chọn loại tài khoản");
                    return;
                }
                else
                {
                    string tenDangNhap = txtTenDangNhap.Text.Trim();
                    string matKhauNhap = txtMatKhau.Text.Trim();
                    string loaiTKDangChon = CBLoaiTK.SelectedValue.ToString();

                    string matKhauMaHoa = SHA256Pass.HashPassword(matKhauNhap);
                    try
                    {

                        if(KetNoi.State != ConnectionState.Open)
                        {
                            KetNoi.Open();
                        }
                        string SlDangNhap = "select LoaiTaiKhoan from TaiKhoan where TenDangNhap = @username and MatKhau = @password ";
                        BoLenh = new SqlCommand(SlDangNhap, KetNoi);
                        BoLenh.Parameters.AddWithValue("@username", tenDangNhap);
                        BoLenh.Parameters.AddWithValue("@password",matKhauMaHoa);
                        

                        object cmd = BoLenh.ExecuteScalar();
                        if(cmd == null)
                        {
                            MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng","Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        string LoaiTK = cmd.ToString();
                        string LoaiTKDangChon = CBLoaiTK.SelectedValue.ToString();
                        if (LoaiTK != LoaiTKDangChon)
                        {
                            MessageBox.Show("Loại tài khoản không đúng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        else
                        {
                            if (LoaiTKDangChon == "Admin")
                            {
                                string TenDangNhap = txtTenDangNhap.Text.Trim();
                                MainForm mainForm = new MainForm(TenDangNhap);
                                mainForm.Show();
                                this.Hide();
                            }
                            else if (LoaiTKDangChon == "Giáo Viên")
                            {
                                string TenDangNhap = txtTenDangNhap.Text.Trim();
                                MainFormGV mainFormGV = new MainFormGV(TenDangNhap);
                                mainFormGV.Show();
                                this.Hide();
                            }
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
                            KetNoi.Close(); ;
                        }
                    }
                }
            }
        }
        string ChuoiKN = @"Data Source=DESKTOP-AHCPDKH;Initial Catalog=UDQLHocVien;Integrated Security=True;TrustServerCertificate=True";
       
        private void DangNhap_Load(object sender, EventArgs e)
        {
            KetNoi = new SqlConnection(ChuoiKN);
            loadCBBloaiTK();
        }
            private void loadCBBloaiTK()
            {
                string listLTK = "SELECT DISTINCT LoaiTaiKhoan FROM TaiKhoan WHERE LoaiTaiKhoan IN (N'Admin', N'Giáo Viên')";  

                BoDocGhi = new SqlDataAdapter(listLTK, KetNoi);
                DuLieu = new DataSet();
                BoDocGhi.Fill(DuLieu);

                CBLoaiTK.DisplayMember = "LoaiTaiKhoan";
                CBLoaiTK.ValueMember = "LoaiTaiKhoan"; 
                CBLoaiTK.DataSource = DuLieu.Tables[0];
                CBLoaiTK.SelectedIndex = 1;
            }
    }
}
