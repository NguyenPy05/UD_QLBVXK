using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UlinitiTool;

namespace QuanLyBanVeXeKhach
{
    public partial class frm_TraCuuVe : Form
    {
        public frm_TraCuuVe()
        {
            InitializeComponent();
        }
        DBConnect db = new DBConnect();
        DataTable dt_dulieu = new DataTable();
        private void frm_TraCuuVe_Load(object sender, EventArgs e)
        {
            Load_Tuyen();
            LoadSDT();
        }
        private void Load_Tuyen()
        {
            string sql = "SELECT * FROM TUYENXE";
            dt_dulieu = db.GetDataTable(sql); 
            cmb_TenTuyen.DataSource = dt_dulieu;
            cmb_TenTuyen.DisplayMember = "TENTUYEN";
            cmb_TenTuyen.ValueMember = "MATUYEN";
            cmb_TenTuyen.SelectedIndex = -1;
        }

        private void LoadSDT()
        {
            string sql = "SELECT DISTINCT SDT FROM KHACHHANG";
            dt_dulieu = db.GetDataTable(sql);
            cmb_SDT.DataSource = dt_dulieu;
            cmb_SDT.DisplayMember = "SDT";
            cmb_SDT.ValueMember = "SDT";
            cmb_SDT.SelectedIndex = -1;
        }

        private void btn_TraCuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmb_SDT.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string soDienThoai = cmb_SDT.Text;
            string maTuyen = cmb_TenTuyen.SelectedValue?.ToString();
            string ngayDi = dateTimePicker1.Value.ToString("yyyy-MM-dd");

            // Xây dựng câu lệnh SQL với các điều kiện
            string sql = $@"
                            SELECT 
                                VE.MAVE,
                                KHACHHANG.HOTENKH AS TenKhachHang,
                                TUYENXE.TENTUYEN AS TenChuyen,
                                STRING_AGG(CAST(CHITIETVE.MASOGHE AS NVARCHAR), ', ') AS GheDaDat,
                                CHUYENXE.NGAYKHOIHANH AS NgayKhoiHanh,
                                CHUYENXE.THOIGIANKHOIHANH AS GioKhoiHanh,
                                VE.THANHTIEN AS ThanhTien
                            FROM 
                                VE
                            INNER JOIN KHACHHANG ON VE.MAKH = KHACHHANG.MAKH
                            INNER JOIN CHITIETVE ON VE.MAVE = CHITIETVE.MAVE
                            INNER JOIN CHUYENXE ON CHITIETVE.MACH = CHUYENXE.MACH
                            INNER JOIN TUYENXE ON CHUYENXE.MATUYEN = TUYENXE.MATUYEN
                            WHERE 
                                KHACHHANG.SDT = '{soDienThoai}'
                                {(string.IsNullOrEmpty(maTuyen) ? "" : $"AND TUYENXE.MATUYEN = {maTuyen}")}
                                {(string.IsNullOrEmpty(ngayDi) ? "" : $"AND CHUYENXE.NGAYKHOIHANH = '{ngayDi}'")}
                            GROUP BY 
                                VE.MAVE, KHACHHANG.HOTENKH, TUYENXE.TENTUYEN, CHUYENXE.NGAYKHOIHANH, CHUYENXE.THOIGIANKHOIHANH, VE.THANHTIEN;";
            try
            {
                dt_dulieu = db.GetDataTable(sql);
                if (dt_dulieu.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy vé nào với các tiêu chí đã nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    dataGridView1.DataSource = dt_dulieu;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi truy vấn dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btn_HuyVe_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn vé cần hủy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maVe = dataGridView1.SelectedRows[0].Cells["MAVE"].Value.ToString();
            DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn hủy vé {maVe} không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string sqlDeleteChiTietVe = $"DELETE FROM CHITIETVE WHERE MAVE = '{maVe}'";
                int rowsAffectedChiTietVe = db.getExecuteNonQuery(sqlDeleteChiTietVe);

                if (rowsAffectedChiTietVe > 0)
                {
                    string sqlDeleteVe = $"DELETE FROM VE WHERE MAVE = '{maVe}'";
                    int rowsAffectedVe = db.getExecuteNonQuery(sqlDeleteVe);

                    if (rowsAffectedVe > 0)
                    {
                        MessageBox.Show("Hủy vé thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Không thể hủy vé. Vui lòng thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Không thể xóa chi tiết vé. Vui lòng thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                btn_TraCuu_Click(sender, e);
            }
        }

        private void cmb_TenTuyen_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có dòng nào được chọn trong DataGridView không
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn vé cần xem!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy mã vé từ dòng được chọn
            string maVe = dataGridView1.SelectedRows[0].Cells["MAVE"].Value.ToString();

            // Mở form Xem vé và truyền mã vé vào form đó
            frm_XuatVe frmXuatVe = new frm_XuatVe(maVe);
            frmXuatVe.Show();
        }
    }
}
