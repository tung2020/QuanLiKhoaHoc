namespace QLKhoaHoc
{
    partial class DanhSachHocVienform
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
            this.pnDSHV = new System.Windows.Forms.Panel();
            this.btnExcel = new System.Windows.Forms.Button();
            this.CBTenLop = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnLamSachHV = new System.Windows.Forms.Button();
            this.btnSuaHV = new System.Windows.Forms.Button();
            this.btnXoaHV = new System.Windows.Forms.Button();
            this.btnThemHV = new System.Windows.Forms.Button();
            this.txtDiaChiHV = new System.Windows.Forms.TextBox();
            this.txtSoDienThoaiHV = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.DTPNgaySinhHV = new System.Windows.Forms.DateTimePicker();
            this.CBGioiTinhHV = new System.Windows.Forms.ComboBox();
            this.txtHoTenHV = new System.Windows.Forms.TextBox();
            this.txtMaSoHV = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.DGVDanhSachHV = new System.Windows.Forms.DataGridView();
            this.MaSoHocVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GioiTinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgaySinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoDienThoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DiaChi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenLopHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.udqlHocVienDataSet1 = new QLKhoaHoc.UDQLHocVienDataSet();
            this.pnDSHV.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVDanhSachHV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udqlHocVienDataSet1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnDSHV
            // 
            this.pnDSHV.BackColor = System.Drawing.Color.White;
            this.pnDSHV.Controls.Add(this.btnExcel);
            this.pnDSHV.Controls.Add(this.CBTenLop);
            this.pnDSHV.Controls.Add(this.label10);
            this.pnDSHV.Controls.Add(this.btnTimKiem);
            this.pnDSHV.Controls.Add(this.btnLamSachHV);
            this.pnDSHV.Controls.Add(this.btnSuaHV);
            this.pnDSHV.Controls.Add(this.btnXoaHV);
            this.pnDSHV.Controls.Add(this.btnThemHV);
            this.pnDSHV.Controls.Add(this.txtDiaChiHV);
            this.pnDSHV.Controls.Add(this.txtSoDienThoaiHV);
            this.pnDSHV.Controls.Add(this.txtEmail);
            this.pnDSHV.Controls.Add(this.DTPNgaySinhHV);
            this.pnDSHV.Controls.Add(this.CBGioiTinhHV);
            this.pnDSHV.Controls.Add(this.txtHoTenHV);
            this.pnDSHV.Controls.Add(this.txtMaSoHV);
            this.pnDSHV.Controls.Add(this.label9);
            this.pnDSHV.Controls.Add(this.label8);
            this.pnDSHV.Controls.Add(this.label7);
            this.pnDSHV.Controls.Add(this.label6);
            this.pnDSHV.Controls.Add(this.label5);
            this.pnDSHV.Controls.Add(this.label4);
            this.pnDSHV.Controls.Add(this.label3);
            this.pnDSHV.Controls.Add(this.label2);
            this.pnDSHV.Location = new System.Drawing.Point(3, 3);
            this.pnDSHV.Name = "pnDSHV";
            this.pnDSHV.Size = new System.Drawing.Size(1244, 217);
            this.pnDSHV.TabIndex = 0;
            // 
            // btnExcel
            // 
            this.btnExcel.Location = new System.Drawing.Point(841, 166);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(128, 36);
            this.btnExcel.TabIndex = 22;
            this.btnExcel.Text = "Xuất Excel";
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // CBTenLop
            // 
            this.CBTenLop.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBTenLop.FormattingEnabled = true;
            this.CBTenLop.Location = new System.Drawing.Point(800, 110);
            this.CBTenLop.Name = "CBTenLop";
            this.CBTenLop.Size = new System.Drawing.Size(228, 26);
            this.CBTenLop.TabIndex = 21;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(758, 113);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(36, 18);
            this.label10.TabIndex = 20;
            this.label10.Text = "Lớp:";
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(684, 166);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(128, 36);
            this.btnTimKiem.TabIndex = 19;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // btnLamSachHV
            // 
            this.btnLamSachHV.Location = new System.Drawing.Point(532, 166);
            this.btnLamSachHV.Name = "btnLamSachHV";
            this.btnLamSachHV.Size = new System.Drawing.Size(128, 36);
            this.btnLamSachHV.TabIndex = 18;
            this.btnLamSachHV.Text = "Làm mới";
            this.btnLamSachHV.UseVisualStyleBackColor = true;
            this.btnLamSachHV.Click += new System.EventHandler(this.btnLamSachHV_Click);
            // 
            // btnSuaHV
            // 
            this.btnSuaHV.Location = new System.Drawing.Point(373, 166);
            this.btnSuaHV.Name = "btnSuaHV";
            this.btnSuaHV.Size = new System.Drawing.Size(128, 36);
            this.btnSuaHV.TabIndex = 17;
            this.btnSuaHV.Text = "Sửa";
            this.btnSuaHV.UseVisualStyleBackColor = true;
            this.btnSuaHV.Click += new System.EventHandler(this.btnSuaHV_Click);
            // 
            // btnXoaHV
            // 
            this.btnXoaHV.Location = new System.Drawing.Point(201, 166);
            this.btnXoaHV.Name = "btnXoaHV";
            this.btnXoaHV.Size = new System.Drawing.Size(128, 36);
            this.btnXoaHV.TabIndex = 16;
            this.btnXoaHV.Text = "Xóa";
            this.btnXoaHV.UseVisualStyleBackColor = true;
            this.btnXoaHV.Click += new System.EventHandler(this.btnXoaHV_Click);
            // 
            // btnThemHV
            // 
            this.btnThemHV.Location = new System.Drawing.Point(38, 166);
            this.btnThemHV.Name = "btnThemHV";
            this.btnThemHV.Size = new System.Drawing.Size(128, 36);
            this.btnThemHV.TabIndex = 15;
            this.btnThemHV.Text = "Thêm";
            this.btnThemHV.UseVisualStyleBackColor = true;
            this.btnThemHV.Click += new System.EventHandler(this.btnThemHV_Click);
            // 
            // txtDiaChiHV
            // 
            this.txtDiaChiHV.Location = new System.Drawing.Point(819, 71);
            this.txtDiaChiHV.Name = "txtDiaChiHV";
            this.txtDiaChiHV.Size = new System.Drawing.Size(349, 22);
            this.txtDiaChiHV.TabIndex = 14;
            // 
            // txtSoDienThoaiHV
            // 
            this.txtSoDienThoaiHV.Location = new System.Drawing.Point(861, 29);
            this.txtSoDienThoaiHV.Name = "txtSoDienThoaiHV";
            this.txtSoDienThoaiHV.Size = new System.Drawing.Size(307, 22);
            this.txtSoDienThoaiHV.TabIndex = 13;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(507, 110);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(239, 22);
            this.txtEmail.TabIndex = 12;
            // 
            // DTPNgaySinhHV
            // 
            this.DTPNgaySinhHV.CustomFormat = "";
            this.DTPNgaySinhHV.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DTPNgaySinhHV.Location = new System.Drawing.Point(532, 72);
            this.DTPNgaySinhHV.Name = "DTPNgaySinhHV";
            this.DTPNgaySinhHV.Size = new System.Drawing.Size(156, 22);
            this.DTPNgaySinhHV.TabIndex = 11;
            // 
            // CBGioiTinhHV
            // 
            this.CBGioiTinhHV.FormattingEnabled = true;
            this.CBGioiTinhHV.Location = new System.Drawing.Point(529, 28);
            this.CBGioiTinhHV.Name = "CBGioiTinhHV";
            this.CBGioiTinhHV.Size = new System.Drawing.Size(159, 24);
            this.CBGioiTinhHV.TabIndex = 10;
            // 
            // txtHoTenHV
            // 
            this.txtHoTenHV.Location = new System.Drawing.Point(96, 73);
            this.txtHoTenHV.Name = "txtHoTenHV";
            this.txtHoTenHV.Size = new System.Drawing.Size(258, 22);
            this.txtHoTenHV.TabIndex = 9;
            // 
            // txtMaSoHV
            // 
            this.txtMaSoHV.Location = new System.Drawing.Point(139, 32);
            this.txtMaSoHV.Name = "txtMaSoHV";
            this.txtMaSoHV.Size = new System.Drawing.Size(215, 22);
            this.txtMaSoHV.TabIndex = 8;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(455, 114);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(46, 18);
            this.label9.TabIndex = 7;
            this.label9.Text = "Email:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(758, 75);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(55, 18);
            this.label8.TabIndex = 6;
            this.label8.Text = "Địa chỉ:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(758, 33);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 18);
            this.label7.TabIndex = 5;
            this.label7.Text = "Số điện thoại:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(449, 75);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(77, 18);
            this.label6.TabIndex = 4;
            this.label6.Text = "Ngày sinh:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(449, 34);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 18);
            this.label5.TabIndex = 3;
            this.label5.Text = "Giới tính:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 77);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 18);
            this.label4.TabIndex = 2;
            this.label4.Text = "Họ và tên:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 36);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(112, 18);
            this.label3.TabIndex = 1;
            this.label3.Text = "Mã số học viên:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 1);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(143, 18);
            this.label2.TabIndex = 0;
            this.label2.Text = "Thông tin học viên";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.DGVDanhSachHV);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(3, 223);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1244, 571);
            this.panel1.TabIndex = 1;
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
            this.DiaChi,
            this.TenLopHoc});
            this.DGVDanhSachHV.Location = new System.Drawing.Point(6, 22);
            this.DGVDanhSachHV.Name = "DGVDanhSachHV";
            this.DGVDanhSachHV.RowHeadersVisible = false;
            this.DGVDanhSachHV.RowHeadersWidth = 51;
            this.DGVDanhSachHV.RowTemplate.Height = 24;
            this.DGVDanhSachHV.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGVDanhSachHV.Size = new System.Drawing.Size(1235, 542);
            this.DGVDanhSachHV.TabIndex = 1;
            this.DGVDanhSachHV.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVDanhSachHV_CellClick);
            // 
            // MaSoHocVien
            // 
            this.MaSoHocVien.DataPropertyName = "MaSoHocVien";
            this.MaSoHocVien.HeaderText = "Mã số học viên";
            this.MaSoHocVien.MinimumWidth = 6;
            this.MaSoHocVien.Name = "MaSoHocVien";
            this.MaSoHocVien.Width = 115;
            // 
            // HoTen
            // 
            this.HoTen.DataPropertyName = "HoTen";
            this.HoTen.HeaderText = "Họ và tên";
            this.HoTen.MinimumWidth = 6;
            this.HoTen.Name = "HoTen";
            this.HoTen.Width = 125;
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
            this.DiaChi.Width = 150;
            // 
            // TenLopHoc
            // 
            this.TenLopHoc.DataPropertyName = "TenLopHoc";
            this.TenLopHoc.HeaderText = "Lớp";
            this.TenLopHoc.MinimumWidth = 6;
            this.TenLopHoc.Name = "TenLopHoc";
            this.TenLopHoc.Width = 125;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(150, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Danh sách học viên";
            // 
            // udqlHocVienDataSet1
            // 
            this.udqlHocVienDataSet1.DataSetName = "UDQLHocVienDataSet";
            this.udqlHocVienDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // DanhSachHocVienform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnDSHV);
            this.Name = "DanhSachHocVienform";
            this.Size = new System.Drawing.Size(1250, 800);
            this.Load += new System.EventHandler(this.DanhSachHocVienform_Load);
            this.pnDSHV.ResumeLayout(false);
            this.pnDSHV.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVDanhSachHV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udqlHocVienDataSet1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnDSHV;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView DGVDanhSachHV;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtHoTenHV;
        private System.Windows.Forms.TextBox txtMaSoHV;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.DateTimePicker DTPNgaySinhHV;
        private System.Windows.Forms.ComboBox CBGioiTinhHV;
        private System.Windows.Forms.TextBox txtDiaChiHV;
        private System.Windows.Forms.TextBox txtSoDienThoaiHV;
        private UDQLHocVienDataSet udqlHocVienDataSet1;
        private System.Windows.Forms.Button btnLamSachHV;
        private System.Windows.Forms.Button btnSuaHV;
        private System.Windows.Forms.Button btnXoaHV;
        private System.Windows.Forms.Button btnThemHV;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.ComboBox CBTenLop;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaSoHocVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn GioiTinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgaySinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn Email;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoDienThoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn DiaChi;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenLopHoc;
        private System.Windows.Forms.Button btnExcel;
    }
}
