namespace QLKhoaHoc
{
    partial class DangKyThiControl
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
            this.label10 = new System.Windows.Forms.Label();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnLamSachHV = new System.Windows.Forms.Button();
            this.btnThemHV = new System.Windows.Forms.Button();
            this.udqlHocVienDataSet1 = new QLKhoaHoc.UDQLHocVienDataSet();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.DGVDanhSachDKT = new System.Windows.Forms.DataGridView();
            this.MaSoHocVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenLopHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgayThi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnDSHV = new System.Windows.Forms.Panel();
            this.CBTenLop = new System.Windows.Forms.ComboBox();
            this.btnExcel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.udqlHocVienDataSet1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVDanhSachDKT)).BeginInit();
            this.pnDSHV.SuspendLayout();
            this.SuspendLayout();
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(6, 34);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(36, 18);
            this.label10.TabIndex = 20;
            this.label10.Text = "Lớp:";
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(291, 19);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(128, 36);
            this.btnTimKiem.TabIndex = 19;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // btnLamSachHV
            // 
            this.btnLamSachHV.Location = new System.Drawing.Point(584, 19);
            this.btnLamSachHV.Name = "btnLamSachHV";
            this.btnLamSachHV.Size = new System.Drawing.Size(128, 36);
            this.btnLamSachHV.TabIndex = 18;
            this.btnLamSachHV.Text = "Làm mới";
            this.btnLamSachHV.UseVisualStyleBackColor = true;
            this.btnLamSachHV.Click += new System.EventHandler(this.btnLamSachHV_Click);
            // 
            // btnThemHV
            // 
            this.btnThemHV.Location = new System.Drawing.Point(437, 19);
            this.btnThemHV.Name = "btnThemHV";
            this.btnThemHV.Size = new System.Drawing.Size(128, 36);
            this.btnThemHV.TabIndex = 15;
            this.btnThemHV.Text = "Tùy chỉnh";
            this.btnThemHV.UseVisualStyleBackColor = true;
            this.btnThemHV.Click += new System.EventHandler(this.btnThemHV_Click);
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
            this.panel1.Controls.Add(this.DGVDanhSachDKT);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(3, 101);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1244, 694);
            this.panel1.TabIndex = 3;
            // 
            // DGVDanhSachDKT
            // 
            this.DGVDanhSachDKT.AllowUserToAddRows = false;
            this.DGVDanhSachDKT.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVDanhSachDKT.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaSoHocVien,
            this.HoTen,
            this.TenLopHoc,
            this.NgayThi});
            this.DGVDanhSachDKT.Location = new System.Drawing.Point(6, 22);
            this.DGVDanhSachDKT.Name = "DGVDanhSachDKT";
            this.DGVDanhSachDKT.RowHeadersVisible = false;
            this.DGVDanhSachDKT.RowHeadersWidth = 51;
            this.DGVDanhSachDKT.RowTemplate.Height = 24;
            this.DGVDanhSachDKT.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGVDanhSachDKT.Size = new System.Drawing.Size(1235, 669);
            this.DGVDanhSachDKT.TabIndex = 1;
            this.DGVDanhSachDKT.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVDanhSachDKT_CellClick);
            // 
            // MaSoHocVien
            // 
            this.MaSoHocVien.DataPropertyName = "MaSoHocVien";
            this.MaSoHocVien.HeaderText = "Mã số";
            this.MaSoHocVien.MinimumWidth = 6;
            this.MaSoHocVien.Name = "MaSoHocVien";
            this.MaSoHocVien.Width = 125;
            // 
            // HoTen
            // 
            this.HoTen.DataPropertyName = "HoTen";
            this.HoTen.HeaderText = "Họ và tên";
            this.HoTen.MinimumWidth = 6;
            this.HoTen.Name = "HoTen";
            this.HoTen.Width = 125;
            // 
            // TenLopHoc
            // 
            this.TenLopHoc.DataPropertyName = "TenLopHoc";
            this.TenLopHoc.HeaderText = "Tên lớp học";
            this.TenLopHoc.MinimumWidth = 6;
            this.TenLopHoc.Name = "TenLopHoc";
            this.TenLopHoc.Width = 125;
            // 
            // NgayThi
            // 
            this.NgayThi.DataPropertyName = "NgayThi";
            this.NgayThi.HeaderText = "Ngày thi";
            this.NgayThi.MinimumWidth = 6;
            this.NgayThi.Name = "NgayThi";
            this.NgayThi.Width = 125;
            // 
            // pnDSHV
            // 
            this.pnDSHV.BackColor = System.Drawing.Color.White;
            this.pnDSHV.Controls.Add(this.btnExcel);
            this.pnDSHV.Controls.Add(this.CBTenLop);
            this.pnDSHV.Controls.Add(this.label10);
            this.pnDSHV.Controls.Add(this.btnTimKiem);
            this.pnDSHV.Controls.Add(this.btnLamSachHV);
            this.pnDSHV.Controls.Add(this.btnThemHV);
            this.pnDSHV.Controls.Add(this.label2);
            this.pnDSHV.Location = new System.Drawing.Point(3, 3);
            this.pnDSHV.Name = "pnDSHV";
            this.pnDSHV.Size = new System.Drawing.Size(1244, 94);
            this.pnDSHV.TabIndex = 2;
            // 
            // CBTenLop
            // 
            this.CBTenLop.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBTenLop.FormattingEnabled = true;
            this.CBTenLop.Location = new System.Drawing.Point(48, 27);
            this.CBTenLop.Name = "CBTenLop";
            this.CBTenLop.Size = new System.Drawing.Size(228, 26);
            this.CBTenLop.TabIndex = 21;
            // 
            // btnExcel
            // 
            this.btnExcel.Location = new System.Drawing.Point(728, 19);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(128, 36);
            this.btnExcel.TabIndex = 25;
            this.btnExcel.Text = "Xuất Excel";
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // DangKyThiControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnDSHV);
            this.Name = "DangKyThiControl";
            this.Size = new System.Drawing.Size(1250, 800);
            this.Load += new System.EventHandler(this.DangKyThiControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.udqlHocVienDataSet1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVDanhSachDKT)).EndInit();
            this.pnDSHV.ResumeLayout(false);
            this.pnDSHV.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnLamSachHV;
        private System.Windows.Forms.Button btnThemHV;
        private UDQLHocVienDataSet udqlHocVienDataSet1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView DGVDanhSachDKT;
        private System.Windows.Forms.Panel pnDSHV;
        private System.Windows.Forms.ComboBox CBTenLop;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaSoHocVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenLopHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayThi;
        private System.Windows.Forms.Button btnExcel;
    }
}
