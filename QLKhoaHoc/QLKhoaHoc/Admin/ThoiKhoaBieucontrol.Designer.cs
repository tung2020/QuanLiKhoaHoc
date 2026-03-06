namespace QLKhoaHoc
{
    partial class ThoiKhoaBieucontrol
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
            this.DGVDanhSachTKB = new System.Windows.Forms.DataGridView();
            this.TenLopHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenMonHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgayHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GioBatDau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GioKetThuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenPhongHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LaBuoiDayBu = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.label10 = new System.Windows.Forms.Label();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnLamSachHV = new System.Windows.Forms.Button();
            this.btnThemTKB = new System.Windows.Forms.Button();
            this.udqlHocVienDataSet1 = new QLKhoaHoc.UDQLHocVienDataSet();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnDSHV = new System.Windows.Forms.Panel();
            this.CBPhong = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.btnExcel = new System.Windows.Forms.Button();
            this.CBTenGV = new System.Windows.Forms.ComboBox();
            this.CkDayBu = new System.Windows.Forms.CheckBox();
            this.label8 = new System.Windows.Forms.Label();
            this.DTPGioKT = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.DTPGioBD = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.CBMon = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.DTPNgayHoc = new System.Windows.Forms.DateTimePicker();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.CBmalop = new System.Windows.Forms.ComboBox();
            this.CBTenLop = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DGVDanhSachTKB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udqlHocVienDataSet1)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnDSHV.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // DGVDanhSachTKB
            // 
            this.DGVDanhSachTKB.AllowUserToAddRows = false;
            this.DGVDanhSachTKB.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVDanhSachTKB.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TenLopHoc,
            this.TenMonHoc,
            this.HoTen,
            this.NgayHoc,
            this.GioBatDau,
            this.GioKetThuc,
            this.TenPhongHoc,
            this.LaBuoiDayBu});
            this.DGVDanhSachTKB.Location = new System.Drawing.Point(6, 22);
            this.DGVDanhSachTKB.Name = "DGVDanhSachTKB";
            this.DGVDanhSachTKB.RowHeadersVisible = false;
            this.DGVDanhSachTKB.RowHeadersWidth = 51;
            this.DGVDanhSachTKB.RowTemplate.Height = 24;
            this.DGVDanhSachTKB.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGVDanhSachTKB.Size = new System.Drawing.Size(1235, 597);
            this.DGVDanhSachTKB.TabIndex = 1;
            this.DGVDanhSachTKB.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVDanhSachTKB_CellClick);
            // 
            // TenLopHoc
            // 
            this.TenLopHoc.DataPropertyName = "TenLopHoc";
            this.TenLopHoc.HeaderText = "Lớp";
            this.TenLopHoc.MinimumWidth = 6;
            this.TenLopHoc.Name = "TenLopHoc";
            this.TenLopHoc.Width = 125;
            // 
            // TenMonHoc
            // 
            this.TenMonHoc.DataPropertyName = "TenMonHoc";
            this.TenMonHoc.HeaderText = "Môn học";
            this.TenMonHoc.MinimumWidth = 6;
            this.TenMonHoc.Name = "TenMonHoc";
            this.TenMonHoc.Width = 125;
            // 
            // HoTen
            // 
            this.HoTen.DataPropertyName = "HoTen";
            this.HoTen.HeaderText = "Giáo viên";
            this.HoTen.MinimumWidth = 6;
            this.HoTen.Name = "HoTen";
            this.HoTen.Width = 125;
            // 
            // NgayHoc
            // 
            this.NgayHoc.DataPropertyName = "NgayHoc";
            this.NgayHoc.HeaderText = "Ngày";
            this.NgayHoc.MinimumWidth = 6;
            this.NgayHoc.Name = "NgayHoc";
            this.NgayHoc.Width = 125;
            // 
            // GioBatDau
            // 
            this.GioBatDau.DataPropertyName = "GioBatDau";
            this.GioBatDau.HeaderText = "Bắt đầu";
            this.GioBatDau.MinimumWidth = 6;
            this.GioBatDau.Name = "GioBatDau";
            this.GioBatDau.Width = 125;
            // 
            // GioKetThuc
            // 
            this.GioKetThuc.DataPropertyName = "GioKetThuc";
            this.GioKetThuc.HeaderText = "Kết thúc";
            this.GioKetThuc.MinimumWidth = 6;
            this.GioKetThuc.Name = "GioKetThuc";
            this.GioKetThuc.Width = 125;
            // 
            // TenPhongHoc
            // 
            this.TenPhongHoc.DataPropertyName = "TenPhongHoc";
            this.TenPhongHoc.HeaderText = "Phòng";
            this.TenPhongHoc.MinimumWidth = 6;
            this.TenPhongHoc.Name = "TenPhongHoc";
            this.TenPhongHoc.Width = 75;
            // 
            // LaBuoiDayBu
            // 
            this.LaBuoiDayBu.DataPropertyName = "LaBuoiDayBu";
            this.LaBuoiDayBu.HeaderText = "Buổi bù";
            this.LaBuoiDayBu.MinimumWidth = 6;
            this.LaBuoiDayBu.Name = "LaBuoiDayBu";
            this.LaBuoiDayBu.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.LaBuoiDayBu.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.LaBuoiDayBu.Width = 125;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(10, 28);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(36, 18);
            this.label10.TabIndex = 20;
            this.label10.Text = "Lớp:";
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(391, 16);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(128, 36);
            this.btnTimKiem.TabIndex = 19;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // btnLamSachHV
            // 
            this.btnLamSachHV.Location = new System.Drawing.Point(398, 101);
            this.btnLamSachHV.Name = "btnLamSachHV";
            this.btnLamSachHV.Size = new System.Drawing.Size(128, 36);
            this.btnLamSachHV.TabIndex = 18;
            this.btnLamSachHV.Text = "Làm mới";
            this.btnLamSachHV.UseVisualStyleBackColor = true;
            this.btnLamSachHV.Click += new System.EventHandler(this.btnLamSachHV_Click);
            // 
            // btnThemTKB
            // 
            this.btnThemTKB.Location = new System.Drawing.Point(3, 101);
            this.btnThemTKB.Name = "btnThemTKB";
            this.btnThemTKB.Size = new System.Drawing.Size(128, 36);
            this.btnThemTKB.TabIndex = 15;
            this.btnThemTKB.Text = "Thêm";
            this.btnThemTKB.UseVisualStyleBackColor = true;
            this.btnThemTKB.Click += new System.EventHandler(this.btnThemTKB_Click);
            // 
            // udqlHocVienDataSet1
            // 
            this.udqlHocVienDataSet1.DataSetName = "UDQLHocVienDataSet";
            this.udqlHocVienDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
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
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(170, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Danh sách đăng ký thi";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.DGVDanhSachTKB);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(3, 172);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1244, 621);
            this.panel1.TabIndex = 5;
            // 
            // pnDSHV
            // 
            this.pnDSHV.BackColor = System.Drawing.Color.White;
            this.pnDSHV.Controls.Add(this.CBPhong);
            this.pnDSHV.Controls.Add(this.label9);
            this.pnDSHV.Controls.Add(this.btnExcel);
            this.pnDSHV.Controls.Add(this.CBTenGV);
            this.pnDSHV.Controls.Add(this.CkDayBu);
            this.pnDSHV.Controls.Add(this.label8);
            this.pnDSHV.Controls.Add(this.DTPGioKT);
            this.pnDSHV.Controls.Add(this.label7);
            this.pnDSHV.Controls.Add(this.DTPGioBD);
            this.pnDSHV.Controls.Add(this.label5);
            this.pnDSHV.Controls.Add(this.CBMon);
            this.pnDSHV.Controls.Add(this.label3);
            this.pnDSHV.Controls.Add(this.DTPNgayHoc);
            this.pnDSHV.Controls.Add(this.btnXoa);
            this.pnDSHV.Controls.Add(this.btnSua);
            this.pnDSHV.Controls.Add(this.groupBox1);
            this.pnDSHV.Controls.Add(this.label6);
            this.pnDSHV.Controls.Add(this.btnLamSachHV);
            this.pnDSHV.Controls.Add(this.btnThemTKB);
            this.pnDSHV.Controls.Add(this.label4);
            this.pnDSHV.Controls.Add(this.label2);
            this.pnDSHV.Location = new System.Drawing.Point(3, 4);
            this.pnDSHV.Name = "pnDSHV";
            this.pnDSHV.Size = new System.Drawing.Size(1244, 164);
            this.pnDSHV.TabIndex = 4;
            // 
            // CBPhong
            // 
            this.CBPhong.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBPhong.FormattingEnabled = true;
            this.CBPhong.Location = new System.Drawing.Point(982, 116);
            this.CBPhong.Name = "CBPhong";
            this.CBPhong.Size = new System.Drawing.Size(180, 26);
            this.CBPhong.TabIndex = 35;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(884, 119);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(81, 18);
            this.label9.TabIndex = 35;
            this.label9.Text = "Phòng học:";
            // 
            // btnExcel
            // 
            this.btnExcel.Location = new System.Drawing.Point(530, 101);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(128, 36);
            this.btnExcel.TabIndex = 34;
            this.btnExcel.Text = "Xuất Excel";
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // CBTenGV
            // 
            this.CBTenGV.FormattingEnabled = true;
            this.CBTenGV.Location = new System.Drawing.Point(625, 57);
            this.CBTenGV.Name = "CBTenGV";
            this.CBTenGV.Size = new System.Drawing.Size(236, 24);
            this.CBTenGV.TabIndex = 33;
            // 
            // CkDayBu
            // 
            this.CkDayBu.AutoSize = true;
            this.CkDayBu.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CkDayBu.Location = new System.Drawing.Point(982, 92);
            this.CkDayBu.Name = "CkDayBu";
            this.CkDayBu.Size = new System.Drawing.Size(228, 22);
            this.CkDayBu.TabIndex = 32;
            this.CkDayBu.Text = "(đánh dấu nếu là buổi học bù)";
            this.CkDayBu.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(884, 92);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(89, 18);
            this.label8.TabIndex = 31;
            this.label8.Text = "Buổi học bù:";
            // 
            // DTPGioKT
            // 
            this.DTPGioKT.CalendarFont = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DTPGioKT.CustomFormat = "";
            this.DTPGioKT.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.DTPGioKT.Location = new System.Drawing.Point(1006, 59);
            this.DTPGioKT.Name = "DTPGioKT";
            this.DTPGioKT.ShowUpDown = true;
            this.DTPGioKT.Size = new System.Drawing.Size(156, 22);
            this.DTPGioKT.TabIndex = 30;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(884, 62);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(116, 18);
            this.label7.TabIndex = 29;
            this.label7.Text = "Bắt đầu vào lúc:";
            // 
            // DTPGioBD
            // 
            this.DTPGioBD.CalendarFont = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DTPGioBD.CustomFormat = "";
            this.DTPGioBD.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.DTPGioBD.Location = new System.Drawing.Point(1006, 22);
            this.DTPGioBD.Name = "DTPGioBD";
            this.DTPGioBD.ShowUpDown = true;
            this.DTPGioBD.Size = new System.Drawing.Size(156, 22);
            this.DTPGioBD.TabIndex = 28;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(884, 25);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(116, 18);
            this.label5.TabIndex = 27;
            this.label5.Text = "Bắt đầu vào lúc:";
            // 
            // CBMon
            // 
            this.CBMon.FormattingEnabled = true;
            this.CBMon.Location = new System.Drawing.Point(625, 19);
            this.CBMon.Name = "CBMon";
            this.CBMon.Size = new System.Drawing.Size(236, 24);
            this.CBMon.TabIndex = 26;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(541, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 18);
            this.label3.TabIndex = 25;
            this.label3.Text = "Môn học:";
            // 
            // DTPNgayHoc
            // 
            this.DTPNgayHoc.CustomFormat = "";
            this.DTPNgayHoc.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DTPNgayHoc.Location = new System.Drawing.Point(769, 104);
            this.DTPNgayHoc.Name = "DTPNgayHoc";
            this.DTPNgayHoc.Size = new System.Drawing.Size(105, 22);
            this.DTPNgayHoc.TabIndex = 19;
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(135, 101);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(128, 36);
            this.btnXoa.TabIndex = 24;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(267, 101);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(128, 36);
            this.btnSua.TabIndex = 23;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.CBmalop);
            this.groupBox1.Controls.Add(this.btnTimKiem);
            this.groupBox1.Controls.Add(this.CBTenLop);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Location = new System.Drawing.Point(10, 19);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(525, 61);
            this.groupBox1.TabIndex = 22;
            this.groupBox1.TabStop = false;
            // 
            // CBmalop
            // 
            this.CBmalop.FormattingEnabled = true;
            this.CBmalop.Location = new System.Drawing.Point(286, 21);
            this.CBmalop.Name = "CBmalop";
            this.CBmalop.Size = new System.Drawing.Size(55, 24);
            this.CBmalop.TabIndex = 34;
            // 
            // CBTenLop
            // 
            this.CBTenLop.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBTenLop.FormattingEnabled = true;
            this.CBTenLop.Location = new System.Drawing.Point(52, 21);
            this.CBTenLop.Name = "CBTenLop";
            this.CBTenLop.Size = new System.Drawing.Size(228, 26);
            this.CBTenLop.TabIndex = 21;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(686, 107);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(75, 18);
            this.label6.TabIndex = 15;
            this.label6.Text = "Ngày học:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(541, 63);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(72, 18);
            this.label4.TabIndex = 13;
            this.label4.Text = "Giáo viên:";
            // 
            // ThoiKhoaBieucontrol
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnDSHV);
            this.Name = "ThoiKhoaBieucontrol";
            this.Size = new System.Drawing.Size(1250, 800);
            this.Load += new System.EventHandler(this.ThoiKhoaBieucontrol_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGVDanhSachTKB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udqlHocVienDataSet1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnDSHV.ResumeLayout(false);
            this.pnDSHV.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView DGVDanhSachTKB;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnLamSachHV;
        private System.Windows.Forms.Button btnThemTKB;
        private UDQLHocVienDataSet udqlHocVienDataSet1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnDSHV;
        private System.Windows.Forms.ComboBox CBTenLop;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.ComboBox CBMon;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker DTPNgayHoc;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker DTPGioKT;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker DTPGioBD;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.CheckBox CkDayBu;
        private System.Windows.Forms.ComboBox CBTenGV;
        private System.Windows.Forms.ComboBox CBmalop;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox CBPhong;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenLopHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenMonHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn GioBatDau;
        private System.Windows.Forms.DataGridViewTextBoxColumn GioKetThuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenPhongHoc;
        private System.Windows.Forms.DataGridViewCheckBoxColumn LaBuoiDayBu;
    }
}
