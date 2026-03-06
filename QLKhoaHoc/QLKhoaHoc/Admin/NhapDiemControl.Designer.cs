namespace QLKhoaHoc
{
    partial class NhapDiemControl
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.DGVNhapDiem = new System.Windows.Forms.DataGridView();
            this.MaSoHocVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenLopHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgayThi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DiemThi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.CBTenLop = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.pnDSHV = new System.Windows.Forms.Panel();
            this.btnLamSachHV = new System.Windows.Forms.Button();
            this.btnNhapDiem = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.udqlHocVienDataSet1 = new QLKhoaHoc.UDQLHocVienDataSet();
            this.btnExcel = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVNhapDiem)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.pnDSHV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udqlHocVienDataSet1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.DGVNhapDiem);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(3, 117);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1244, 676);
            this.panel1.TabIndex = 7;
            // 
            // DGVNhapDiem
            // 
            this.DGVNhapDiem.AllowUserToAddRows = false;
            this.DGVNhapDiem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVNhapDiem.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaSoHocVien,
            this.HoTen,
            this.TenLopHoc,
            this.NgayThi,
            this.DiemThi});
            this.DGVNhapDiem.Location = new System.Drawing.Point(6, 22);
            this.DGVNhapDiem.Name = "DGVNhapDiem";
            this.DGVNhapDiem.RowHeadersVisible = false;
            this.DGVNhapDiem.RowHeadersWidth = 51;
            this.DGVNhapDiem.RowTemplate.Height = 24;
            this.DGVNhapDiem.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGVNhapDiem.Size = new System.Drawing.Size(1235, 651);
            this.DGVNhapDiem.TabIndex = 1;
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
            this.TenLopHoc.HeaderText = "Lớp";
            this.TenLopHoc.MinimumWidth = 6;
            this.TenLopHoc.Name = "TenLopHoc";
            this.TenLopHoc.Width = 125;
            // 
            // NgayThi
            // 
            this.NgayThi.DataPropertyName = "NgayThi";
            this.NgayThi.HeaderText = "Ngày";
            this.NgayThi.MinimumWidth = 6;
            this.NgayThi.Name = "NgayThi";
            this.NgayThi.Width = 125;
            // 
            // DiemThi
            // 
            this.DiemThi.DataPropertyName = "DiemThi";
            this.DiemThi.HeaderText = "Điểm";
            this.DiemThi.MinimumWidth = 6;
            this.DiemThi.Name = "DiemThi";
            this.DiemThi.Width = 125;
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
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnTimKiem);
            this.groupBox1.Controls.Add(this.CBTenLop);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Location = new System.Drawing.Point(10, 19);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(430, 61);
            this.groupBox1.TabIndex = 22;
            this.groupBox1.TabStop = false;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(295, 13);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(128, 36);
            this.btnTimKiem.TabIndex = 19;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click_1);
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
            // pnDSHV
            // 
            this.pnDSHV.BackColor = System.Drawing.Color.White;
            this.pnDSHV.Controls.Add(this.btnExcel);
            this.pnDSHV.Controls.Add(this.groupBox1);
            this.pnDSHV.Controls.Add(this.btnLamSachHV);
            this.pnDSHV.Controls.Add(this.btnNhapDiem);
            this.pnDSHV.Controls.Add(this.label2);
            this.pnDSHV.Location = new System.Drawing.Point(3, 6);
            this.pnDSHV.Name = "pnDSHV";
            this.pnDSHV.Size = new System.Drawing.Size(1244, 105);
            this.pnDSHV.TabIndex = 6;
            // 
            // btnLamSachHV
            // 
            this.btnLamSachHV.Location = new System.Drawing.Point(610, 32);
            this.btnLamSachHV.Name = "btnLamSachHV";
            this.btnLamSachHV.Size = new System.Drawing.Size(128, 36);
            this.btnLamSachHV.TabIndex = 18;
            this.btnLamSachHV.Text = "Làm mới";
            this.btnLamSachHV.UseVisualStyleBackColor = true;
            this.btnLamSachHV.Click += new System.EventHandler(this.btnLamSachHV_Click);
            // 
            // btnNhapDiem
            // 
            this.btnNhapDiem.Location = new System.Drawing.Point(467, 32);
            this.btnNhapDiem.Name = "btnNhapDiem";
            this.btnNhapDiem.Size = new System.Drawing.Size(128, 36);
            this.btnNhapDiem.TabIndex = 15;
            this.btnNhapDiem.Text = "Nhập điểm";
            this.btnNhapDiem.UseVisualStyleBackColor = true;
            this.btnNhapDiem.Click += new System.EventHandler(this.btnNhapDiem_Click);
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
            // udqlHocVienDataSet1
            // 
            this.udqlHocVienDataSet1.DataSetName = "UDQLHocVienDataSet";
            this.udqlHocVienDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // btnExcel
            // 
            this.btnExcel.Location = new System.Drawing.Point(754, 32);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(128, 36);
            this.btnExcel.TabIndex = 25;
            this.btnExcel.Text = "Xuất Excel";
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // NhapDiemControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnDSHV);
            this.Name = "NhapDiemControl";
            this.Size = new System.Drawing.Size(1250, 800);
            this.Load += new System.EventHandler(this.NhapDiemControl_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVNhapDiem)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.pnDSHV.ResumeLayout(false);
            this.pnDSHV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udqlHocVienDataSet1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView DGVNhapDiem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.ComboBox CBTenLop;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Panel pnDSHV;
        private System.Windows.Forms.Button btnLamSachHV;
        private System.Windows.Forms.Button btnNhapDiem;
        private System.Windows.Forms.Label label2;
        private UDQLHocVienDataSet udqlHocVienDataSet1;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaSoHocVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenLopHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayThi;
        private System.Windows.Forms.DataGridViewTextBoxColumn DiemThi;
        private System.Windows.Forms.Button btnExcel;
    }
}
