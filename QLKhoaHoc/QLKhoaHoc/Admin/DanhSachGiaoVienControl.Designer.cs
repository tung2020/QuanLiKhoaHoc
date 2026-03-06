namespace QLKhoaHoc
{
    partial class DanhSachGiaoVienControl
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
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnLamSachGV = new System.Windows.Forms.Button();
            this.btnSuaHV = new System.Windows.Forms.Button();
            this.btnXoaHV = new System.Windows.Forms.Button();
            this.btnThemHV = new System.Windows.Forms.Button();
            this.txtSoDienThoaiGV = new System.Windows.Forms.TextBox();
            this.txtEmailGV = new System.Windows.Forms.TextBox();
            this.CBGioiTinhGV = new System.Windows.Forms.ComboBox();
            this.txtHoTenGV = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.udqlHocVienDataSet1 = new QLKhoaHoc.UDQLHocVienDataSet();
            this.label7 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.DGVDanhSachGV = new System.Windows.Forms.DataGridView();
            this.HoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GioiTinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoDienThoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ChuyenMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenLopHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenMonHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnDSHV = new System.Windows.Forms.Panel();
            this.CbChuyenMon = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnExcel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.udqlHocVienDataSet1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVDanhSachGV)).BeginInit();
            this.pnDSHV.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(684, 122);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(128, 36);
            this.btnTimKiem.TabIndex = 19;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // btnLamSachGV
            // 
            this.btnLamSachGV.Location = new System.Drawing.Point(532, 122);
            this.btnLamSachGV.Name = "btnLamSachGV";
            this.btnLamSachGV.Size = new System.Drawing.Size(128, 36);
            this.btnLamSachGV.TabIndex = 18;
            this.btnLamSachGV.Text = "Làm mới";
            this.btnLamSachGV.UseVisualStyleBackColor = true;
            this.btnLamSachGV.Click += new System.EventHandler(this.btnLamSachGV_Click);
            // 
            // btnSuaHV
            // 
            this.btnSuaHV.Location = new System.Drawing.Point(373, 122);
            this.btnSuaHV.Name = "btnSuaHV";
            this.btnSuaHV.Size = new System.Drawing.Size(128, 36);
            this.btnSuaHV.TabIndex = 17;
            this.btnSuaHV.Text = "Sửa";
            this.btnSuaHV.UseVisualStyleBackColor = true;
            this.btnSuaHV.Click += new System.EventHandler(this.btnSuaHV_Click);
            // 
            // btnXoaHV
            // 
            this.btnXoaHV.Location = new System.Drawing.Point(201, 122);
            this.btnXoaHV.Name = "btnXoaHV";
            this.btnXoaHV.Size = new System.Drawing.Size(128, 36);
            this.btnXoaHV.TabIndex = 16;
            this.btnXoaHV.Text = "Xóa";
            this.btnXoaHV.UseVisualStyleBackColor = true;
            this.btnXoaHV.Click += new System.EventHandler(this.btnXoaHV_Click);
            // 
            // btnThemHV
            // 
            this.btnThemHV.Location = new System.Drawing.Point(38, 122);
            this.btnThemHV.Name = "btnThemHV";
            this.btnThemHV.Size = new System.Drawing.Size(128, 36);
            this.btnThemHV.TabIndex = 15;
            this.btnThemHV.Text = "Thêm";
            this.btnThemHV.UseVisualStyleBackColor = true;
            this.btnThemHV.Click += new System.EventHandler(this.btnThemHV_Click);
            // 
            // txtSoDienThoaiGV
            // 
            this.txtSoDienThoaiGV.Location = new System.Drawing.Point(532, 69);
            this.txtSoDienThoaiGV.Name = "txtSoDienThoaiGV";
            this.txtSoDienThoaiGV.Size = new System.Drawing.Size(185, 22);
            this.txtSoDienThoaiGV.TabIndex = 13;
            // 
            // txtEmailGV
            // 
            this.txtEmailGV.Location = new System.Drawing.Point(478, 33);
            this.txtEmailGV.Name = "txtEmailGV";
            this.txtEmailGV.Size = new System.Drawing.Size(239, 22);
            this.txtEmailGV.TabIndex = 12;
            // 
            // CBGioiTinhGV
            // 
            this.CBGioiTinhGV.FormattingEnabled = true;
            this.CBGioiTinhGV.Location = new System.Drawing.Point(92, 69);
            this.CBGioiTinhGV.Name = "CBGioiTinhGV";
            this.CBGioiTinhGV.Size = new System.Drawing.Size(106, 24);
            this.CBGioiTinhGV.TabIndex = 10;
            // 
            // txtHoTenGV
            // 
            this.txtHoTenGV.Location = new System.Drawing.Point(96, 33);
            this.txtHoTenGV.Name = "txtHoTenGV";
            this.txtHoTenGV.Size = new System.Drawing.Size(258, 22);
            this.txtHoTenGV.TabIndex = 9;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(426, 37);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(46, 18);
            this.label9.TabIndex = 7;
            this.label9.Text = "Email:";
            // 
            // udqlHocVienDataSet1
            // 
            this.udqlHocVienDataSet1.DataSetName = "UDQLHocVienDataSet";
            this.udqlHocVienDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(429, 73);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 18);
            this.label7.TabIndex = 5;
            this.label7.Text = "Số điện thoại:";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.DGVDanhSachGV);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(3, 195);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1244, 602);
            this.panel1.TabIndex = 3;
            // 
            // DGVDanhSachGV
            // 
            this.DGVDanhSachGV.AllowUserToAddRows = false;
            this.DGVDanhSachGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVDanhSachGV.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.HoTen,
            this.GioiTinh,
            this.Email,
            this.SoDienThoai,
            this.ChuyenMon,
            this.TenLopHoc,
            this.TenMonHoc});
            this.DGVDanhSachGV.Location = new System.Drawing.Point(6, 22);
            this.DGVDanhSachGV.Name = "DGVDanhSachGV";
            this.DGVDanhSachGV.RowHeadersVisible = false;
            this.DGVDanhSachGV.RowHeadersWidth = 51;
            this.DGVDanhSachGV.RowTemplate.Height = 24;
            this.DGVDanhSachGV.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGVDanhSachGV.Size = new System.Drawing.Size(1235, 577);
            this.DGVDanhSachGV.TabIndex = 1;
            this.DGVDanhSachGV.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVDanhSachGV_CellClick);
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
            this.GioiTinh.Width = 125;
            // 
            // Email
            // 
            this.Email.DataPropertyName = "Email";
            this.Email.HeaderText = "Gmail";
            this.Email.MinimumWidth = 6;
            this.Email.Name = "Email";
            this.Email.Width = 125;
            // 
            // SoDienThoai
            // 
            this.SoDienThoai.DataPropertyName = "SoDienThoai";
            this.SoDienThoai.HeaderText = "Số điện thoại";
            this.SoDienThoai.MinimumWidth = 6;
            this.SoDienThoai.Name = "SoDienThoai";
            this.SoDienThoai.Width = 125;
            // 
            // ChuyenMon
            // 
            this.ChuyenMon.DataPropertyName = "ChuyenMon";
            this.ChuyenMon.HeaderText = "Chuyên môn";
            this.ChuyenMon.MinimumWidth = 6;
            this.ChuyenMon.Name = "ChuyenMon";
            this.ChuyenMon.Width = 125;
            // 
            // TenLopHoc
            // 
            this.TenLopHoc.DataPropertyName = "LopHoc";
            this.TenLopHoc.HeaderText = "Lớp";
            this.TenLopHoc.MinimumWidth = 6;
            this.TenLopHoc.Name = "TenLopHoc";
            this.TenLopHoc.Width = 125;
            // 
            // TenMonHoc
            // 
            this.TenMonHoc.DataPropertyName = "MonHoc";
            this.TenMonHoc.HeaderText = "Môn học";
            this.TenMonHoc.MinimumWidth = 6;
            this.TenMonHoc.Name = "TenMonHoc";
            this.TenMonHoc.Width = 125;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(156, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Danh sách giáo viên";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 37);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 18);
            this.label4.TabIndex = 2;
            this.label4.Text = "Họ và tên:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 1);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(149, 18);
            this.label2.TabIndex = 0;
            this.label2.Text = "Thông tin giáo viên";
            // 
            // pnDSHV
            // 
            this.pnDSHV.BackColor = System.Drawing.Color.White;
            this.pnDSHV.Controls.Add(this.btnExcel);
            this.pnDSHV.Controls.Add(this.CbChuyenMon);
            this.pnDSHV.Controls.Add(this.label3);
            this.pnDSHV.Controls.Add(this.btnTimKiem);
            this.pnDSHV.Controls.Add(this.btnLamSachGV);
            this.pnDSHV.Controls.Add(this.btnSuaHV);
            this.pnDSHV.Controls.Add(this.btnXoaHV);
            this.pnDSHV.Controls.Add(this.btnThemHV);
            this.pnDSHV.Controls.Add(this.txtSoDienThoaiGV);
            this.pnDSHV.Controls.Add(this.txtEmailGV);
            this.pnDSHV.Controls.Add(this.CBGioiTinhGV);
            this.pnDSHV.Controls.Add(this.txtHoTenGV);
            this.pnDSHV.Controls.Add(this.label9);
            this.pnDSHV.Controls.Add(this.label7);
            this.pnDSHV.Controls.Add(this.label5);
            this.pnDSHV.Controls.Add(this.label4);
            this.pnDSHV.Controls.Add(this.label2);
            this.pnDSHV.Location = new System.Drawing.Point(3, 3);
            this.pnDSHV.Name = "pnDSHV";
            this.pnDSHV.Size = new System.Drawing.Size(1244, 186);
            this.pnDSHV.TabIndex = 2;
            // 
            // CbChuyenMon
            // 
            this.CbChuyenMon.FormattingEnabled = true;
            this.CbChuyenMon.Location = new System.Drawing.Point(848, 33);
            this.CbChuyenMon.Name = "CbChuyenMon";
            this.CbChuyenMon.Size = new System.Drawing.Size(121, 24);
            this.CbChuyenMon.TabIndex = 23;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(746, 37);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(96, 18);
            this.label3.TabIndex = 21;
            this.label3.Text = "Chuyên môn:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 75);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 18);
            this.label5.TabIndex = 3;
            this.label5.Text = "Giới tính:";
            // 
            // btnExcel
            // 
            this.btnExcel.Location = new System.Drawing.Point(832, 122);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(128, 36);
            this.btnExcel.TabIndex = 24;
            this.btnExcel.Text = "Xuất Excel";
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // DanhSachGiaoVienControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnDSHV);
            this.Name = "DanhSachGiaoVienControl";
            this.Size = new System.Drawing.Size(1250, 800);
            this.Load += new System.EventHandler(this.DanhSachGiaoVienControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.udqlHocVienDataSet1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVDanhSachGV)).EndInit();
            this.pnDSHV.ResumeLayout(false);
            this.pnDSHV.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnLamSachGV;
        private System.Windows.Forms.Button btnSuaHV;
        private System.Windows.Forms.Button btnXoaHV;
        private System.Windows.Forms.Button btnThemHV;
        private System.Windows.Forms.TextBox txtSoDienThoaiGV;
        private System.Windows.Forms.TextBox txtEmailGV;
        private System.Windows.Forms.ComboBox CBGioiTinhGV;
        private System.Windows.Forms.TextBox txtHoTenGV;
        private System.Windows.Forms.Label label9;
        private UDQLHocVienDataSet udqlHocVienDataSet1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView DGVDanhSachGV;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel pnDSHV;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn GioiTinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn Email;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoDienThoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn ChuyenMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenLopHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenMonHoc;
        private System.Windows.Forms.ComboBox CbChuyenMon;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnExcel;
    }
}
