namespace QLKhoaHoc
{
    partial class DanhSachLopControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.MaSoHocVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnSuaHV = new System.Windows.Forms.Button();
            this.btnXoaHV = new System.Windows.Forms.Button();
            this.btnThemHV = new System.Windows.Forms.Button();
            this.GioiTinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgaySinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoDienThoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DiaChi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CBKhoa = new System.Windows.Forms.ComboBox();
            this.txtTenLop = new System.Windows.Forms.TextBox();
            this.HoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.udqlHocVienDataSet1 = new QLKhoaHoc.UDQLHocVienDataSet();
            this.panel1 = new System.Windows.Forms.Panel();
            this.DGVDanhSachHV = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.lblSL = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnDSHV = new System.Windows.Forms.Panel();
            this.btnRefesh = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.DGVDanhSachLop = new System.Windows.Forms.DataGridView();
            this.TenLopHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenKhoa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaKhoa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label6 = new System.Windows.Forms.Label();
            this.btnExcel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.udqlHocVienDataSet1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVDanhSachHV)).BeginInit();
            this.pnDSHV.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVDanhSachLop)).BeginInit();
            this.SuspendLayout();
            // 
            // MaSoHocVien
            // 
            this.MaSoHocVien.DataPropertyName = "MaSoHocVien";
            this.MaSoHocVien.HeaderText = "Mã số học viên";
            this.MaSoHocVien.MinimumWidth = 6;
            this.MaSoHocVien.Name = "MaSoHocVien";
            this.MaSoHocVien.Width = 115;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(515, 72);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(128, 36);
            this.btnTimKiem.TabIndex = 19;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // btnSuaHV
            // 
            this.btnSuaHV.Location = new System.Drawing.Point(360, 72);
            this.btnSuaHV.Name = "btnSuaHV";
            this.btnSuaHV.Size = new System.Drawing.Size(128, 36);
            this.btnSuaHV.TabIndex = 17;
            this.btnSuaHV.Text = "Sửa";
            this.btnSuaHV.UseVisualStyleBackColor = true;
            this.btnSuaHV.Click += new System.EventHandler(this.btnSuaHV_Click);
            // 
            // btnXoaHV
            // 
            this.btnXoaHV.Location = new System.Drawing.Point(188, 72);
            this.btnXoaHV.Name = "btnXoaHV";
            this.btnXoaHV.Size = new System.Drawing.Size(128, 36);
            this.btnXoaHV.TabIndex = 16;
            this.btnXoaHV.Text = "Xóa";
            this.btnXoaHV.UseVisualStyleBackColor = true;
            this.btnXoaHV.Click += new System.EventHandler(this.btnXoaHV_Click);
            // 
            // btnThemHV
            // 
            this.btnThemHV.Location = new System.Drawing.Point(25, 72);
            this.btnThemHV.Name = "btnThemHV";
            this.btnThemHV.Size = new System.Drawing.Size(128, 36);
            this.btnThemHV.TabIndex = 15;
            this.btnThemHV.Text = "Thêm";
            this.btnThemHV.UseVisualStyleBackColor = true;
            this.btnThemHV.Click += new System.EventHandler(this.btnThemHV_Click);
            // 
            // GioiTinh
            // 
            this.GioiTinh.DataPropertyName = "GioiTinh";
            this.GioiTinh.HeaderText = "Giới tính";
            this.GioiTinh.MinimumWidth = 6;
            this.GioiTinh.Name = "GioiTinh";
            this.GioiTinh.Width = 75;
            // 
            // NgaySinh
            // 
            this.NgaySinh.DataPropertyName = "NgaySinh";
            this.NgaySinh.HeaderText = "Ngày sinh";
            this.NgaySinh.MinimumWidth = 6;
            this.NgaySinh.Name = "NgaySinh";
            this.NgaySinh.Width = 125;
            // 
            // Email
            // 
            this.Email.DataPropertyName = "Email";
            this.Email.HeaderText = "Gmail";
            this.Email.MinimumWidth = 6;
            this.Email.Name = "Email";
            this.Email.Width = 175;
            // 
            // SoDienThoai
            // 
            this.SoDienThoai.DataPropertyName = "SoDienThoai";
            this.SoDienThoai.HeaderText = "Số điện thoại";
            this.SoDienThoai.MinimumWidth = 6;
            this.SoDienThoai.Name = "SoDienThoai";
            this.SoDienThoai.Width = 125;
            // 
            // DiaChi
            // 
            this.DiaChi.DataPropertyName = "DiaChi";
            this.DiaChi.HeaderText = "Địa chỉ";
            this.DiaChi.MinimumWidth = 6;
            this.DiaChi.Name = "DiaChi";
            this.DiaChi.Width = 200;
            // 
            // CBKhoa
            // 
            this.CBKhoa.FormattingEnabled = true;
            this.CBKhoa.Location = new System.Drawing.Point(120, 29);
            this.CBKhoa.Name = "CBKhoa";
            this.CBKhoa.Size = new System.Drawing.Size(171, 24);
            this.CBKhoa.TabIndex = 10;
            // 
            // txtTenLop
            // 
            this.txtTenLop.Location = new System.Drawing.Point(449, 28);
            this.txtTenLop.Name = "txtTenLop";
            this.txtTenLop.Size = new System.Drawing.Size(216, 22);
            this.txtTenLop.TabIndex = 9;
            this.txtTenLop.TextChanged += new System.EventHandler(this.txtTenLop_TextChanged);
            // 
            // HoTen
            // 
            this.HoTen.DataPropertyName = "HoTen";
            this.HoTen.HeaderText = "Họ và tên";
            this.HoTen.MinimumWidth = 6;
            this.HoTen.Name = "HoTen";
            this.HoTen.Width = 125;
            // 
            // udqlHocVienDataSet1
            // 
            this.udqlHocVienDataSet1.DataSetName = "UDQLHocVienDataSet";
            this.udqlHocVienDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.DGVDanhSachHV);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(3, 330);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1244, 467);
            this.panel1.TabIndex = 3;
            // 
            // DGVDanhSachHV
            // 
            this.DGVDanhSachHV.AllowUserToAddRows = false;
            this.DGVDanhSachHV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVDanhSachHV.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaSoHocVien,
            this.HoTen,
            this.GioiTinh,
            this.NgaySinh,
            this.Email,
            this.SoDienThoai,
            this.DiaChi});
            this.DGVDanhSachHV.Location = new System.Drawing.Point(6, 22);
            this.DGVDanhSachHV.Name = "DGVDanhSachHV";
            this.DGVDanhSachHV.RowHeadersVisible = false;
            this.DGVDanhSachHV.RowHeadersWidth = 51;
            this.DGVDanhSachHV.RowTemplate.Height = 24;
            this.DGVDanhSachHV.Size = new System.Drawing.Size(1235, 442);
            this.DGVDanhSachHV.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(251, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Danh sách học viên trong lớp học";
            // 
            // lblSL
            // 
            this.lblSL.AutoSize = true;
            this.lblSL.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSL.Location = new System.Drawing.Point(777, 32);
            this.lblSL.Name = "lblSL";
            this.lblSL.Size = new System.Drawing.Size(0, 18);
            this.lblSL.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(357, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 18);
            this.label4.TabIndex = 2;
            this.label4.Text = "Tên lớp:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(48, 35);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 18);
            this.label3.TabIndex = 1;
            this.label3.Text = "Khoa:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 1);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 18);
            this.label2.TabIndex = 0;
            this.label2.Text = "Thông tin lớp học";
            // 
            // pnDSHV
            // 
            this.pnDSHV.BackColor = System.Drawing.Color.White;
            this.pnDSHV.Controls.Add(this.btnExcel);
            this.pnDSHV.Controls.Add(this.btnRefesh);
            this.pnDSHV.Controls.Add(this.btnTimKiem);
            this.pnDSHV.Controls.Add(this.btnSuaHV);
            this.pnDSHV.Controls.Add(this.btnXoaHV);
            this.pnDSHV.Controls.Add(this.btnThemHV);
            this.pnDSHV.Controls.Add(this.CBKhoa);
            this.pnDSHV.Controls.Add(this.txtTenLop);
            this.pnDSHV.Controls.Add(this.lblSL);
            this.pnDSHV.Controls.Add(this.label4);
            this.pnDSHV.Controls.Add(this.label3);
            this.pnDSHV.Controls.Add(this.label2);
            this.pnDSHV.Location = new System.Drawing.Point(3, 3);
            this.pnDSHV.Name = "pnDSHV";
            this.pnDSHV.Size = new System.Drawing.Size(1244, 126);
            this.pnDSHV.TabIndex = 2;
            // 
            // btnRefesh
            // 
            this.btnRefesh.Location = new System.Drawing.Point(662, 72);
            this.btnRefesh.Name = "btnRefesh";
            this.btnRefesh.Size = new System.Drawing.Size(128, 36);
            this.btnRefesh.TabIndex = 20;
            this.btnRefesh.Text = "Làm mới";
            this.btnRefesh.UseVisualStyleBackColor = true;
            this.btnRefesh.Click += new System.EventHandler(this.btnRefesh_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.DGVDanhSachLop);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Location = new System.Drawing.Point(3, 135);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1244, 189);
            this.panel2.TabIndex = 4;
            // 
            // DGVDanhSachLop
            // 
            this.DGVDanhSachLop.AllowUserToAddRows = false;
            this.DGVDanhSachLop.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVDanhSachLop.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TenLopHoc,
            this.TenKhoa,
            this.MaKhoa});
            this.DGVDanhSachLop.Location = new System.Drawing.Point(6, 22);
            this.DGVDanhSachLop.Name = "DGVDanhSachLop";
            this.DGVDanhSachLop.RowHeadersVisible = false;
            this.DGVDanhSachLop.RowHeadersWidth = 51;
            this.DGVDanhSachLop.RowTemplate.Height = 24;
            this.DGVDanhSachLop.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGVDanhSachLop.Size = new System.Drawing.Size(1235, 164);
            this.DGVDanhSachLop.TabIndex = 21;
            this.DGVDanhSachLop.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVDanhSachLop_CellClick);
            // 
            // TenLopHoc
            // 
            this.TenLopHoc.DataPropertyName = "TenLopHoc";
            this.TenLopHoc.HeaderText = "Tên lớp học";
            this.TenLopHoc.MinimumWidth = 6;
            this.TenLopHoc.Name = "TenLopHoc";
            this.TenLopHoc.Width = 125;
            // 
            // TenKhoa
            // 
            this.TenKhoa.DataPropertyName = "TenKhoa";
            this.TenKhoa.HeaderText = "Tên khoa";
            this.TenKhoa.MinimumWidth = 6;
            this.TenKhoa.Name = "TenKhoa";
            this.TenKhoa.Width = 125;
            // 
            // MaKhoa
            // 
            this.MaKhoa.DataPropertyName = "MaKhoa";
            this.MaKhoa.HeaderText = "Mã khoa";
            this.MaKhoa.MinimumWidth = 6;
            this.MaKhoa.Name = "MaKhoa";
            this.MaKhoa.Width = 125;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(3, 1);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(141, 18);
            this.label6.TabIndex = 20;
            this.label6.Text = "Danh sách lớp học";
            // 
            // btnExcel
            // 
            this.btnExcel.Location = new System.Drawing.Point(805, 72);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(128, 36);
            this.btnExcel.TabIndex = 25;
            this.btnExcel.Text = "Xuất Excel";
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // DanhSachLopControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnDSHV);
            this.Name = "DanhSachLopControl";
            this.Size = new System.Drawing.Size(1250, 800);
            this.Load += new System.EventHandler(this.DanhSachLopControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.udqlHocVienDataSet1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVDanhSachHV)).EndInit();
            this.pnDSHV.ResumeLayout(false);
            this.pnDSHV.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVDanhSachLop)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridViewTextBoxColumn MaSoHocVien;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnSuaHV;
        private System.Windows.Forms.Button btnXoaHV;
        private System.Windows.Forms.Button btnThemHV;
        private System.Windows.Forms.DataGridViewTextBoxColumn GioiTinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgaySinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn Email;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoDienThoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn DiaChi;
        private System.Windows.Forms.ComboBox CBKhoa;
        private System.Windows.Forms.TextBox txtTenLop;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTen;
        private UDQLHocVienDataSet udqlHocVienDataSet1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView DGVDanhSachHV;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblSL;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel pnDSHV;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView DGVDanhSachLop;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenLopHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenKhoa;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaKhoa;
        private System.Windows.Forms.Button btnRefesh;
        private System.Windows.Forms.Button btnExcel;
    }
}
