namespace QuanLyBanVeXeKhach
{
    partial class frm_ChonGhe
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
            this.lbl_SoGhe = new System.Windows.Forms.Label();
            this.lbl_TamTinh = new System.Windows.Forms.Label();
            this.btn_DatVe = new System.Windows.Forms.Button();
            this.groupBox_GheDuoi = new System.Windows.Forms.GroupBox();
            this.groupBox_GheTren = new System.Windows.Forms.GroupBox();
            this.btn_TangDuoi = new System.Windows.Forms.Button();
            this.btn_TangTren = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_SoGhe
            // 
            this.lbl_SoGhe.AutoSize = true;
            this.lbl_SoGhe.Location = new System.Drawing.Point(15, 30);
            this.lbl_SoGhe.Name = "lbl_SoGhe";
            this.lbl_SoGhe.Size = new System.Drawing.Size(101, 16);
            this.lbl_SoGhe.TabIndex = 19;
            this.lbl_SoGhe.Text = "Số ghế đã chọn";
            // 
            // lbl_TamTinh
            // 
            this.lbl_TamTinh.AutoSize = true;
            this.lbl_TamTinh.Location = new System.Drawing.Point(15, 68);
            this.lbl_TamTinh.Name = "lbl_TamTinh";
            this.lbl_TamTinh.Size = new System.Drawing.Size(61, 16);
            this.lbl_TamTinh.TabIndex = 20;
            this.lbl_TamTinh.Text = "Tạm tính ";
            // 
            // btn_DatVe
            // 
            this.btn_DatVe.Location = new System.Drawing.Point(112, 102);
            this.btn_DatVe.Name = "btn_DatVe";
            this.btn_DatVe.Size = new System.Drawing.Size(90, 43);
            this.btn_DatVe.TabIndex = 21;
            this.btn_DatVe.Text = "Đặt vé";
            this.btn_DatVe.UseVisualStyleBackColor = true;
            this.btn_DatVe.Click += new System.EventHandler(this.button33_Click);
            // 
            // groupBox_GheDuoi
            // 
            this.groupBox_GheDuoi.Location = new System.Drawing.Point(37, 23);
            this.groupBox_GheDuoi.Name = "groupBox_GheDuoi";
            this.groupBox_GheDuoi.Size = new System.Drawing.Size(268, 405);
            this.groupBox_GheDuoi.TabIndex = 22;
            this.groupBox_GheDuoi.TabStop = false;
            this.groupBox_GheDuoi.Text = "Tầng dưới";
            // 
            // groupBox_GheTren
            // 
            this.groupBox_GheTren.Location = new System.Drawing.Point(37, 23);
            this.groupBox_GheTren.Name = "groupBox_GheTren";
            this.groupBox_GheTren.Size = new System.Drawing.Size(268, 405);
            this.groupBox_GheTren.TabIndex = 23;
            this.groupBox_GheTren.TabStop = false;
            this.groupBox_GheTren.Text = "Tầng trên";
            // 
            // btn_TangDuoi
            // 
            this.btn_TangDuoi.Location = new System.Drawing.Point(37, 448);
            this.btn_TangDuoi.Name = "btn_TangDuoi";
            this.btn_TangDuoi.Size = new System.Drawing.Size(90, 43);
            this.btn_TangDuoi.TabIndex = 24;
            this.btn_TangDuoi.Text = "Tầng dưới";
            this.btn_TangDuoi.UseVisualStyleBackColor = true;
            this.btn_TangDuoi.Click += new System.EventHandler(this.btn_TangDuoi_Click);
            // 
            // btn_TangTren
            // 
            this.btn_TangTren.Location = new System.Drawing.Point(215, 448);
            this.btn_TangTren.Name = "btn_TangTren";
            this.btn_TangTren.Size = new System.Drawing.Size(90, 43);
            this.btn_TangTren.TabIndex = 25;
            this.btn_TangTren.Text = "Tầng trên";
            this.btn_TangTren.UseVisualStyleBackColor = true;
            this.btn_TangTren.Click += new System.EventHandler(this.btn_TangTren_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbl_SoGhe);
            this.groupBox1.Controls.Add(this.lbl_TamTinh);
            this.groupBox1.Controls.Add(this.btn_DatVe);
            this.groupBox1.Location = new System.Drawing.Point(330, 195);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(368, 169);
            this.groupBox1.TabIndex = 26;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin ghế";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.pictureBox3);
            this.groupBox2.Controls.Add(this.pictureBox2);
            this.groupBox2.Controls.Add(this.pictureBox1);
            this.groupBox2.Location = new System.Drawing.Point(330, 39);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(368, 138);
            this.groupBox2.TabIndex = 27;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Chú thích";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(47, 103);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Ghế đang chọn";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(47, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(138, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Ghế đã được đặt trước";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(47, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Ghế đang trống";
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.pictureBox3.Location = new System.Drawing.Point(18, 98);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(23, 21);
            this.pictureBox3.TabIndex = 2;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Gray;
            this.pictureBox2.Location = new System.Drawing.Point(18, 60);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(23, 21);
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.Location = new System.Drawing.Point(18, 22);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(23, 21);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.ControlLight;
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(395, 383);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(243, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "Lưu ý : Không thể đặt quá 5 ghế trên 1 vé";
            // 
            // frm_ChonGhe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(710, 544);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btn_TangTren);
            this.Controls.Add(this.btn_TangDuoi);
            this.Controls.Add(this.groupBox_GheTren);
            this.Controls.Add(this.groupBox_GheDuoi);
            this.Name = "frm_ChonGhe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sơ đồ đặt ghé";
            this.Load += new System.EventHandler(this.frm_ChonGhe_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lbl_SoGhe;
        private System.Windows.Forms.Label lbl_TamTinh;
        private System.Windows.Forms.Button btn_DatVe;
        private System.Windows.Forms.GroupBox groupBox_GheDuoi;
        private System.Windows.Forms.GroupBox groupBox_GheTren;
        private System.Windows.Forms.Button btn_TangDuoi;
        private System.Windows.Forms.Button btn_TangTren;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
    }
}