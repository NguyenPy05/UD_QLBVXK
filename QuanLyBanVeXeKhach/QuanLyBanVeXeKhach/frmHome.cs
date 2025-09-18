using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;

namespace QuanLyBanVeXeKhach
{
    public partial class frmHome : Form
    {
        public frmHome()
        {
            InitializeComponent();
        }
        private Form currrentFormChild;
        public string MaNV;
        public string MatKhau;
        NhanVien_BLL nvBLL = new NhanVien_BLL();
        public void loadMaNV(string ma)
        {
            MaNV = ma;
            
            string PhanQuyen = nvBLL.get_Chuc_Vu(MaNV);
            lbl_ChucVu.Text = "Chức vụ :  "+PhanQuyen;
            if (PhanQuyen.Trim() == "Quản lý")
            { 
                panel_Menu1.Visible = true;
                panel_Menu2.Visible = true;
            }
            else
            {
                panel_Menu1.Visible = true;
            }
        }
        public void loadTenNV(string ten)
        {
            lbl_TenNV.Text = "Tên nhân viên :  " + ten;
        }
        public void loadMatKhau(string ten)
        {
            MatKhau = ten;

        }
        public string Lay_Chuc_Vu(string ma)
        {
            NhanVien_BLL nvBLL = new NhanVien_BLL();
            return nvBLL.get_Chuc_Vu(ma);
        }
        private void OpenChildForm(Form childForm)
        {
            if (currrentFormChild != null)
            {
                currrentFormChild.Close();
            }
            currrentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panel_Body.Controls.Add(childForm);
            panel_Body.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        private void frmHome_Load(object sender, EventArgs e)
        {
            panel_Menu1.Visible = false;
            panel_Menu2.Visible = false;

            MatKhau = string.Empty;
            MaNV = string.Empty;
            lbl_TenNV.Text = "";
            lbl_ChucVu.Text = "";


            frm_DangNhap DangNhap = new frm_DangNhap();
            if (currrentFormChild != null)
            {
                currrentFormChild.Close();
            }
            currrentFormChild = DangNhap;
            DangNhap.TopLevel = false;
            DangNhap.FormBorderStyle = FormBorderStyle.None;
            DangNhap.Dock = DockStyle.Fill;
            panel_Body.Controls.Add(DangNhap);
            panel_Body.Tag = DangNhap;
            DangNhap.BringToFront();
            DangNhap.truyenMANV = new frm_DangNhap.MANV(loadMaNV);
            DangNhap.truyenTENNV = new frm_DangNhap.TENNV(loadTenNV);
            DangNhap.truyenMATKHAU = new frm_DangNhap.MATKHAU(loadMatKhau);
            DangNhap.Show();
        }


        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắn chắn muốn thoát không.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void panel_Body_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_DatVe_Click(object sender, EventArgs e)
        {
            frm_DatVe frmDatVe = new frm_DatVe(MaNV);
            OpenChildForm(frmDatVe);
            lbl_Home.Text = btn_DatVe.Text;
        }


        private void btn_DangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                frmHome_Load(sender, e);
                panel_Menu1.Visible = false;
                panel_Menu2.Visible = false;
                lbl_Home.Text = "Đăng Nhập";
            }
        }

        private void btn_QLChuyen_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_QLChuyen());
            lbl_Home.Text = btn_QLChuyen.Text;
        }

        private void btn_QLKH_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_QLKH());
            lbl_Home.Text = btn_QLKH.Text;
        }

        private void btn_QLNV_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_QLNV());
            lbl_Home.Text = btn_QLNV.Text;
        }

        private void btn_QLTX_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_QLTX());
            lbl_Home.Text = btn_QLTX.Text;
        }

        private void btn_QLTuyen_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_QLTuyen());
            lbl_Home.Text = btn_QLTuyen.Text;
        }

        private void btn_DoanhThu_Click(object sender, EventArgs e)
        {
        }

        private void btn_DoiMatKhau_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_DoiMatKhau(MatKhau, MaNV));
            lbl_Home.Text = btn_DoiMatKhau.Text;
        }

        private void btn_TraCuuVe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_TraCuuVe());
            lbl_Home.Text = btn_TraCuuVe.Text;
        }
    }
}
