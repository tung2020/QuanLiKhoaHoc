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
    public partial class QuanLiTaiKhoanControl : UserControl
    {
        public QuanLiTaiKhoanControl()
        {
            InitializeComponent();
        }

        private void QuanLiTaiKhoanControl_Load(object sender, EventArgs e)
        {
            load_TK();
            load_TenGV();
            load_LoaiTK();
        }
        private void load_TK()
        {
            HienTk accountService = new HienTk();
            dgvTaiKhoan.DataSource = accountService.GetAccounts();
            dgvTaiKhoan.Columns["MaTaiKhoan"].Visible = false;
            dgvTaiKhoan.Columns["MaGiaoVien"].Visible = false ;
        }
        private void load_TenGV()
        {
            HienTk hienTk = new HienTk();

            CBMGV.DataSource = hienTk.MGV();
            CBMGV.DisplayMember = "HoTen";
            CBMGV.ValueMember = "MaGiaoVien";
        }
        private void load_LoaiTK()
        {
            HienTk hienTk = new HienTk();
            CbloaiTK.DataSource = hienTk.LTK();
            CbloaiTK.DisplayMember = "LoaiTaiKhoan";
            CbloaiTK.ValueMember = "LoaiTaiKhoan";
        }
        private void add_Click(object sender, EventArgs e)
        {
            HienTk hienmk = new HienTk();
            string tendangnhap = txtTaiKhoan.Text;
            string matkhau = txtMatKhau.Text;
            string loaitaikhoan = CbloaiTK.Text.Trim();
            int? magiaovien = CBMGV.SelectedValue == null || CBMGV.SelectedValue.ToString() == ""
              ? (int?)null
              : Convert.ToInt32(CBMGV.SelectedValue);

            hienmk.AddAccount(tendangnhap, matkhau, loaitaikhoan, magiaovien);
            MessageBox.Show("Thêm tài khoản thành công!");
            load_TK();
        }

        private void update_Click(object sender, EventArgs e)
        {
            HienTk hienTk = new HienTk();
            if (dgvTaiKhoan.SelectedRows.Count > 0)
            {
                int mataikhoan = Convert.ToInt32(dgvTaiKhoan.SelectedRows[0].Cells["MaTaiKhoan"].Value);
                string tendangnhap = txtTaiKhoan.Text;
                string matkhau = txtMatKhau.Text;
                string loaitaikhoan = CbloaiTK.Text.Trim();
                int? magiaovien = CBMGV.SelectedValue == null || CBMGV.SelectedValue.ToString() == ""
                  ? (int?)null
                  : Convert.ToInt32(CBMGV.SelectedValue);


                hienTk.UpdateAccount(mataikhoan, tendangnhap, matkhau, loaitaikhoan, magiaovien);
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                load_TK();
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            HienTk hienTk = new HienTk();
            if (dgvTaiKhoan.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa tài khoản này","Thông báo",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
                if(result == DialogResult.Yes) { 
                int mataikhoan = Convert.ToInt32(dgvTaiKhoan.SelectedRows[0].Cells["MaTaiKhoan"].Value);
                hienTk.DeleteAccount(mataikhoan);
                MessageBox.Show("Xóa tài khoản thành công!","Thông báo",MessageBoxButtons.OK,MessageBoxIcon.Information);
                load_TK();
                }
            }
        }

        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtTaiKhoan.Text = dgvTaiKhoan.CurrentRow.Cells["TenDangNhap"]?.Value?.ToString().Trim();
            txtMatKhau.Text = dgvTaiKhoan.CurrentRow.Cells["MatKhauGoc"]?.Value?.ToString().Trim();
            CbloaiTK.Text = dgvTaiKhoan.CurrentRow.Cells["LoaiTaiKhoan"]?.Value?.ToString().Trim();
            CBMGV.Text = dgvTaiKhoan.CurrentRow.Cells["MaGiaoVien"]?.Value?.ToString().Trim();

        }
    }
}
