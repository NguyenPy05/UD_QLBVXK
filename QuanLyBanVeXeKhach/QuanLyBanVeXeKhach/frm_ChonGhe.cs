using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UlinitiTool;

namespace QuanLyBanVeXeKhach
{
    public partial class frm_ChonGhe : Form
    {
        public frm_ChonGhe(int mach, int makh, decimal giaVe,string manv)
        {
            InitializeComponent();
            this.mach = mach;
            this.makh = makh;
            this.giaVe = giaVe;
            this.manv = manv;

            GenerateSeats();
            LoadSeats();
            UpdateTotalPrice();
        }
        private string manv;
        private int mach; // Mã chuyến
        private int makh; // Mã khách hàng
        private decimal giaVe; // Giá vé của chuyến
        private List<int> selectedSeats = new List<int>(); // Danh sách ghế được chọn
        private Dictionary<int, bool> seatStatus = new Dictionary<int, bool>(); // Trạng thái ghế
        DBConnect dBConnect = new DBConnect();
        private void frm_ChonGhe_Load(object sender, EventArgs e)
        {

        }
        private void GenerateSeats()
        {
            // Hiển thị ghế dưới và ẩn ghế trên
            groupBox_GheDuoi.Visible = true;
            groupBox_GheTren.Visible = false;

            // Tầng dưới
            int totalSeats = 30;
            int seatsPerRow = 3;
            int rowsPerFloor = totalSeats / 2 / seatsPerRow;

            int xStart = 10, yStart = 30;
            int btnWidth = 50, btnHeight = 50, margin = 10;

            // Ghế dưới (1 đến 15)
            for (int i = 1; i <= 15; i++)
            {
                Button btn = new Button
                {
                    Text = i.ToString(),
                    Width = btnWidth,
                    Height = btnHeight,
                    Location = new Point(xStart + ((i - 1) % seatsPerRow) * (btnWidth + margin),
                                         yStart + ((i - 1) / seatsPerRow) * (btnHeight + margin)),
                    BackColor = Color.White // Ghế trống
                };
                btn.Click += SeatButton_Click;
                seatStatus.Add(i, false); // Ban đầu ghế chưa đặt
                groupBox_GheDuoi.Controls.Add(btn); // Thêm vào groupbox ghế dưới
            }

            for (int i = 16; i <= 30; i++)
            {
                Button btn = new Button
                {
                    Text = i.ToString(),
                    Width = btnWidth,
                    Height = btnHeight,
                    Location = new Point(xStart + ((i - 16) % seatsPerRow) * (btnWidth + margin),
                                         yStart + ((i - 16) / seatsPerRow) * (btnHeight + margin)),
                    BackColor = Color.White // Ghế trống
                };
                btn.Click += SeatButton_Click;
                seatStatus.Add(i, false); // Ban đầu ghế chưa đặt
                groupBox_GheTren.Controls.Add(btn); // Thêm vào groupbox ghế trên
            }
        }
        private void LoadSeats()
        {
            string query = "SELECT MASOGHE FROM CHITIETVE WHERE MACH = @MACH";
            using (SqlConnection conn = new SqlConnection("Data Source=DESKTOP-3T788PM;Initial Catalog=QL_BANVEXEKHACH;Integrated Security=True;"))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MACH", mach);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int seatNumber = reader.GetInt32(0);
                            seatStatus[seatNumber] = true; // Ghế đã đặt
                                                           // Cập nhật nút ghế trong groupBox_GheDuoi và groupBox_GheTren
                            foreach (Control ctrl in groupBox_GheDuoi.Controls)
                            {
                                if (ctrl is Button btn && btn.Text == seatNumber.ToString())
                                {
                                    btn.BackColor = Color.Gray; // Đánh dấu ghế đã đặt
                                    btn.Enabled = false; // Không cho chọn lại
                                }
                            }
                            foreach (Control ctrl in groupBox_GheTren.Controls)
                            {
                                if (ctrl is Button btn && btn.Text == seatNumber.ToString())
                                {
                                    btn.BackColor = Color.Gray; // Đánh dấu ghế đã đặt
                                    btn.Enabled = false; // Không cho chọn lại
                                }
                            }
                        }
                    }
                }
            }
        }
        private void SeatButton_Click(object sender, EventArgs e)
        {
            Button btnSeat = sender as Button;

            if (btnSeat.BackColor == Color.White) // Ghế trống
            {
                btnSeat.BackColor = Color.DeepSkyBlue; // Chọn ghế
                selectedSeats.Add(int.Parse(btnSeat.Text)); // Thêm ghế vào danh sách
            }
            else if (btnSeat.BackColor == Color.DeepSkyBlue) // Ghế đã chọn
            {
                btnSeat.BackColor = Color.White; // Bỏ chọn
                selectedSeats.Remove(int.Parse(btnSeat.Text)); // Loại bỏ ghế khỏi danh sách
            }

            UpdateTotalPrice(); // Cập nhật tiền tạm tính
        }
        private void UpdateTotalPrice()
        {
            decimal totalPrice = selectedSeats.Count * giaVe;
            lbl_SoGhe.Text = "Ghế đã chọn: " + string.Join(", ", selectedSeats);
            lbl_TamTinh.Text = "Tạm tính: " + totalPrice.ToString("N0") + " VND";
        }

        private void button33_Click(object sender, EventArgs e)
        {
            Console.WriteLine("MAKH:"+makh);
            try
            {
                if (selectedSeats.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn ít nhất một ghế!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (selectedSeats.Count > 5)
                {
                    MessageBox.Show("Số ghế vượt quá mức qui định!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                dBConnect.OpenConnect(); 
                using (SqlTransaction transaction = dBConnect.Conn.BeginTransaction())
                {
                    try
                    {
                        // Thêm vé vào bảng VE
                        string insertVe = @"INSERT INTO VE (MAKH, MANV, THANHTIEN, NGAYMUA) 
                                OUTPUT INSERTED.MAVE
                                VALUES (@MAKH, @MANV, @THANHTIEN, GETDATE())";

                        SqlCommand cmdVe = new SqlCommand(insertVe, dBConnect.Conn, transaction);
                        cmdVe.Parameters.AddWithValue("@MAKH", makh);
                        cmdVe.Parameters.AddWithValue("@MANV", manv); // Giả sử mã nhân viên là 1
                        cmdVe.Parameters.AddWithValue("@THANHTIEN", selectedSeats.Count * giaVe);
                        int mave = (int)cmdVe.ExecuteScalar();

                        // Thêm chi tiết vé và cập nhật trạng thái ghế
                        foreach (int seat in selectedSeats)
                        {
                            string insertChiTietVe = @"INSERT INTO CHITIETVE (MAVE, MACH, MASOGHE, TRANGTHAIGHE) 
                                           VALUES (@MAVE, @MACH, @MASOGHE, 1)";
                            SqlCommand cmdChiTietVe = new SqlCommand(insertChiTietVe, dBConnect.Conn, transaction);
                            cmdChiTietVe.Parameters.AddWithValue("@MAVE", mave);
                            cmdChiTietVe.Parameters.AddWithValue("@MACH", mach);
                            cmdChiTietVe.Parameters.AddWithValue("@MASOGHE", seat);
                            cmdChiTietVe.ExecuteNonQuery();

                        }
                        transaction.Commit();
                        MessageBox.Show("Đặt vé thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Lỗi trong quá trình đặt vé: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        dBConnect.CloseConnect();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_TangDuoi_Click(object sender, EventArgs e)
        {
            groupBox_GheDuoi.Visible = true;
            groupBox_GheTren.Visible = false;
        }

        private void btn_TangTren_Click(object sender, EventArgs e)
        {
            groupBox_GheDuoi.Visible = false;
            groupBox_GheTren.Visible = true;
        }
    }
}
