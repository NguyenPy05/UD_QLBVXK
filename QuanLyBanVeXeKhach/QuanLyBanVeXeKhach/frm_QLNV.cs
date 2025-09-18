using BLL;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanVeXeKhach
{
    public partial class frm_QLNV : Form
    {
        NhanVien_BLL nvBLL = new NhanVien_BLL();
        public frm_QLNV()
        {
            InitializeComponent();
            string[] Vaitro = { "Nhân Viên", "Quản lý" };
            string[] CaLamViec = { "Ca sáng", "Ca tối", "Ca hành chính" };
            cmb_VaiTro.Items.AddRange(Vaitro);
            cmb_CaLamViec.Items.AddRange(CaLamViec);
        }
        public void load_NV()
        {
            // Hiển thị mật khẩu dưới dạng '****'
            string hiddenPassword = "******";

            listView1.Items.Clear();
            List<NhanVien_DTO> ds = nvBLL.get_ds_nv();
            foreach (NhanVien_DTO kh in ds)
            {
                string[] itm = { kh.MaNV, kh.TenNV, kh.SDT, kh.Email, kh.CaLamViec, kh.Luong.ToString(), hiddenPassword, kh.VaiTro };
                ListViewItem item = new ListViewItem(itm);
                item.SubItems[6].Tag = kh.Password;
                listView1.Items.Add(item);
            }
        }

        private void frm_QLNV_Load(object sender, EventArgs e)
        {
            cmb_VaiTro.SelectedIndex = -1;
            cmb_CaLamViec.SelectedIndex = -1;
            load_NV();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (ListViewItem item in listView1.SelectedItems)
            {
                txt_MaNV.Text = item.SubItems[0].Text;
                txt_MaNV.Enabled = false;
                txt_MatKhau.Enabled = false;
                txt_Hoten.Text = item.SubItems[1].Text;
                cmb_VaiTro.Text = item.SubItems[7].Text;
                txt_SoDienThoai.Text = item.SubItems[2].Text;
                txt_Email.Text = item.SubItems[3].Text;
                cmb_CaLamViec.Text = item.SubItems[4].Text;
                txt_MatKhau.Text = item.SubItems[6].Tag.ToString();
                txt_Luong.Text = item.SubItems[5].Text;
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_Hoten.Text) ||
                string.IsNullOrWhiteSpace(txt_SoDienThoai.Text) ||
                string.IsNullOrWhiteSpace(txt_Email.Text) ||
                string.IsNullOrWhiteSpace(cmb_CaLamViec.Text) ||
                string.IsNullOrWhiteSpace(txt_Luong.Text) ||
                string.IsNullOrWhiteSpace(txt_MatKhau.Text) ||
                string.IsNullOrWhiteSpace(cmb_VaiTro.Text)
                )
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!float.TryParse(txt_Luong.Text, out float luong) || luong < 0)
            {
                MessageBox.Show("Lương phải là một số dương.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!txt_Email.Text.Contains("@"))
            {
                MessageBox.Show("Email không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NhanVien_DTO tmp = new NhanVien_DTO(txt_MaNV.Text,txt_Hoten.Text, txt_SoDienThoai.Text, txt_Email.Text,cmb_CaLamViec.Text, luong, txt_MatKhau.Text, cmb_VaiTro.Text);
            if (nvBLL.Them_NV(tmp))
            {
                MessageBox.Show("Thêm thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                load_NV();
            }
            else
            {
                MessageBox.Show("Thêm thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            txt_MaNV.Clear();
            txt_Hoten.Clear();
            txt_Email.Clear();
            txt_SoDienThoai.Clear();
            txt_MatKhau.Clear();
            cmb_CaLamViec.SelectedIndex = -1;
            cmb_VaiTro.SelectedIndex = -1;
            txt_Luong.Clear();
            txt_MatKhau.Enabled = true;
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_MaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.No)
            {
                return;
            }
            NhanVien_DTO tmp = new NhanVien_DTO(txt_MaNV.Text, txt_Hoten.Text, txt_SoDienThoai.Text, txt_Email.Text, cmb_CaLamViec.Text, float.Parse(txt_Luong.Text), txt_MatKhau.Text, cmb_VaiTro.Text);
            if (nvBLL.Xoa_NV(tmp))
            {
                MessageBox.Show("Xóa thành công");
                load_NV();
            }
            else
            {
                MessageBox.Show("Xóa Thất bại");
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_Hoten.Text) ||
                string.IsNullOrWhiteSpace(txt_SoDienThoai.Text) ||
                string.IsNullOrWhiteSpace(txt_Email.Text) ||
                string.IsNullOrWhiteSpace(cmb_CaLamViec.Text) ||
                string.IsNullOrWhiteSpace(txt_Luong.Text) ||
                string.IsNullOrWhiteSpace(txt_MatKhau.Text) ||
                string.IsNullOrWhiteSpace(cmb_VaiTro.Text)
                )
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }
            if (!float.TryParse(txt_Luong.Text, out float luong) || luong < 0)
            {
                MessageBox.Show("Lương phải là một số dương.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!txt_Email.Text.Contains("@"))
            {
                MessageBox.Show("Email không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NhanVien_DTO tmp = new NhanVien_DTO(txt_MaNV.Text, txt_Hoten.Text, txt_SoDienThoai.Text, txt_Email.Text, cmb_CaLamViec.Text, float.Parse(txt_Luong.Text), txt_MatKhau.Text, cmb_VaiTro.Text);
            if (nvBLL.Sua_NV(tmp))
            {

                MessageBox.Show("Cập nhật thành công");
                load_NV();

            }
            else
            {
                MessageBox.Show("Cập nhật thất bại");
            }
        }

        private void txt_SoDienThoai_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập số và điều hướng (Backspace, Delete)
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txt_SoDienThoai_TextChanged(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;

            // Kiểm tra nếu độ dài vượt quá 11 ký tự thì cắt bớt
            if (txt.Text.Length > 11)
            {
                txt.Text = txt.Text.Substring(0, 11);
                txt.SelectionStart = txt.Text.Length; // Đặt lại con trỏ cuối chuỗi
            }
        }

        private void txt_SoDienThoai_Leave(object sender, EventArgs e)
        {
            string pattern = @"^(0[3|5|7|8|9])\d{8}$"; // Định dạng số điện thoại

            if (!Regex.IsMatch(txt_SoDienThoai.Text, pattern))
            {
                MessageBox.Show("Số điện thoại không hợp lệ. Vui lòng nhập số điện thoại hợp lệ.",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_SoDienThoai.Focus();
            }
        }
    }
}
