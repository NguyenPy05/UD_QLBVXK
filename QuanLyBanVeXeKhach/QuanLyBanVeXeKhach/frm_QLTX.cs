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
    public partial class frm_QLTX : Form
    {
        public frm_QLTX()
        {
            InitializeComponent();
            string[] BangLai = { "B1", "B2", "C", "D", "E", "F" };
            cmb_BangLai.Items.AddRange(BangLai);
        }
        DBConnect dBConnect = new DBConnect();
        TaiXe_BLL txBLL = new TaiXe_BLL();
        public void load_TX()
        {
            listView1.Items.Clear();
            List<TaiXe_DTO> ds = txBLL.get_ds_tx();
            foreach (TaiXe_DTO kh in ds)
            {
                string[] itm = { kh.MaTX, kh.HoTenTX, kh.SDT, kh.BangLai };
                ListViewItem item = new ListViewItem(itm);
                listView1.Items.Add(item);
            }
        }

        private void frm_QLTX_Load(object sender, EventArgs e)
        {
            load_TX();
            cmb_BangLai.SelectedIndex = -1;
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (ListViewItem item in listView1.SelectedItems)
            {
                txt_MaTX.Text = item.SubItems[0].Text;
                txt_MaTX.Enabled = false;
                txt_HoTen.Text = item.SubItems[1].Text;
                txt_SDT.Text = item.SubItems[2].Text;
                cmb_BangLai.Text = item.SubItems[3].Text;
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (txt_HoTen.Text.Length > 0 && txt_SDT.Text.Length > 0 && cmb_BangLai.Text.Length > 0)
            {
                string soDienThoai = txt_SDT.Text;

                // Kiểm tra xem số điện thoại đã tồn tại trong cơ sở dữ liệu chưa
                string checkSql = $@"SELECT COUNT(*) FROM TAIXE WHERE SDT = '{soDienThoai}'";

                int count = (int)dBConnect.getExecuteScalar(checkSql);

                if (count > 0)
                {
                    MessageBox.Show("Số điện thoại này đã tồn tại trong hệ thống. Vui lòng kiểm tra lại.","Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                TaiXe_DTO tmp = new TaiXe_DTO(txt_MaTX.Text, txt_HoTen.Text, soDienThoai, cmb_BangLai.Text);

                if (txBLL.insertTX(tmp))
                {
                    load_TX();
                    MessageBox.Show("Thêm tài xế thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Thêm thất bại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                TaiXe_DTO tmp = new TaiXe_DTO(txt_MaTX.Text, txt_HoTen.Text, txt_SDT.Text, cmb_BangLai.Text);

                int maTaiXe = int.Parse(txt_MaTX.Text);

                string checkSql = $@"SELECT COUNT(*) FROM CHUYENXE WHERE MATX = {maTaiXe}";

                int chuyensXeCount = (int)dBConnect.getExecuteScalar(checkSql);

                if (chuyensXeCount > 0)
                {
                    // Nếu tài xế đã đảm nhiệm chuyến xe, không cho phép xóa
                    MessageBox.Show("Không thể xóa tài xế vì tài xế này đang đảm nhiệm chuyến xe!","Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                {
                    if (txBLL.xoa_TX(tmp))
                    {
                        load_TX();
                        MessageBox.Show("Xóa tài xế thành công!","Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Xóa tài xế thất bại!","Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Chọn tài xế cần xóa");
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (txt_HoTen.Text.Length > 0 && txt_SDT.Text.Length > 0 && cmb_BangLai.Text.Length > 0)
            {
                string soDienThoaiMoi = txt_SDT.Text;
                int maTaiXe = int.Parse(txt_MaTX.Text);

                // Kiểm tra xem số điện thoại có thay đổi hay không
                string checkSql = $@"SELECT COUNT(*) FROM TAIXE WHERE SDT = '{soDienThoaiMoi}' AND MATX != {maTaiXe}";

                int count = (int)dBConnect.getExecuteScalar(checkSql);

                if (count > 0)
                {
                    MessageBox.Show("Số điện thoại này đã tồn tại trong hệ thống. Vui lòng kiểm tra lại.","Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                TaiXe_DTO tmp = new TaiXe_DTO(txt_MaTX.Text, txt_HoTen.Text, txt_SDT.Text, cmb_BangLai.Text);
                string soDienThoai = txt_SDT.Text;

                if (txBLL.sua_TX(tmp))
                {
                    load_TX();
                    MessageBox.Show("Cập nhật thông tin thành công");
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại");
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
            }
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            txt_MaTX.Clear();
            txt_HoTen.Clear();
            txt_SDT.Clear();
            cmb_BangLai.SelectedIndex = -1;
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
