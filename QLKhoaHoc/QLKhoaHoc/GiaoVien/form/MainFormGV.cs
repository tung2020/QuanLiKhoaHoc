using QLKhoaHoc.GiaoVien;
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
    public partial class MainFormGV : Form
    {
        public MainFormGV()
        {
            InitializeComponent();
        }
        private string _TenDangNhap;
        public MainFormGV(string TenDangNhap)
        {
            InitializeComponent();
            _TenDangNhap = TenDangNhap;
        }
        private void MainFormGV_Load(object sender, EventArgs e)
        {
            lblTenDangNhap.Text = ("xin chào, " + _TenDangNhap);
        }
        private void Load_usercontrol(UserControl uc)
        {
            panel3.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panel3.Controls.Add(uc);
            uc.BringToFront();
        }
        private void button5_Click_1(object sender, EventArgs e)
        {
            Load_usercontrol(new NhapDiemControl());
        }

        private void lblThoat_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Nhấn OK để thoát", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                Application.Exit();
            }
        }

        private void btnDangXuat_Click_1(object sender, EventArgs e)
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

        private void btnThongTinHV_Click(object sender, EventArgs e)
        {
            Load_usercontrol(new ThongTinHVControlGV());
        }

        private void btnDanhSachLop_Click(object sender, EventArgs e)
        {
            Load_usercontrol(new LopControlGV());
        }

        private void btnDanhSachGV_Click(object sender, EventArgs e)
        {
            Load_usercontrol(new GiaoVienControlGV());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Load_usercontrol(new ThoiKhoaBieuControlGV());
        }
    }
}
