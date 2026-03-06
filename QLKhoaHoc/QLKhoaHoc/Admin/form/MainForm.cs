using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLKhoaHoc
{
    public partial class MainForm : Form
    {
        private string _TenDangNhap;
        public MainForm(string TenDangNhap)
        {
            InitializeComponent();
            _TenDangNhap = TenDangNhap;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
           lblTenDangNhap.Text =("xin chào, "+ _TenDangNhap);  
            Load_usercontrol(new ThongKeControl());
        }

       

       

        private void btnThongTinHV_Click(object sender, EventArgs e)
        {
            Load_usercontrol(new DanhSachHocVienform());
        }
        private void Load_usercontrol(UserControl uc)
        {
            panelcontrol.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelcontrol.Controls.Add(uc);
            uc.BringToFront();
        }

        private void lblThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Nhấn OK để thoát", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                Application.Exit();
            }
        }

        private void btnDanhSachLop_Click(object sender, EventArgs e)
        {
            Load_usercontrol(new DanhSachLopControl());
        }

        private void btnDanhSachGV_Click(object sender, EventArgs e)
        {
            Load_usercontrol(new DanhSachGiaoVienControl());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Load_usercontrol(new ThoiKhoaBieucontrol());
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Nhấn OK để đăng xuất khỏi tài khoản", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                DangNhap dangNhap = new DangNhap();
                dangNhap.Show();
                this.Hide();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Load_usercontrol(new DangKyThiControl());
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Load_usercontrol(new NhapDiemControl());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Load_usercontrol(new QuanLiTaiKhoanControl());
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            Load_usercontrol(new ThongKeControl());
        }
    }
}
