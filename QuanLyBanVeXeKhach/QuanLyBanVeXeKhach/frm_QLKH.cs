using BLL;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using UlinitiTool;
namespace QuanLyBanVeXeKhach
{
    public partial class frm_QLKH : Form
    {
        public frm_QLKH()
        {
            InitializeComponent();
        }
        KhachHang_BLL khBLL = new KhachHang_BLL();
        DBConnect DBConnect = new DBConnect();
        public void load_KH()
        {
            listView1.Items.Clear();
            List<KhachHang_DTO> ds = khBLL.get_ds_KH();
            foreach (KhachHang_DTO kh in ds)
            {
                string[] itm = { kh.MaKH, kh.HoTenKH, kh.SDT, kh.Email };
                ListViewItem item = new ListViewItem(itm);
                listView1.Items.Add(item);
            }
        }
        private void frm_QLKH_Load(object sender, EventArgs e)
        {
            load_KH();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (ListViewItem item in listView1.SelectedItems)
            {
                txt_MaKH.Text = item.SubItems[0].Text;
                txt_MaKH.Enabled = false;
                txt_Hoten.Text = item.SubItems[1].Text;
                txt_SDT.Text = item.SubItems[2].Text;
                txt_Email.Text = item.SubItems[3].Text;
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            if ( txt_Hoten.Text.Length > 0 && txt_SDT.Text.Length > 0 && txt_Email.Text.Length > 0)
            {
                string soDienThoai = txt_SDT.Text;

                // Kiểm tra số điện thoại đã tồn tại trong cơ sở dữ liệu chưa
                string checkSql = $"SELECT COUNT(*) FROM KHACHHANG WHERE SDT = '{soDienThoai}'";
                int count = (int)DBConnect.getExecuteScalar(checkSql);

                if (count > 0)
                {
                    // Nếu số điện thoại đã tồn tại
                    MessageBox.Show("Số điện thoại này đã được đăng ký. Vui lòng sử dụng số điện thoại khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!txt_Email.Text.Contains("@"))
                {
                    MessageBox.Show("Email không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                KhachHang_DTO tmp = new KhachHang_DTO(txt_MaKH.Text, txt_Hoten.Text, txt_Email.Text, txt_SDT.Text);
                if (khBLL.insertKH(tmp))
                {
                    load_KH();
                    MessageBox.Show("Thêm Khách hành thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Thêm khách hàng thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng không để trống thông tin");
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (txt_MaKH.Text.Length > 0 && txt_Hoten.Text.Length > 0 && txt_SDT.Text.Length > 0 && txt_Email.Text.Length > 0)
            {
                string soDienThoaiMoi = txt_SDT.Text;
                int maTaiXe = int.Parse(txt_MaKH.Text);
                // Kiểm tra xem số điện thoại có thay đổi hay không
                string checkSql = $@"SELECT COUNT(*) FROM TAIXE WHERE SDT = '{soDienThoaiMoi}' AND MATX != {maTaiXe}";

                int count = (int)DBConnect.getExecuteScalar(checkSql);

                if (count > 0)
                {
                    MessageBox.Show("Số điện thoại này đã tồn tại trong hệ thống. Vui lòng kiểm tra lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!txt_Email.Text.Contains("@"))
                {
                    MessageBox.Show("Email không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                KhachHang_DTO tmp = new KhachHang_DTO(txt_MaKH.Text, txt_Hoten.Text, txt_SDT.Text, txt_Email.Text);
                if (khBLL.sua_KH(tmp))
                {
                    load_KH();
                    MessageBox.Show("Cập nhật thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại,", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng không để trống thông tin", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                string maKH = txt_MaKH.Text;

                // Kiểm tra xem khách hàng đã đặt vé chưa
                string checkSql = $"SELECT COUNT(*) FROM VE WHERE MAKH = {maKH}";
                int count = (int)DBConnect.getExecuteScalar(checkSql);

                if (count > 0)
                {
                    MessageBox.Show("Khách hàng này đã đặt vé, không thể xóa thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                KhachHang_DTO tmp = new KhachHang_DTO(txt_MaKH.Text, txt_Hoten.Text, txt_Email.Text, txt_SDT.Text);
                if (khBLL.xoa_KH(tmp))
                {
                    load_KH();
                    MessageBox.Show("Xóa thành công", "Thông báo", MessageBoxButtons.OK,MessageBoxIcon.Information);
                    btn_TaiLaiDS_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("Xóa thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn Khách hàng cần xóa");
            }
        }

        private void btn_TaiLaiDS_Click(object sender, EventArgs e)
        {
            txt_MaKH.Clear();
            txt_Hoten.Clear();
            txt_SDT.Clear();
            txt_Email.Clear();
        }

        private void txt_SDT_TextChanged(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;

            // Kiểm tra nếu độ dài vượt quá 11 ký tự thì cắt bớt
            if (txt.Text.Length > 11)
            {
                txt.Text = txt.Text.Substring(0, 11);
                txt.SelectionStart = txt.Text.Length; // Đặt lại con trỏ cuối chuỗi
            }
        }

        private void txt_SDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập số và điều hướng (Backspace, Delete)
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txt_SDT_Leave(object sender, EventArgs e)
        {
            string pattern = @"^(0[3|5|7|8|9])\d{8}$"; // Định dạng số điện thoại

            if (!Regex.IsMatch(txt_SDT.Text, pattern))
            {
                MessageBox.Show("Số điện thoại không hợp lệ. Vui lòng nhập số điện thoại hợp lệ.",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_SDT.Focus();
            }
        }
    }
}
