namespace QuanLyBanVeXeKhach
{
    partial class frm_QLChuyen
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
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cmb_TaiXe = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_ThoiGianKhoiHanh = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dtp_NgayKhoiHanh = new System.Windows.Forms.DateTimePicker();
            this.txt_Gia = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmb_Maxe = new System.Windows.Forms.ComboBox();
            this.cmb_Tuyenduong = new System.Windows.Forms.ComboBox();
            this.txt_TGDiChuyen = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txt_MaChuyen = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.btn_Clear = new System.Windows.Forms.Button();
            this.btn_Sua = new System.Windows.Forms.Button();
            this.btn_Xoa = new System.Windows.Forms.Button();
            this.btn_Them = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.MACH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TENTUYEN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BIENSO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NGAYKHOIHANH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.THOIGIANKHOIHANH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.THOIGIANDICHUYEN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GIA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HOTENTX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cmb_TaiXe);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txt_ThoiGianKhoiHanh);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.dtp_NgayKhoiHanh);
            this.groupBox2.Controls.Add(this.txt_Gia);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.cmb_Maxe);
            this.groupBox2.Controls.Add(this.cmb_Tuyenduong);
            this.groupBox2.Controls.Add(this.txt_TGDiChuyen);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.txt_MaChuyen);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Location = new System.Drawing.Point(315, 404);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(413, 392);
            this.groupBox2.TabIndex = 20;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Thông tin chuyến";
            // 
            // cmb_TaiXe
            // 
            this.cmb_TaiXe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_TaiXe.FormattingEnabled = true;
            this.cmb_TaiXe.Location = new System.Drawing.Point(141, 325);
            this.cmb_TaiXe.Name = "cmb_TaiXe";
            this.cmb_TaiXe.Size = new System.Drawing.Size(240, 24);
            this.cmb_TaiXe.TabIndex = 22;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label4.Location = new System.Drawing.Point(64, 328);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 16);
            this.label4.TabIndex = 21;
            this.label4.Text = "Tên tài xế :";
            // 
            // txt_ThoiGianKhoiHanh
            // 
            this.txt_ThoiGianKhoiHanh.Location = new System.Drawing.Point(141, 253);
            this.txt_ThoiGianKhoiHanh.Name = "txt_ThoiGianKhoiHanh";
            this.txt_ThoiGianKhoiHanh.Size = new System.Drawing.Size(240, 22);
            this.txt_ThoiGianKhoiHanh.TabIndex = 20;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label3.Location = new System.Drawing.Point(29, 256);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 16);
            this.label3.TabIndex = 19;
            this.label3.Text = "Giờ khởi hành :";
            // 
            // dtp_NgayKhoiHanh
            // 
            this.dtp_NgayKhoiHanh.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_NgayKhoiHanh.Location = new System.Drawing.Point(141, 214);
            this.dtp_NgayKhoiHanh.Name = "dtp_NgayKhoiHanh";
            this.dtp_NgayKhoiHanh.Size = new System.Drawing.Size(200, 22);
            this.dtp_NgayKhoiHanh.TabIndex = 18;
            // 
            // txt_Gia
            // 
            this.txt_Gia.Location = new System.Drawing.Point(141, 364);
            this.txt_Gia.Name = "txt_Gia";
            this.txt_Gia.Size = new System.Drawing.Size(240, 22);
            this.txt_Gia.TabIndex = 17;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.Location = new System.Drawing.Point(101, 364);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(34, 16);
            this.label2.TabIndex = 16;
            this.label2.Text = "Giá :";
            // 
            // cmb_Maxe
            // 
            this.cmb_Maxe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Maxe.FormattingEnabled = true;
            this.cmb_Maxe.Location = new System.Drawing.Point(141, 158);
            this.cmb_Maxe.Name = "cmb_Maxe";
            this.cmb_Maxe.Size = new System.Drawing.Size(117, 24);
            this.cmb_Maxe.TabIndex = 15;
            // 
            // cmb_Tuyenduong
            // 
            this.cmb_Tuyenduong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Tuyenduong.FormattingEnabled = true;
            this.cmb_Tuyenduong.Location = new System.Drawing.Point(141, 113);
            this.cmb_Tuyenduong.Name = "cmb_Tuyenduong";
            this.cmb_Tuyenduong.Size = new System.Drawing.Size(240, 24);
            this.cmb_Tuyenduong.TabIndex = 14;
            this.cmb_Tuyenduong.SelectedIndexChanged += new System.EventHandler(this.cmb_Tuyenduong_SelectedIndexChanged);
            // 
            // txt_TGDiChuyen
            // 
            this.txt_TGDiChuyen.Location = new System.Drawing.Point(141, 291);
            this.txt_TGDiChuyen.Name = "txt_TGDiChuyen";
            this.txt_TGDiChuyen.Size = new System.Drawing.Size(240, 22);
            this.txt_TGDiChuyen.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label7.Location = new System.Drawing.Point(6, 291);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(129, 16);
            this.label7.TabIndex = 5;
            this.label7.Text = "Thời gian di chuyển :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label8.Location = new System.Drawing.Point(29, 219);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(106, 16);
            this.label8.TabIndex = 4;
            this.label8.Text = "Ngày khởi hành :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label9.Location = new System.Drawing.Point(86, 166);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(49, 16);
            this.label9.TabIndex = 3;
            this.label9.Text = "Mã xe :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label10.Location = new System.Drawing.Point(43, 113);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(92, 16);
            this.label10.TabIndex = 2;
            this.label10.Text = "Tuyến đường :";
            // 
            // txt_MaChuyen
            // 
            this.txt_MaChuyen.Enabled = false;
            this.txt_MaChuyen.Location = new System.Drawing.Point(141, 57);
            this.txt_MaChuyen.Name = "txt_MaChuyen";
            this.txt_MaChuyen.Size = new System.Drawing.Size(240, 22);
            this.txt_MaChuyen.TabIndex = 1;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label11.Location = new System.Drawing.Point(55, 60);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(80, 16);
            this.label11.TabIndex = 0;
            this.label11.Text = "Mã Chuyến :";
            // 
            // btn_Clear
            // 
            this.btn_Clear.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_Clear.Location = new System.Drawing.Point(56, 427);
            this.btn_Clear.Name = "btn_Clear";
            this.btn_Clear.Size = new System.Drawing.Size(160, 44);
            this.btn_Clear.TabIndex = 19;
            this.btn_Clear.Text = "Clear";
            this.btn_Clear.UseVisualStyleBackColor = true;
            this.btn_Clear.Click += new System.EventHandler(this.btn_Clear_Click);
            // 
            // btn_Sua
            // 
            this.btn_Sua.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_Sua.Location = new System.Drawing.Point(944, 497);
            this.btn_Sua.Name = "btn_Sua";
            this.btn_Sua.Size = new System.Drawing.Size(160, 44);
            this.btn_Sua.TabIndex = 18;
            this.btn_Sua.Text = "Sửa";
            this.btn_Sua.UseVisualStyleBackColor = true;
            this.btn_Sua.Click += new System.EventHandler(this.btn_Sua_Click);
            // 
            // btn_Xoa
            // 
            this.btn_Xoa.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_Xoa.Location = new System.Drawing.Point(1070, 427);
            this.btn_Xoa.Name = "btn_Xoa";
            this.btn_Xoa.Size = new System.Drawing.Size(160, 44);
            this.btn_Xoa.TabIndex = 17;
            this.btn_Xoa.Text = "Xóa";
            this.btn_Xoa.UseVisualStyleBackColor = true;
            this.btn_Xoa.Click += new System.EventHandler(this.btn_Xoa_Click);
            // 
            // btn_Them
            // 
            this.btn_Them.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_Them.Location = new System.Drawing.Point(831, 427);
            this.btn_Them.Name = "btn_Them";
            this.btn_Them.Size = new System.Drawing.Size(160, 44);
            this.btn_Them.TabIndex = 16;
            this.btn_Them.Text = "Thêm";
            this.btn_Them.UseVisualStyleBackColor = true;
            this.btn_Them.Click += new System.EventHandler(this.btn_Them_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(153, 16);
            this.label1.TabIndex = 14;
            this.label1.Text = "Danh sách chuyến xe";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MACH,
            this.TENTUYEN,
            this.BIENSO,
            this.NGAYKHOIHANH,
            this.THOIGIANKHOIHANH,
            this.THOIGIANDICHUYEN,
            this.GIA,
            this.HOTENTX});
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.GridColor = System.Drawing.Color.White;
            this.dataGridView1.Location = new System.Drawing.Point(15, 35);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1226, 363);
            this.dataGridView1.TabIndex = 21;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // MACH
            // 
            this.MACH.DataPropertyName = "MACH";
            this.MACH.FillWeight = 64.1711F;
            this.MACH.HeaderText = "Mã chuyến";
            this.MACH.MinimumWidth = 6;
            this.MACH.Name = "MACH";
            this.MACH.ReadOnly = true;
            // 
            // TENTUYEN
            // 
            this.TENTUYEN.DataPropertyName = "TENTUYEN";
            this.TENTUYEN.FillWeight = 123.9998F;
            this.TENTUYEN.HeaderText = "Tuyến đường";
            this.TENTUYEN.MinimumWidth = 6;
            this.TENTUYEN.Name = "TENTUYEN";
            this.TENTUYEN.ReadOnly = true;
            // 
            // BIENSO
            // 
            this.BIENSO.DataPropertyName = "BIENSO";
            this.BIENSO.FillWeight = 101.9715F;
            this.BIENSO.HeaderText = "Biển số";
            this.BIENSO.MinimumWidth = 6;
            this.BIENSO.Name = "BIENSO";
            this.BIENSO.ReadOnly = true;
            // 
            // NGAYKHOIHANH
            // 
            this.NGAYKHOIHANH.DataPropertyName = "NGAYKHOIHANH";
            this.NGAYKHOIHANH.FillWeight = 101.9715F;
            this.NGAYKHOIHANH.HeaderText = "Ngày khởi hành";
            this.NGAYKHOIHANH.MinimumWidth = 6;
            this.NGAYKHOIHANH.Name = "NGAYKHOIHANH";
            this.NGAYKHOIHANH.ReadOnly = true;
            // 
            // THOIGIANKHOIHANH
            // 
            this.THOIGIANKHOIHANH.DataPropertyName = "THOIGIANKHOIHANH";
            this.THOIGIANKHOIHANH.FillWeight = 101.9715F;
            this.THOIGIANKHOIHANH.HeaderText = "Thời gian khởi hành";
            this.THOIGIANKHOIHANH.MinimumWidth = 6;
            this.THOIGIANKHOIHANH.Name = "THOIGIANKHOIHANH";
            this.THOIGIANKHOIHANH.ReadOnly = true;
            // 
            // THOIGIANDICHUYEN
            // 
            this.THOIGIANDICHUYEN.DataPropertyName = "THOIGIANDICHUYEN";
            this.THOIGIANDICHUYEN.FillWeight = 101.9715F;
            this.THOIGIANDICHUYEN.HeaderText = "Thời gian di chuyển";
            this.THOIGIANDICHUYEN.MinimumWidth = 6;
            this.THOIGIANDICHUYEN.Name = "THOIGIANDICHUYEN";
            this.THOIGIANDICHUYEN.ReadOnly = true;
            // 
            // GIA
            // 
            this.GIA.DataPropertyName = "GIA";
            this.GIA.FillWeight = 101.9715F;
            this.GIA.HeaderText = "Giá ghế";
            this.GIA.MinimumWidth = 6;
            this.GIA.Name = "GIA";
            this.GIA.ReadOnly = true;
            // 
            // HOTENTX
            // 
            this.HOTENTX.DataPropertyName = "HOTENTX";
            this.HOTENTX.FillWeight = 101.9715F;
            this.HOTENTX.HeaderText = "Tài xế";
            this.HOTENTX.MinimumWidth = 6;
            this.HOTENTX.Name = "HOTENTX";
            this.HOTENTX.ReadOnly = true;
            // 
            // frm_QLChuyen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1253, 808);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btn_Clear);
            this.Controls.Add(this.btn_Sua);
            this.Controls.Add(this.btn_Xoa);
            this.Controls.Add(this.btn_Them);
            this.Controls.Add(this.label1);
            this.Name = "frm_QLChuyen";
            this.Text = "frm_QLChuyen";
            this.Load += new System.EventHandler(this.frm_QLChuyen_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox cmb_Maxe;
        private System.Windows.Forms.ComboBox cmb_Tuyenduong;
        private System.Windows.Forms.TextBox txt_TGDiChuyen;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txt_MaChuyen;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btn_Clear;
        private System.Windows.Forms.Button btn_Sua;
        private System.Windows.Forms.Button btn_Xoa;
        private System.Windows.Forms.Button btn_Them;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_Gia;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DateTimePicker dtp_NgayKhoiHanh;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_ThoiGianKhoiHanh;
        private System.Windows.Forms.ComboBox cmb_TaiXe;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridViewTextBoxColumn MACH;
        private System.Windows.Forms.DataGridViewTextBoxColumn TENTUYEN;
        private System.Windows.Forms.DataGridViewTextBoxColumn BIENSO;
        private System.Windows.Forms.DataGridViewTextBoxColumn NGAYKHOIHANH;
        private System.Windows.Forms.DataGridViewTextBoxColumn THOIGIANKHOIHANH;
        private System.Windows.Forms.DataGridViewTextBoxColumn THOIGIANDICHUYEN;
        private System.Windows.Forms.DataGridViewTextBoxColumn GIA;
        private System.Windows.Forms.DataGridViewTextBoxColumn HOTENTX;
    }
}