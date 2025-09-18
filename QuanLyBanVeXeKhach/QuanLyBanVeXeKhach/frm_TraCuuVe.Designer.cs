namespace QuanLyBanVeXeKhach
{
    partial class frm_TraCuuVe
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btn_HuyVe = new System.Windows.Forms.Button();
            this.btn_TraCuu = new System.Windows.Forms.Button();
            this.lbl_SDT = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.lbl_NgayDi = new System.Windows.Forms.Label();
            this.lbl_DiemKhoiHanh = new System.Windows.Forms.Label();
            this.cmb_SDT = new System.Windows.Forms.ComboBox();
            this.cmb_TenTuyen = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.MAVE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenKhachHang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenChuyen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GheDaDat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgayKhoiHanh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GioKhoiHanh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.btn_HuyVe);
            this.groupBox1.Controls.Add(this.btn_TraCuu);
            this.groupBox1.Controls.Add(this.lbl_SDT);
            this.groupBox1.Controls.Add(this.dateTimePicker1);
            this.groupBox1.Controls.Add(this.lbl_NgayDi);
            this.groupBox1.Controls.Add(this.lbl_DiemKhoiHanh);
            this.groupBox1.Controls.Add(this.cmb_SDT);
            this.groupBox1.Controls.Add(this.cmb_TenTuyen);
            this.groupBox1.Location = new System.Drawing.Point(171, 54);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(762, 250);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin tra cứu";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(521, 176);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(106, 43);
            this.button1.TabIndex = 10;
            this.button1.Text = "Xem vé";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn_HuyVe
            // 
            this.btn_HuyVe.Location = new System.Drawing.Point(521, 103);
            this.btn_HuyVe.Name = "btn_HuyVe";
            this.btn_HuyVe.Size = new System.Drawing.Size(106, 43);
            this.btn_HuyVe.TabIndex = 9;
            this.btn_HuyVe.Text = "Hủy vé";
            this.btn_HuyVe.UseVisualStyleBackColor = true;
            this.btn_HuyVe.Click += new System.EventHandler(this.btn_HuyVe_Click);
            // 
            // btn_TraCuu
            // 
            this.btn_TraCuu.Location = new System.Drawing.Point(280, 202);
            this.btn_TraCuu.Name = "btn_TraCuu";
            this.btn_TraCuu.Size = new System.Drawing.Size(95, 31);
            this.btn_TraCuu.TabIndex = 8;
            this.btn_TraCuu.Text = "Tra cứu";
            this.btn_TraCuu.UseVisualStyleBackColor = true;
            this.btn_TraCuu.Click += new System.EventHandler(this.btn_TraCuu_Click);
            // 
            // lbl_SDT
            // 
            this.lbl_SDT.AutoSize = true;
            this.lbl_SDT.Location = new System.Drawing.Point(63, 155);
            this.lbl_SDT.Name = "lbl_SDT";
            this.lbl_SDT.Size = new System.Drawing.Size(99, 17);
            this.lbl_SDT.TabIndex = 7;
            this.lbl_SDT.Text = "Số điện thoại :";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(175, 97);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 22);
            this.dateTimePicker1.TabIndex = 6;
            // 
            // lbl_NgayDi
            // 
            this.lbl_NgayDi.AutoSize = true;
            this.lbl_NgayDi.Location = new System.Drawing.Point(94, 103);
            this.lbl_NgayDi.Name = "lbl_NgayDi";
            this.lbl_NgayDi.Size = new System.Drawing.Size(64, 17);
            this.lbl_NgayDi.TabIndex = 5;
            this.lbl_NgayDi.Text = "Ngày đi :";
            // 
            // lbl_DiemKhoiHanh
            // 
            this.lbl_DiemKhoiHanh.AutoSize = true;
            this.lbl_DiemKhoiHanh.Location = new System.Drawing.Point(41, 58);
            this.lbl_DiemKhoiHanh.Name = "lbl_DiemKhoiHanh";
            this.lbl_DiemKhoiHanh.Size = new System.Drawing.Size(124, 17);
            this.lbl_DiemKhoiHanh.TabIndex = 3;
            this.lbl_DiemKhoiHanh.Text = "Tên tuyến đường :";
            // 
            // cmb_SDT
            // 
            this.cmb_SDT.FormattingEnabled = true;
            this.cmb_SDT.Location = new System.Drawing.Point(175, 155);
            this.cmb_SDT.Name = "cmb_SDT";
            this.cmb_SDT.Size = new System.Drawing.Size(200, 24);
            this.cmb_SDT.TabIndex = 2;
            // 
            // cmb_TenTuyen
            // 
            this.cmb_TenTuyen.FormattingEnabled = true;
            this.cmb_TenTuyen.Location = new System.Drawing.Point(175, 50);
            this.cmb_TenTuyen.Name = "cmb_TenTuyen";
            this.cmb_TenTuyen.Size = new System.Drawing.Size(200, 24);
            this.cmb_TenTuyen.TabIndex = 0;
            this.cmb_TenTuyen.SelectedIndexChanged += new System.EventHandler(this.cmb_TenTuyen_SelectedIndexChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MAVE,
            this.TenKhachHang,
            this.TenChuyen,
            this.GheDaDat,
            this.NgayKhoiHanh,
            this.GioKhoiHanh,
            this.ThanhTien});
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.GridColor = System.Drawing.Color.White;
            this.dataGridView1.Location = new System.Drawing.Point(12, 347);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1068, 318);
            this.dataGridView1.TabIndex = 22;
            // 
            // MAVE
            // 
            this.MAVE.DataPropertyName = "MAVE";
            this.MAVE.FillWeight = 40.48292F;
            this.MAVE.HeaderText = "Mã vé";
            this.MAVE.MinimumWidth = 6;
            this.MAVE.Name = "MAVE";
            this.MAVE.ReadOnly = true;
            // 
            // TenKhachHang
            // 
            this.TenKhachHang.DataPropertyName = "TenKhachHang";
            this.TenKhachHang.FillWeight = 98.396F;
            this.TenKhachHang.HeaderText = "Khách hàng";
            this.TenKhachHang.MinimumWidth = 6;
            this.TenKhachHang.Name = "TenKhachHang";
            this.TenKhachHang.ReadOnly = true;
            // 
            // TenChuyen
            // 
            this.TenChuyen.DataPropertyName = "TenChuyen";
            this.TenChuyen.FillWeight = 103.2381F;
            this.TenChuyen.HeaderText = "Tuyến đường";
            this.TenChuyen.MinimumWidth = 6;
            this.TenChuyen.Name = "TenChuyen";
            this.TenChuyen.ReadOnly = true;
            // 
            // GheDaDat
            // 
            this.GheDaDat.DataPropertyName = "GheDaDat";
            this.GheDaDat.FillWeight = 109.1952F;
            this.GheDaDat.HeaderText = "Ghế đã đặt";
            this.GheDaDat.MinimumWidth = 6;
            this.GheDaDat.Name = "GheDaDat";
            this.GheDaDat.ReadOnly = true;
            // 
            // NgayKhoiHanh
            // 
            this.NgayKhoiHanh.DataPropertyName = "NgayKhoiHanh";
            this.NgayKhoiHanh.FillWeight = 96.69685F;
            this.NgayKhoiHanh.HeaderText = "Ngày khởi hành";
            this.NgayKhoiHanh.MinimumWidth = 6;
            this.NgayKhoiHanh.Name = "NgayKhoiHanh";
            this.NgayKhoiHanh.ReadOnly = true;
            // 
            // GioKhoiHanh
            // 
            this.GioKhoiHanh.DataPropertyName = "GioKhoiHanh";
            this.GioKhoiHanh.FillWeight = 120.9748F;
            this.GioKhoiHanh.HeaderText = "Giờ khởi hành";
            this.GioKhoiHanh.MinimumWidth = 6;
            this.GioKhoiHanh.Name = "GioKhoiHanh";
            this.GioKhoiHanh.ReadOnly = true;
            // 
            // ThanhTien
            // 
            this.ThanhTien.DataPropertyName = "ThanhTien";
            this.ThanhTien.FillWeight = 131.016F;
            this.ThanhTien.HeaderText = "Tổng tiền vé";
            this.ThanhTien.MinimumWidth = 6;
            this.ThanhTien.Name = "ThanhTien";
            this.ThanhTien.ReadOnly = true;
            // 
            // frm_TraCuuVe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1092, 677);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.groupBox1);
            this.Name = "frm_TraCuuVe";
            this.Text = "frm_TraCuuVe";
            this.Load += new System.EventHandler(this.frm_TraCuuVe_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_TraCuu;
        private System.Windows.Forms.Label lbl_SDT;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label lbl_NgayDi;
        private System.Windows.Forms.Label lbl_DiemKhoiHanh;
        private System.Windows.Forms.ComboBox cmb_SDT;
        private System.Windows.Forms.ComboBox cmb_TenTuyen;
        private System.Windows.Forms.Button btn_HuyVe;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn MAVE;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenKhachHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenChuyen;
        private System.Windows.Forms.DataGridViewTextBoxColumn GheDaDat;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayKhoiHanh;
        private System.Windows.Forms.DataGridViewTextBoxColumn GioKhoiHanh;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThanhTien;
        private System.Windows.Forms.Button button1;
    }
}