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
    public partial class ThongKeControl : UserControl
    {
        public ThongKeControl()
        {
            InitializeComponent();
        }
        private string KetNoi = @"Data Source=DESKTOP-AHCPDKH;Initial Catalog=UDQLHocVien;Integrated Security=True;TrustServerCertificate=True";


        private void ThongKeControl_Load(object sender, EventArgs e)
        {
            load_HV();
            load_GV();
            load_Phong();
            load_HVThi();
        }
        private void CapNhatSoLuongHV()
        {
            int soLuong = dgvSLHV.Rows.Cast<DataGridViewRow>()
                           .Count(row => !row.IsNewRow);
            lblSLHV.Text = "Số lượng học viên: " + soLuong.ToString();
        }
       private void load_HV()
        {
            try
            {
                using (SqlConnection KN = new SqlConnection(KetNoi))
                {
                    KN.Open();
                    string sql = "select MaSoHocVien from HocVien";
                    using (SqlDataAdapter cmd = new SqlDataAdapter(sql, KN))
                    {
                        DataSet ds = new DataSet();
                        cmd.Fill(ds, "HocVien");
                        dgvSLHV.DataSource = ds.Tables["HocVien"];
                        CapNhatSoLuongHV();
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void CapNhatSoLuongGV()
        {
            int soLuong = dgvSLGV.Rows.Cast<DataGridViewRow>()
                           .Count(row => !row.IsNewRow);
            lblGV.Text = "Số lượng giáo viên: " + soLuong.ToString();
        }
        private void load_GV()
        {
            try
            {
                using (SqlConnection KN = new SqlConnection(KetNoi))
                {
                    KN.Open();
                    string sql = "select MaGiaoVien from GiaoVien";
                    using (SqlDataAdapter cmd = new SqlDataAdapter(sql, KN))
                    {
                        DataSet ds = new DataSet();
                        cmd.Fill(ds, "GiaoVien");
                        dgvSLGV.DataSource = ds.Tables["GiaoVien"];
                        CapNhatSoLuongGV();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void CapNhatSoLuongPhong()
        {
            int soLuong = dgvSLPhong.Rows.Cast<DataGridViewRow>()
                           .Count(row => !row.IsNewRow);
            lblPhong.Text = "Số lượng phòng học: " + soLuong.ToString();
        }
        private void load_Phong()
        {
            try
            {
                using (SqlConnection KN = new SqlConnection(KetNoi))
                {
                    KN.Open();
                    string sql = "select MaPhong from PhongHoc";
                    using (SqlDataAdapter cmd = new SqlDataAdapter(sql, KN))
                    {
                        DataSet ds = new DataSet();
                        cmd.Fill(ds, "PhongHoc");
                        dgvSLPhong.DataSource = ds.Tables["PhongHoc"];
                        CapNhatSoLuongPhong();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void load_HVThi()
        {
            try
            {
                using (SqlConnection KN = new SqlConnection(KetNoi))
                {
                    KN.Open();
                    string sql = "select DiemThi from KetQuaThi";
                    using (SqlDataAdapter cmd = new SqlDataAdapter(sql, KN))
                    {
                        DataSet ds = new DataSet();
                        cmd.Fill(ds, "KetQuaThi");
                        dgvDiem.DataSource = ds.Tables["KetQuaThi"];
                        TinhPhanTramQuaMon();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void TinhPhanTramQuaMon()
        {
            try
            {
                int tongSoHocVien = dgvDiem.Rows.Cast<DataGridViewRow>().Count(row => !row.IsNewRow);
                int soHocVienQuaMon = dgvDiem.Rows.Cast<DataGridViewRow>()
                                                  .Count(row => !row.IsNewRow && Convert.ToDecimal(row.Cells["DiemThi"].Value) >= 5);

                if (tongSoHocVien > 0)
                {
                    decimal phanTramQuaMon = (soHocVienQuaMon / (decimal)tongSoHocVien) * 100;
                    lblQuaMon.Text = "Tỉ lệ đậu " + phanTramQuaMon.ToString("F2") + "%";
                }
                else
                {
                    lblQuaMon.Text = "Không có học viên";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);  
            }
        }

    }
}
