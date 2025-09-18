namespace QuanLyBanVeXeKhach
{
    partial class frmHome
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
            this.panel_Left = new System.Windows.Forms.Panel();
            this.panel_Menu2 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.panel_Menu1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.panel_Body = new System.Windows.Forms.Panel();
            this.panel_Top = new System.Windows.Forms.Panel();
            this.lbl_ChucVu = new System.Windows.Forms.Label();
            this.lbl_TenNV = new System.Windows.Forms.Label();
            this.lbl_Home = new System.Windows.Forms.Label();
            this.btn_Thoat = new Guna.UI2.WinForms.Guna2CircleButton();
            this.btn_QLChuyen = new Guna.UI2.WinForms.Guna2Button();
            this.btn_QLNV = new Guna.UI2.WinForms.Guna2Button();
            this.btn_QLTX = new Guna.UI2.WinForms.Guna2Button();
            this.btn_QLTuyen = new Guna.UI2.WinForms.Guna2Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_DoiMatKhau = new Guna.UI2.WinForms.Guna2Button();
            this.btn_DangXuat = new Guna.UI2.WinForms.Guna2Button();
            this.btn_DatVe = new Guna.UI2.WinForms.Guna2Button();
            this.btn_TraCuuVe = new Guna.UI2.WinForms.Guna2Button();
            this.btn_DoanhThu = new Guna.UI2.WinForms.Guna2Button();
            this.btn_QLKH = new Guna.UI2.WinForms.Guna2Button();
            this.panel_Left.SuspendLayout();
            this.panel_Menu2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel_Menu1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel_Body.SuspendLayout();
            this.panel_Top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel_Left
            // 
            this.panel_Left.BackColor = System.Drawing.Color.DodgerBlue;
            this.panel_Left.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel_Left.Controls.Add(this.panel_Menu2);
            this.panel_Left.Controls.Add(this.pictureBox1);
            this.panel_Left.Controls.Add(this.panel_Menu1);
            this.panel_Left.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel_Left.Location = new System.Drawing.Point(0, 0);
            this.panel_Left.Name = "panel_Left";
            this.panel_Left.Size = new System.Drawing.Size(226, 690);
            this.panel_Left.TabIndex = 3;
            // 
            // panel_Menu2
            // 
            this.panel_Menu2.Controls.Add(this.groupBox2);
            this.panel_Menu2.Location = new System.Drawing.Point(3, 452);
            this.panel_Menu2.Name = "panel_Menu2";
            this.panel_Menu2.Size = new System.Drawing.Size(214, 231);
            this.panel_Menu2.TabIndex = 2;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btn_QLChuyen);
            this.groupBox2.Controls.Add(this.btn_QLNV);
            this.groupBox2.Controls.Add(this.btn_QLTX);
            this.groupBox2.Controls.Add(this.btn_QLTuyen);
            this.groupBox2.Location = new System.Drawing.Point(3, 7);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(208, 217);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Danh mục quản lý";
            // 
            // panel_Menu1
            // 
            this.panel_Menu1.Controls.Add(this.groupBox1);
            this.panel_Menu1.Location = new System.Drawing.Point(3, 146);
            this.panel_Menu1.Name = "panel_Menu1";
            this.panel_Menu1.Size = new System.Drawing.Size(215, 307);
            this.panel_Menu1.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_DoiMatKhau);
            this.groupBox1.Controls.Add(this.btn_DangXuat);
            this.groupBox1.Controls.Add(this.btn_DatVe);
            this.groupBox1.Controls.Add(this.btn_TraCuuVe);
            this.groupBox1.Controls.Add(this.btn_DoanhThu);
            this.groupBox1.Controls.Add(this.btn_QLKH);
            this.groupBox1.Location = new System.Drawing.Point(3, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(209, 299);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Danh mục chức năng";
            // 
            // panel_Body
            // 
            this.panel_Body.Controls.Add(this.panel_Top);
            this.panel_Body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_Body.Location = new System.Drawing.Point(226, 0);
            this.panel_Body.MaximumSize = new System.Drawing.Size(2000, 2000);
            this.panel_Body.Name = "panel_Body";
            this.panel_Body.Size = new System.Drawing.Size(1716, 690);
            this.panel_Body.TabIndex = 4;
            this.panel_Body.Paint += new System.Windows.Forms.PaintEventHandler(this.panel_Body_Paint);
            // 
            // panel_Top
            // 
            this.panel_Top.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.panel_Top.Controls.Add(this.lbl_ChucVu);
            this.panel_Top.Controls.Add(this.lbl_TenNV);
            this.panel_Top.Controls.Add(this.lbl_Home);
            this.panel_Top.Controls.Add(this.btn_Thoat);
            this.panel_Top.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_Top.Location = new System.Drawing.Point(0, 0);
            this.panel_Top.Name = "panel_Top";
            this.panel_Top.Size = new System.Drawing.Size(1716, 142);
            this.panel_Top.TabIndex = 5;
            // 
            // lbl_ChucVu
            // 
            this.lbl_ChucVu.AutoSize = true;
            this.lbl_ChucVu.Location = new System.Drawing.Point(22, 96);
            this.lbl_ChucVu.Name = "lbl_ChucVu";
            this.lbl_ChucVu.Size = new System.Drawing.Size(10, 16);
            this.lbl_ChucVu.TabIndex = 5;
            this.lbl_ChucVu.Text = ".";
            // 
            // lbl_TenNV
            // 
            this.lbl_TenNV.AutoSize = true;
            this.lbl_TenNV.Location = new System.Drawing.Point(22, 126);
            this.lbl_TenNV.Name = "lbl_TenNV";
            this.lbl_TenNV.Size = new System.Drawing.Size(10, 16);
            this.lbl_TenNV.TabIndex = 4;
            this.lbl_TenNV.Text = ".";
            // 
            // lbl_Home
            // 
            this.lbl_Home.AutoSize = true;
            this.lbl_Home.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Home.Location = new System.Drawing.Point(451, 54);
            this.lbl_Home.Name = "lbl_Home";
            this.lbl_Home.Size = new System.Drawing.Size(839, 38);
            this.lbl_Home.TabIndex = 3;
            this.lbl_Home.Text = "CHÀO MỪNG BẠN TỚI VỚI ỨNG DỤNG ĐẶT VÉ XE";
            // 
            // btn_Thoat
            // 
            this.btn_Thoat.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btn_Thoat.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_Thoat.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_Thoat.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_Thoat.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_Thoat.FillColor = System.Drawing.Color.DeepSkyBlue;
            this.btn_Thoat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Thoat.ForeColor = System.Drawing.Color.White;
            this.btn_Thoat.Image = global::QuanLyBanVeXeKhach.Properties.Resources.cancel_25px;
            this.btn_Thoat.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_Thoat.Location = new System.Drawing.Point(1686, 3);
            this.btn_Thoat.Name = "btn_Thoat";
            this.btn_Thoat.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.btn_Thoat.Size = new System.Drawing.Size(46, 43);
            this.btn_Thoat.TabIndex = 0;
            this.btn_Thoat.Click += new System.EventHandler(this.btn_Thoat_Click);
            // 
            // btn_QLChuyen
            // 
            this.btn_QLChuyen.BackColor = System.Drawing.Color.DodgerBlue;
            this.btn_QLChuyen.BorderColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_QLChuyen.BorderRadius = 18;
            this.btn_QLChuyen.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_QLChuyen.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_QLChuyen.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_QLChuyen.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_QLChuyen.FillColor = System.Drawing.Color.Transparent;
            this.btn_QLChuyen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_QLChuyen.ForeColor = System.Drawing.Color.Black;
            this.btn_QLChuyen.Image = global::QuanLyBanVeXeKhach.Properties.Resources.bus;
            this.btn_QLChuyen.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btn_QLChuyen.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_QLChuyen.Location = new System.Drawing.Point(14, 21);
            this.btn_QLChuyen.Name = "btn_QLChuyen";
            this.btn_QLChuyen.Size = new System.Drawing.Size(180, 45);
            this.btn_QLChuyen.TabIndex = 3;
            this.btn_QLChuyen.Text = "Chuyến Xe";
            this.btn_QLChuyen.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_QLChuyen.Click += new System.EventHandler(this.btn_QLChuyen_Click);
            // 
            // btn_QLNV
            // 
            this.btn_QLNV.BackColor = System.Drawing.Color.DodgerBlue;
            this.btn_QLNV.BorderColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_QLNV.BorderRadius = 18;
            this.btn_QLNV.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_QLNV.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_QLNV.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_QLNV.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_QLNV.FillColor = System.Drawing.Color.Transparent;
            this.btn_QLNV.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_QLNV.ForeColor = System.Drawing.Color.Black;
            this.btn_QLNV.Image = global::QuanLyBanVeXeKhach.Properties.Resources.staff_management;
            this.btn_QLNV.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btn_QLNV.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_QLNV.Location = new System.Drawing.Point(13, 68);
            this.btn_QLNV.Name = "btn_QLNV";
            this.btn_QLNV.Size = new System.Drawing.Size(180, 45);
            this.btn_QLNV.TabIndex = 5;
            this.btn_QLNV.Text = "Nhân Viên";
            this.btn_QLNV.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_QLNV.Click += new System.EventHandler(this.btn_QLNV_Click);
            // 
            // btn_QLTX
            // 
            this.btn_QLTX.BackColor = System.Drawing.Color.DodgerBlue;
            this.btn_QLTX.BorderColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_QLTX.BorderRadius = 18;
            this.btn_QLTX.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_QLTX.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_QLTX.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_QLTX.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_QLTX.FillColor = System.Drawing.Color.Transparent;
            this.btn_QLTX.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_QLTX.ForeColor = System.Drawing.Color.Black;
            this.btn_QLTX.Image = global::QuanLyBanVeXeKhach.Properties.Resources.driver;
            this.btn_QLTX.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btn_QLTX.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_QLTX.Location = new System.Drawing.Point(13, 115);
            this.btn_QLTX.Name = "btn_QLTX";
            this.btn_QLTX.Size = new System.Drawing.Size(180, 45);
            this.btn_QLTX.TabIndex = 6;
            this.btn_QLTX.Text = "Tài Xế";
            this.btn_QLTX.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_QLTX.Click += new System.EventHandler(this.btn_QLTX_Click);
            // 
            // btn_QLTuyen
            // 
            this.btn_QLTuyen.BackColor = System.Drawing.Color.DodgerBlue;
            this.btn_QLTuyen.BorderColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_QLTuyen.BorderRadius = 18;
            this.btn_QLTuyen.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_QLTuyen.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_QLTuyen.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_QLTuyen.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_QLTuyen.FillColor = System.Drawing.Color.Transparent;
            this.btn_QLTuyen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_QLTuyen.ForeColor = System.Drawing.Color.Black;
            this.btn_QLTuyen.Image = global::QuanLyBanVeXeKhach.Properties.Resources.route;
            this.btn_QLTuyen.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btn_QLTuyen.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_QLTuyen.Location = new System.Drawing.Point(13, 162);
            this.btn_QLTuyen.Name = "btn_QLTuyen";
            this.btn_QLTuyen.Size = new System.Drawing.Size(180, 45);
            this.btn_QLTuyen.TabIndex = 8;
            this.btn_QLTuyen.Text = "Tuyến Đường";
            this.btn_QLTuyen.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_QLTuyen.Click += new System.EventHandler(this.btn_QLTuyen_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::QuanLyBanVeXeKhach.Properties.Resources.pexels_artyom_kulakov_1190754_2266406;
            this.pictureBox1.Location = new System.Drawing.Point(-2, 1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(226, 145);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btn_DoiMatKhau
            // 
            this.btn_DoiMatKhau.BackColor = System.Drawing.Color.DodgerBlue;
            this.btn_DoiMatKhau.BorderColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_DoiMatKhau.BorderRadius = 18;
            this.btn_DoiMatKhau.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_DoiMatKhau.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_DoiMatKhau.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_DoiMatKhau.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_DoiMatKhau.FillColor = System.Drawing.Color.Transparent;
            this.btn_DoiMatKhau.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_DoiMatKhau.ForeColor = System.Drawing.Color.Black;
            this.btn_DoiMatKhau.Image = global::QuanLyBanVeXeKhach.Properties.Resources.reset_password;
            this.btn_DoiMatKhau.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btn_DoiMatKhau.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_DoiMatKhau.Location = new System.Drawing.Point(6, 201);
            this.btn_DoiMatKhau.Name = "btn_DoiMatKhau";
            this.btn_DoiMatKhau.Size = new System.Drawing.Size(180, 45);
            this.btn_DoiMatKhau.TabIndex = 11;
            this.btn_DoiMatKhau.Text = "Đổi mật khẩu";
            this.btn_DoiMatKhau.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_DoiMatKhau.Click += new System.EventHandler(this.btn_DoiMatKhau_Click);
            // 
            // btn_DangXuat
            // 
            this.btn_DangXuat.BackColor = System.Drawing.Color.DodgerBlue;
            this.btn_DangXuat.BorderColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_DangXuat.BorderRadius = 18;
            this.btn_DangXuat.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_DangXuat.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_DangXuat.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_DangXuat.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_DangXuat.FillColor = System.Drawing.Color.Transparent;
            this.btn_DangXuat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_DangXuat.ForeColor = System.Drawing.Color.Black;
            this.btn_DangXuat.Image = global::QuanLyBanVeXeKhach.Properties.Resources.log_out;
            this.btn_DangXuat.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btn_DangXuat.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_DangXuat.Location = new System.Drawing.Point(6, 246);
            this.btn_DangXuat.Name = "btn_DangXuat";
            this.btn_DangXuat.Size = new System.Drawing.Size(180, 45);
            this.btn_DangXuat.TabIndex = 10;
            this.btn_DangXuat.Text = "Đăng xuất";
            this.btn_DangXuat.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_DangXuat.Click += new System.EventHandler(this.btn_DangXuat_Click);
            // 
            // btn_DatVe
            // 
            this.btn_DatVe.BackColor = System.Drawing.Color.DodgerBlue;
            this.btn_DatVe.BorderColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_DatVe.BorderRadius = 18;
            this.btn_DatVe.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_DatVe.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_DatVe.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_DatVe.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_DatVe.FillColor = System.Drawing.Color.Transparent;
            this.btn_DatVe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_DatVe.ForeColor = System.Drawing.Color.Black;
            this.btn_DatVe.Image = global::QuanLyBanVeXeKhach.Properties.Resources.ticket;
            this.btn_DatVe.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btn_DatVe.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_DatVe.Location = new System.Drawing.Point(6, 21);
            this.btn_DatVe.Name = "btn_DatVe";
            this.btn_DatVe.Size = new System.Drawing.Size(180, 45);
            this.btn_DatVe.TabIndex = 1;
            this.btn_DatVe.Text = "Đặt vé";
            this.btn_DatVe.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_DatVe.Click += new System.EventHandler(this.btn_DatVe_Click);
            // 
            // btn_TraCuuVe
            // 
            this.btn_TraCuuVe.BackColor = System.Drawing.Color.DodgerBlue;
            this.btn_TraCuuVe.BorderColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_TraCuuVe.BorderRadius = 18;
            this.btn_TraCuuVe.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_TraCuuVe.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_TraCuuVe.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_TraCuuVe.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_TraCuuVe.FillColor = System.Drawing.Color.Transparent;
            this.btn_TraCuuVe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TraCuuVe.ForeColor = System.Drawing.Color.Black;
            this.btn_TraCuuVe.Image = global::QuanLyBanVeXeKhach.Properties.Resources.loupe;
            this.btn_TraCuuVe.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btn_TraCuuVe.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_TraCuuVe.Location = new System.Drawing.Point(6, 66);
            this.btn_TraCuuVe.Name = "btn_TraCuuVe";
            this.btn_TraCuuVe.Size = new System.Drawing.Size(180, 45);
            this.btn_TraCuuVe.TabIndex = 2;
            this.btn_TraCuuVe.Text = "Tra cứu vé";
            this.btn_TraCuuVe.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_TraCuuVe.Click += new System.EventHandler(this.btn_TraCuuVe_Click);
            // 
            // btn_DoanhThu
            // 
            this.btn_DoanhThu.BackColor = System.Drawing.Color.DodgerBlue;
            this.btn_DoanhThu.BorderColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_DoanhThu.BorderRadius = 18;
            this.btn_DoanhThu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_DoanhThu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_DoanhThu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_DoanhThu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_DoanhThu.FillColor = System.Drawing.Color.Transparent;
            this.btn_DoanhThu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_DoanhThu.ForeColor = System.Drawing.Color.Black;
            this.btn_DoanhThu.Image = global::QuanLyBanVeXeKhach.Properties.Resources.money_bag;
            this.btn_DoanhThu.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btn_DoanhThu.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_DoanhThu.Location = new System.Drawing.Point(6, 111);
            this.btn_DoanhThu.Name = "btn_DoanhThu";
            this.btn_DoanhThu.Size = new System.Drawing.Size(180, 45);
            this.btn_DoanhThu.TabIndex = 9;
            this.btn_DoanhThu.Text = "Doanh Thu";
            this.btn_DoanhThu.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_DoanhThu.Click += new System.EventHandler(this.btn_DoanhThu_Click);
            // 
            // btn_QLKH
            // 
            this.btn_QLKH.BackColor = System.Drawing.Color.DodgerBlue;
            this.btn_QLKH.BorderColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_QLKH.BorderRadius = 18;
            this.btn_QLKH.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_QLKH.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_QLKH.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_QLKH.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_QLKH.FillColor = System.Drawing.Color.Transparent;
            this.btn_QLKH.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_QLKH.ForeColor = System.Drawing.Color.Black;
            this.btn_QLKH.Image = global::QuanLyBanVeXeKhach.Properties.Resources.cake;
            this.btn_QLKH.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btn_QLKH.ImageSize = new System.Drawing.Size(35, 35);
            this.btn_QLKH.Location = new System.Drawing.Point(6, 156);
            this.btn_QLKH.Name = "btn_QLKH";
            this.btn_QLKH.Size = new System.Drawing.Size(180, 45);
            this.btn_QLKH.TabIndex = 4;
            this.btn_QLKH.Text = "Khách hàng";
            this.btn_QLKH.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_QLKH.Click += new System.EventHandler(this.btn_QLKH_Click);
            // 
            // frmHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1942, 690);
            this.Controls.Add(this.panel_Body);
            this.Controls.Add(this.panel_Left);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmHome";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmHome";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmHome_Load);
            this.panel_Left.ResumeLayout(false);
            this.panel_Menu2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.panel_Menu1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.panel_Body.ResumeLayout(false);
            this.panel_Top.ResumeLayout(false);
            this.panel_Top.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2CircleButton btn_Thoat;
        private System.Windows.Forms.Panel panel_Left;
        private System.Windows.Forms.Panel panel_Body;
        private System.Windows.Forms.Panel panel_Top;
        private Guna.UI2.WinForms.Guna2Button btn_DatVe;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbl_Home;
        private Guna.UI2.WinForms.Guna2Button btn_DangXuat;
        private Guna.UI2.WinForms.Guna2Button btn_DoanhThu;
        private Guna.UI2.WinForms.Guna2Button btn_QLTuyen;
        private Guna.UI2.WinForms.Guna2Button btn_QLTX;
        private Guna.UI2.WinForms.Guna2Button btn_QLNV;
        private Guna.UI2.WinForms.Guna2Button btn_QLKH;
        private Guna.UI2.WinForms.Guna2Button btn_QLChuyen;
        private Guna.UI2.WinForms.Guna2Button btn_TraCuuVe;
        private System.Windows.Forms.Label lbl_ChucVu;
        private System.Windows.Forms.Label lbl_TenNV;
        private Guna.UI2.WinForms.Guna2Button btn_DoiMatKhau;
        private System.Windows.Forms.Panel panel_Menu1;
        private System.Windows.Forms.Panel panel_Menu2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}