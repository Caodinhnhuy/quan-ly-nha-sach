using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;
using System.Linq;

namespace QL_NhaSach
{
    public partial class frmThongKe : Form
    {
        private string connectionString = "Data Source=LAPTOP-QCUBM72S;database=QL_NhaSach;Integrated Security=True";
        public frmThongKe()
        {
            InitializeComponent();
            this.Size = new Size(950, 500);
            InitializeComboBoxes();
            LoadTop10SachBanChayAllTime();
            this.btn_doanhthu.Click += new EventHandler(btnDoanhThu_Click);
        }

        //---------------------- Khởi tạo ComboBox ----------------------
        private void InitializeComboBoxes()
        {
            // Khởi tạo tháng và năm cho ComboBoxes
            for (int i = 1; i <= 12; i++)
            {
                cbb_thangtheongay.Items.Add("Tháng " + i); //combobox chọn tháng của Báo cáo theo ngày
                cbb_sachbanchaythang.Items.Add("Tháng " + i); //combobox chọn tháng của Sách bán chạy
            }
            int y = DateTime.Now.Year;
            for (int year = 2015; year <= y; year++)
            {
                cbb_namtheongay.Items.Add(year); //combobox chọn năm của Báo cáo theo ngày
                cbb_namthuchi.Items.Add("Năm " + year); //combobox chọn năm của Báo cáo thu chi
                cbb_sachbanchaynam.Items.Add(year); //combobox chọn năm của Sách bán chạy
            }

            // Xử lý sự kiện khi chọn tháng/năm
            cbb_sachbanchaythang.SelectedIndexChanged += ComboBoxSachBanChay_SelectedIndexChanged;
            cbb_sachbanchaynam.SelectedIndexChanged += ComboBoxSachBanChay_SelectedIndexChanged;
        }

        //---------------------- Nút bấm DoanhThu trong Báo cáo theo ngày ----------------------
        private void btnDoanhThu_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbb_thangtheongay.SelectedItem == null || cbb_namtheongay.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn tháng và năm!!!");
                    return;
                }

                int selectedMonth = cbb_thangtheongay.SelectedIndex + 1; // 1-based month index
                int selectedYear = (int)cbb_namtheongay.SelectedItem;

                
                GenerateRevenueReport(selectedMonth, selectedYear);

                // Check if any panels were added
                if (flp_baocaotheongay.Controls.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu trong tháng và năm này");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        //---------------------- Nút bấm Hiển thị hóa đơn theo Báo cáo hóa đơn ----------------------
        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            DateTime startDate = dtp_batdau.Value.Date;
            DateTime endDate = dtp_ketthuc.Value.Date.AddDays(1).AddSeconds(-1);
            LoadHoaDonData(startDate, endDate);
        }

        private void GenerateRevenueReport(int? month, int? year)
        {
            try
            {
                flp_baocaotheongay.AutoScroll = true;
                flp_baocaotheongay.VerticalScroll.Visible = true;
                flp_baocaotheongay.HorizontalScroll.Visible = false;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT 
                    d.MAHD AS MaHoaDon,
                    d.NGAYBAN AS NgayBan,
                    d.TENKH AS TenKhachHang,
                    SUM(ct.SOLUONG) AS TongSoLuong,
                    SUM(ct.THANHTIEN) AS TongTien
                FROM 
                    HOADON d
                    JOIN CHITIETHD ct ON d.MAHD = ct.MAHD
                WHERE 
                    MONTH(d.NGAYBAN) = @Thang AND YEAR(d.NGAYBAN) = @Nam
                GROUP BY 
                    d.MAHD, d.NGAYBAN, d.TENKH
                ORDER BY 
                    d.NGAYBAN
            ";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Thang", month ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Nam", year ?? (object)DBNull.Value);

                    flp_baocaotheongay.Controls.Clear(); // Clear existing controls

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        bool hasData = false;
                        while (reader.Read())
                        {
                            hasData = true;
                            string maHD = reader["MaHoaDon"].ToString();
                            DateTime ngayBan = Convert.ToDateTime(reader["NgayBan"]);
                            string tenKhachHang = reader["TenKhachHang"].ToString();
                            int tongSoLuong = Convert.ToInt32(reader["TongSoLuong"]);
                            decimal tongTien = Convert.ToDecimal(reader["TongTien"]);

                            Panel panel = CreatePanelForInvoice(maHD, ngayBan, tenKhachHang, tongSoLuong, tongTien);
                            flp_baocaotheongay.Controls.Add(panel);
                        }

                        if (!hasData)
                        {
                            MessageBox.Show("Không có dữ liệu cho tháng và năm đã chọn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tạo báo cáo doanh thu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine($"Chi tiết lỗi: {ex}");
            }
        }

        private Panel CreatePanelForInvoice(string maHD, DateTime ngayBan, string tenKhachHang, int tongSoLuong, decimal tongTien)
        {
            Panel panel = new Panel
            {
                Size = new Size(400, 250),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10),
                BackColor = Color.WhiteSmoke
            };

            // Mã đơn hàng
            Label lblMaDonHang = new Label
            {
                Text = "Mã ĐH: " + maHD,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 51, 102),
                Location = new Point(10, 10),
                AutoSize = true
            };

            // Ngày lập
            Label lblNgayLap = new Label
            {
                Text = "Ngày: " + ngayBan.ToString("dd/MM/yyyy"),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.Black,
                Location = new Point(10, 50),
                AutoSize = true
            };

            // Tên khách hàng
            Label lblTenKhachHang = new Label
            {
                Text = "Khách hàng: " + (string.IsNullOrEmpty(tenKhachHang) ? "Khách vãng lai" : tenKhachHang),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.Black,
                Location = new Point(10, 80),
                AutoSize = true,
                MaximumSize = new Size(380, 0)
            };

            // Tổng số lượng
            Label lblTongSoLuong = new Label
            {
                Text = "Tổng SL: " + tongSoLuong.ToString(),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.Black,
                Location = new Point(10, 110),
                AutoSize = true
            };

            // Tổng tiền
            Label lblTongTien = new Label
            {
                Text = "Tổng tiền: " + tongTien.ToString("N0") + " VNĐ",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(220, 20, 60),
                Location = new Point(10, 160),
                AutoSize = true
            };

            // Chi tiết button
            Button btnChiTiet = new Button
            {
                Text = "Chi tiết",
                Location = new Point(panel.Width - 160, panel.Height - 50),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnChiTiet.FlatAppearance.BorderColor = Color.FromArgb(0, 120, 215);
            btnChiTiet.Click += delegate (object sender, EventArgs e)
            {
                ShowInvoiceDetails(maHD);
            };

            // Gắn các thành phần vào panel
            panel.Controls.Add(lblMaDonHang);
            panel.Controls.Add(lblNgayLap);
            panel.Controls.Add(lblTenKhachHang);
            panel.Controls.Add(lblTongSoLuong);
            panel.Controls.Add(lblTongTien);
            panel.Controls.Add(btnChiTiet);

            return panel;
        }

        private void ShowInvoiceDetails(string maHD)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT 
                    s.TENSACH AS 'Tên Sách',
                    ct.SOLUONG AS 'Số Lượng',
                    ct.THANHTIEN AS 'Thành Tiền'
                FROM 
                    CHITIETHD ct
                    JOIN SACH s ON ct.MASACH = s.MASACH
                WHERE 
                    ct.MAHD = @MaHoaDon";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaHoaDon", maHD);

                    DataTable dt = new DataTable();
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Không tìm thấy chi tiết đơn hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Create and show a details form
                    Form detailsForm = new Form
                    {
                        Text = "Chi tiết đơn hàng " + maHD,
                        Size = new Size(700, 500),
                        StartPosition = FormStartPosition.CenterScreen
                    };

                    DataGridView dgv = new DataGridView
                    {
                        Dock = DockStyle.Fill,
                        DataSource = dt
                    };

                    // Customize DataGridView appearance
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 120, 215);
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv.ColumnHeadersHeight = 60;

                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgv.RowTemplate.Height = 40;

                    // Format Thành Tiền column
                    if (dgv.Columns.Contains("Thành Tiền"))
                    {
                        dgv.Columns["Thành Tiền"].DefaultCellStyle.Format = "N0";
                        dgv.Columns["Thành Tiền"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }

                    detailsForm.Controls.Add(dgv);
                    detailsForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi hiển thị chi tiết đơn hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine($"Chi tiết lỗi: {ex}");
            }
        }

        //---------------------- Báo cáo hóa đơn ----------------------
        private void LoadHoaDonData(DateTime startDate, DateTime endDate)
        {
            string query = @"
    SELECT CT.MAHD as [Mã hóa đơn], S.TENSACH as [Tên sách], HD.NGAYBAN as [Ngày bán], 
           CT.SOLUONG as [Số lượng], CT.THANHTIEN as [Tổng tiền]
    FROM CHITIETHD CT
    JOIN SACH S ON CT.MASACH = S.MASACH
    JOIN HOADON HD ON CT.MAHD = HD.MAHD
    WHERE HD.NGAYBAN >= @startDate AND HD.NGAYBAN <= @endDate";
            

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@startDate", startDate);
                cmd.Parameters.AddWithValue("@endDate", endDate);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();

                conn.Open();
                adapter.Fill(dataTable);
                conn.Close();

                dtgv_hoadon.DataSource = dataTable;
                dtgv_hoadon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Bắt đầu tùy chỉnh giao diện DataGridView
                dtgv_hoadon.BorderStyle = BorderStyle.None; // Loại bỏ viền
                dtgv_hoadon.BackgroundColor = Color.FromArgb(245, 245, 245); // Màu nền nhạt
                dtgv_hoadon.DefaultCellStyle.BackColor = Color.White; // Màu nền cho các ô
                dtgv_hoadon.DefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64); // Màu chữ xám đậm

                // Hiệu ứng hover
                dtgv_hoadon.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 224, 224); // Màu nền khi hover
                dtgv_hoadon.DefaultCellStyle.SelectionForeColor = Color.Black; // Màu chữ khi hover

                // Tùy chỉnh Header
                dtgv_hoadon.EnableHeadersVisualStyles = false;
                dtgv_hoadon.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 144, 255); // Xanh dương nhạt cho header
                dtgv_hoadon.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; // Chữ trắng trên header
                dtgv_hoadon.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold); // Font hiện đại cho header
                dtgv_hoadon.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; // Căn giữa chữ trong header
                dtgv_hoadon.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 5, 0, 5); // Padding cho header

                // Hiệu ứng bóng mờ cho header
                dtgv_hoadon.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(65, 105, 225); // Xanh dương đậm khi chọn
                dtgv_hoadon.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Raised; // Bóng mờ nhẹ cho header
                // Thiết lập độ cao cho header column
                dtgv_hoadon.ColumnHeadersHeight = 60; // Đặt chiều cao tiêu đề cột, tùy ý chỉnh giá trị 50

                // Màu nền xen kẽ cho các hàng
                dtgv_hoadon.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240); // Màu nền nhạt cho hàng xen kẽ
                dtgv_hoadon.RowsDefaultCellStyle.BackColor = Color.White; // Màu nền trắng cho hàng chính
                foreach (DataGridViewRow row in dtgv_hoadon.Rows)
                {
                    row.Height = 60;
                }

                // Cho phép cuộn chuột nếu nội dung dài
                dtgv_hoadon.ScrollBars = ScrollBars.Both; // Hiển thị thanh cuộn cả ngang và dọc
                // Căn chỉnh các cột liên quan đến số liệu
                foreach (string column in new[] { "Số lượng", "Tổng tiền" })
                {
                    dtgv_hoadon.Columns[column].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; // Căn phải cho số liệu
                    dtgv_hoadon.Columns[column].DefaultCellStyle.Padding = new Padding(0, 5, 5, 5); // Padding phải cho các cột số
                }
            }
        }


        //---------------------- Báo cáo thu chi ----------------------
        private void comboBoxNamThuChi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbb_namthuchi.SelectedItem != null)
            {
                string selectedItem = cbb_namthuchi.SelectedItem.ToString();
                string[] parts = selectedItem.Split(' ');
                int selectedYear;
                if (parts.Length == 2 && int.TryParse(parts[1], out selectedYear))
                {
                    LoadDataForYear(selectedYear);
                }
            }
        }

        private void LoadDataForYear(int year)
        {
            string query = @"
    WITH BanSach AS (
    SELECT 
        MONTH(HD.NGAYBAN) as Thang,
        SUM(CT.SOLUONG) as SoSachBan,
        SUM(CT.THANHTIEN) as TienBanSach,
        0 as TienNhapSach,  -- You'll need to calculate this based on your inventory purchases
        0 as LuongNhanVien  -- You'll need to calculate this from employee salary data
    FROM CHITIETHD CT
    JOIN HOADON HD ON CT.MAHD = HD.MAHD
    WHERE YEAR(HD.NGAYBAN) = @Year
    GROUP BY MONTH(HD.NGAYBAN)
)
SELECT 
    BS.Thang as [Tháng],
    ISNULL(BS.SoSachBan, 0) as [Số sách bán],
    ISNULL(BS.TienBanSach, 0) as [Tiền bán sách],
    ISNULL(BS.TienNhapSach, 0) as [Tiền nhập sách],
    ISNULL(BS.LuongNhanVien, 0) as [Lương nhân viên],
    ISNULL(BS.TienBanSach, 0) - ISNULL(BS.TienNhapSach, 0) - ISNULL(BS.LuongNhanVien, 0) as [Lợi nhuận]
FROM BanSach BS
ORDER BY [Tháng]";


            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Year", year);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    if (dataTable.Rows.Count == 0)
                    {
                        MessageBox.Show("Không có dữ liệu cho năm này.");
                        return;
                    }

                    dgv_baocaothuchi.DataSource = dataTable;
                    dgv_baocaothuchi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    // Thêm đoạn code format columns ngay tại đây
                    string[] columnsToFormat = { "Tiền bán sách", "Tiền nhập sách", "Lương nhân viên", "Lợi nhuận" };
                    foreach (string column in columnsToFormat)
                    {
                        dgv_baocaothuchi.Columns[column].DefaultCellStyle.Format = "N0";
                        dgv_baocaothuchi.Columns[column].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        dgv_baocaothuchi.Columns[column].DefaultCellStyle.Padding = new Padding(0, 5, 5, 5);
                    }

                    // Định dạng cột tiền tệ
                    // Only format columns that exist in the query result
                    dgv_baocaothuchi.Columns["Tiền bán sách"].DefaultCellStyle.Format = "N0";
                    dgv_baocaothuchi.Columns["Lợi nhuận"].DefaultCellStyle.Format = "N0";

                    // Giao diện phẳng và hiện đại
                    dgv_baocaothuchi.BorderStyle = BorderStyle.None; // Loại bỏ viền
                    dgv_baocaothuchi.BackgroundColor = Color.FromArgb(245, 245, 245); // Màu nền nhạt hiện đại
                    dgv_baocaothuchi.DefaultCellStyle.BackColor = Color.White;
                    dgv_baocaothuchi.DefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64); // Màu chữ tối vừa phải

                    // Hiệu ứng hover
                    dgv_baocaothuchi.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 224, 224); // Màu nền nhạt khi hover
                    dgv_baocaothuchi.DefaultCellStyle.SelectionForeColor = Color.Black; // Màu chữ đen khi hover

                    // Tuỳ chỉnh Header
                    dgv_baocaothuchi.EnableHeadersVisualStyles = false;
                    dgv_baocaothuchi.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 144, 255); // Màu xanh dương nhạt
                    dgv_baocaothuchi.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv_baocaothuchi.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    dgv_baocaothuchi.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgv_baocaothuchi.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 5, 0, 5);

                    // Hiệu ứng bóng mờ nhẹ cho tiêu đề
                    dgv_baocaothuchi.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(65, 105, 225);
                    dgv_baocaothuchi.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Raised;

                    // Thay đổi màu hàng xen kẽ
                    dgv_baocaothuchi.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240); // Màu nhạt xen kẽ
                    dgv_baocaothuchi.RowsDefaultCellStyle.BackColor = Color.White; // Màu trắng cho các hàng chính

                    // Căn giữa và đặt padding cho các cột
                    foreach (string column in new[] { "Tiền nhập sách", "Tiền bán sách", "Lương nhân viên", "Lợi nhuận" })
                    {
                        dgv_baocaothuchi.Columns[column].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        dgv_baocaothuchi.Columns[column].DefaultCellStyle.Padding = new Padding(0, 5, 5, 5);
                    }

                    foreach (DataGridViewRow row in dgv_baocaothuchi.Rows)
                    {
                        row.Height = 60;
                    }

                    // Cho phép cuộn chuột nếu nội dung dài
                    dgv_baocaothuchi.ScrollBars = ScrollBars.Both; // Hiển thị thanh cuộn cả ngang và dọc
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }


        //---------------------- Sách bán chạy ----------------------
        private void ComboBoxSachBanChay_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbb_sachbanchaythang.SelectedItem != null && cbb_sachbanchaynam.SelectedItem != null)
            {
                int selectedMonth = cbb_sachbanchaythang.SelectedIndex + 1;
                int selectedYear = (int)cbb_sachbanchaynam.SelectedItem;
                LoadTop10SachBanChayTheoThang(selectedMonth, selectedYear);
            }
        }

        private void LoadTop10SachBanChayTheoThang(int month, int year)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
    SELECT SACH.MASACH AS [Mã Sách], SACH.TENSACH AS [Tên Sách], TACGIA.TENTG AS [Tác Giả], 
           SUM(CHITIETHD.SOLUONG) AS [Số lượng]
    FROM CHITIETHD
    INNER JOIN SACH ON CHITIETHD.MASACH = SACH.MASACH
    INNER JOIN TACGIA ON SACH.MATG = TACGIA.MATG
    INNER JOIN HOADON ON CHITIETHD.MAHD = HOADON.MAHD
    WHERE MONTH(HOADON.NGAYBAN) = @Thang AND YEAR(HOADON.NGAYBAN) = @Nam
    GROUP BY SACH.MASACH, SACH.TENSACH, TACGIA.TENTG
    ORDER BY SUM(CHITIETHD.SOLUONG) DESC";


                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Thang", month);
                cmd.Parameters.AddWithValue("@Nam", year);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dtgv_sachbanchay1.RowHeadersVisible = false;
                dtgv_sachbanchay1.DataSource = dataTable;
                dtgv_sachbanchay1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Tùy chỉnh giao diện DataGridView
                dtgv_sachbanchay1.BorderStyle = BorderStyle.None;
                dtgv_sachbanchay1.BackgroundColor = Color.FromArgb(245, 245, 245);
                dtgv_sachbanchay1.DefaultCellStyle.BackColor = Color.White;
                dtgv_sachbanchay1.DefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64);

                dtgv_sachbanchay1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 224, 224);
                dtgv_sachbanchay1.DefaultCellStyle.SelectionForeColor = Color.Black;

                dtgv_sachbanchay1.EnableHeadersVisualStyles = false;
                dtgv_sachbanchay1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 144, 255);
                dtgv_sachbanchay1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dtgv_sachbanchay1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                dtgv_sachbanchay1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dtgv_sachbanchay1.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 5, 0, 5);

                dtgv_sachbanchay1.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(65, 105, 225);
                dtgv_sachbanchay1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Raised;

                dtgv_sachbanchay1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
                dtgv_sachbanchay1.RowsDefaultCellStyle.BackColor = Color.White;
                // Tắt chế độ tự động điều chỉnh
                dtgv_sachbanchay2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                // Đặt độ rộng cụ thể
                int totalWidth = dtgv_sachbanchay2.Width - SystemInformation.VerticalScrollBarWidth;
                dtgv_sachbanchay1.Columns["Mã Sách"].Width = totalWidth * 10 / 100;
                dtgv_sachbanchay1.Columns["Tên Sách"].Width = totalWidth * 50 / 100;
                dtgv_sachbanchay1.Columns["Tác Giả"].Width = totalWidth * 30 / 100;
                dtgv_sachbanchay1.Columns["Số lượng"].Width = totalWidth * 10 / 100;
                // Căn phải cho cột Số lượng bán ra
                dtgv_sachbanchay1.Columns["Số lượng"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dtgv_sachbanchay1.Columns["Số lượng"].DefaultCellStyle.Padding = new Padding(0, 5, 5, 5);
                foreach (DataGridViewRow row in dtgv_sachbanchay1.Rows)
                {
                    row.Height = 60; // Hoặc giá trị bạn muốn
                }

                // Cho phép cuộn chuột nếu nội dung dài
                dtgv_sachbanchay1.ScrollBars = ScrollBars.Both; // Hiển thị thanh cuộn cả ngang và dọc
            }
        }



        private void LoadTop10SachBanChayAllTime()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
       SELECT TOP 10 
    SACH.MASACH AS [Mã Sách], 
    SACH.TENSACH AS [Tên Sách], 
    TACGIA.TENTG AS [Tác Giả], 
    SUM(CHITIETHD.SOLUONG) AS [Số lượng]
FROM 
    CHITIETHD 
INNER JOIN SACH ON CHITIETHD.MASACH = SACH.MASACH
INNER JOIN TACGIA ON SACH.MATG = TACGIA.MATG
GROUP BY 
    SACH.MASACH, SACH.TENSACH, TACGIA.TENTG
ORDER BY 
    SUM(CHITIETHD.SOLUONG) DESC";

                SqlCommand cmd = new SqlCommand(query, conn);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dtgv_sachbanchay2.RowHeadersVisible = false;
                dtgv_sachbanchay2.DataSource = dataTable;
                dtgv_sachbanchay2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Tùy chỉnh giao diện DataGridView
                dtgv_sachbanchay2.BorderStyle = BorderStyle.None;
                dtgv_sachbanchay2.BackgroundColor = Color.FromArgb(245, 245, 245);
                dtgv_sachbanchay2.DefaultCellStyle.BackColor = Color.White;
                dtgv_sachbanchay2.DefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64);

                dtgv_sachbanchay2.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 224, 224);
                dtgv_sachbanchay2.DefaultCellStyle.SelectionForeColor = Color.Black;

                dtgv_sachbanchay2.EnableHeadersVisualStyles = false;
                dtgv_sachbanchay2.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 144, 255);
                dtgv_sachbanchay2.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dtgv_sachbanchay2.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                dtgv_sachbanchay2.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dtgv_sachbanchay2.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 5, 0, 5);

                dtgv_sachbanchay2.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(65, 105, 225);
                dtgv_sachbanchay2.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Raised;

                dtgv_sachbanchay2.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
                dtgv_sachbanchay2.RowsDefaultCellStyle.BackColor = Color.White;
                // Tắt chế độ tự động điều chỉnh
                dtgv_sachbanchay2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                // Đặt độ rộng cụ thể
                int totalWidth = dtgv_sachbanchay2.Width - SystemInformation.VerticalScrollBarWidth;
                dtgv_sachbanchay2.Columns["Mã Sách"].Width = totalWidth * 10 / 100;
                dtgv_sachbanchay2.Columns["Tên Sách"].Width = totalWidth * 50 / 100;
                dtgv_sachbanchay2.Columns["Tác Giả"].Width = totalWidth * 30 / 100;
                dtgv_sachbanchay2.Columns["Số lượng"].Width = totalWidth * 10 / 100;
                // Căn phải cho cột Số lượng bán ra
                dtgv_sachbanchay2.Columns["Số lượng"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dtgv_sachbanchay2.Columns["Số lượng"].DefaultCellStyle.Padding = new Padding(0, 5, 5, 5);
                dtgv_sachbanchay2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                dtgv_sachbanchay2.RowTemplate.Height = 60;

                // Cho phép cuộn chuột nếu nội dung dài
                dtgv_sachbanchay2.ScrollBars = ScrollBars.Both; // Hiển thị thanh cuộn cả ngang và dọc
            }
        }

        //---------------------- Xuất file Excel từ GridView ----------------------
        private void ExportToExcel(DataGridView dgv, string sheetName)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*";
                saveDialog.FilterIndex = 1;
                saveDialog.FileName = sheetName + "_" + DateTime.Now.ToString("yyyyMMdd");

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    Excel.Application excel = new Excel.Application();
                    excel.Visible = false;
                    Excel.Workbook wb = excel.Workbooks.Add(Excel.XlSheetType.xlWorksheet);
                    Excel.Worksheet ws = (Excel.Worksheet)wb.ActiveSheet;
                    ws.Name = sheetName;

                    // Export header
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        ws.Cells[1, i + 1] = dgv.Columns[i].HeaderText;
                        ((Excel.Range)ws.Cells[1, i + 1]).Interior.Color = ColorTranslator.ToOle(Color.LightGray);
                        ((Excel.Range)ws.Cells[1, i + 1]).Font.Bold = true;
                    }

                    // Export content
                    for (int i = 0; i < dgv.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgv.Columns.Count; j++)
                        {
                            if (dgv.Rows[i].Cells[j].Value != null)
                            {
                                ws.Cells[i + 2, j + 1] = dgv.Rows[i].Cells[j].Value.ToString();
                            }
                        }
                    }

                    ws.Columns.AutoFit();
                    wb.SaveAs(saveDialog.FileName);
                    MessageBox.Show("Xuất file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Cleanup
                    wb.Close();
                    excel.Quit();
                    Marshal.ReleaseComObject(ws);
                    Marshal.ReleaseComObject(wb);
                    Marshal.ReleaseComObject(excel);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi khi xuất file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //---------------------- Xuất file Excel từ bảng Hóa Đơn ----------------------
        // Button click events giữ nguyên như cũ
        private void btnXuatHoaDon_Click(object sender, EventArgs e)
        {
            if (dtgv_hoadon.Rows.Count > 0)
            {
                ExportToExcel(dtgv_hoadon, "BaoCaoHoaDon");
            }
            else
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        //---------------------- Xuất file Excel từ bảng thu chi  ----------------------
        private void btnXuatThuChi_Click(object sender, EventArgs e)
        {
            if (dgv_baocaothuchi.Rows.Count > 0)
            {
                ExportToExcel(dgv_baocaothuchi, "BaoCaoThuChi");
            }
            else
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        //---------------------- Xuất file Excel từ bảng Sách bán chạy theo tháng ----------------------
        private void btnXuatSachBanChayTheoThang_Click(object sender, EventArgs e)
        {
            if (dtgv_sachbanchay1.Rows.Count > 0)
            {
                ExportToExcel(dtgv_sachbanchay1, "Top10SachBanChayTheoThang");
            }
            else
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        //---------------------- Xuất file Excel từ bảng sách bán chạy mọi thời đại  ----------------------
        private void btnXuatSachBanChayAllTime_Click(object sender, EventArgs e)
        {
            if (dtgv_sachbanchay2.Rows.Count > 0)
            {
                ExportToExcel(dtgv_sachbanchay2, "Top10SachBanChayMoiThoiDai");
            }
            else
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        //---------------------- Xuất file Excel từ FlowLayoutPanel ----------------------
        private void ExportFlowPanelToExcel(FlowLayoutPanel flowPanel, string sheetName)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*";
                saveDialog.FilterIndex = 1;
                saveDialog.FileName = sheetName + "_" + DateTime.Now.ToString("yyyyMMdd");

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    Excel.Application excel = new Excel.Application();
                    excel.Visible = false;
                    Excel.Workbook wb = excel.Workbooks.Add(Excel.XlSheetType.xlWorksheet);
                    Excel.Worksheet ws = (Excel.Worksheet)wb.ActiveSheet;
                    ws.Name = sheetName;

                    // Tạo header
                    ws.Cells[1, 1] = "Ngày";
                    ws.Cells[1, 2] = "Số lượng bán";
                    ws.Cells[1, 3] = "Tổng tiền";

                    // Định dạng header
                    Excel.Range headerRange = ws.Range[ws.Cells[1, 1], ws.Cells[1, 3]];
                    headerRange.Interior.Color = ColorTranslator.ToOle(Color.LightGray);
                    headerRange.Font.Bold = true;

                    int row = 2; // Bắt đầu từ dòng 2 (sau header)

                    // Duyệt qua từng panel trong FlowLayoutPanel
                    foreach (Panel panel in flowPanel.Controls)
                    {
                        string ngay = "", soLuong = "", tongTien = "";
                        Label lblNgay = null;
                        Label lblSoLuong = null;
                        Label lblTongTien = null;

                        // Tìm các Label theo Name
                        foreach (Control ctrl in panel.Controls)
                        {
                            if (ctrl is Label)
                            {
                                if (ctrl.Name == "lblNgay")
                                    lblNgay = (Label)ctrl;
                                else if (ctrl.Name == "lblSoLuong")
                                    lblSoLuong = (Label)ctrl;
                                else if (ctrl.Name == "lblTongTien")
                                    lblTongTien = (Label)ctrl;
                            }
                        }

                        // Lấy giá trị từ các Label
                        if (lblNgay != null)
                            ngay = lblNgay.Text.Replace("Ngày: ", "");
                        if (lblSoLuong != null)
                            soLuong = lblSoLuong.Text.Replace("SL Bán: ", "");
                        if (lblTongTien != null)
                            tongTien = lblTongTien.Text.Replace("Tổng: ", "").Replace(" VNĐ", "");

                        // Ghi dữ liệu vào Excel
                        ws.Cells[row, 1] = ngay;
                        ws.Cells[row, 2] = soLuong;
                        ws.Cells[row, 3] = tongTien;

                        row++;
                    }

                    // Tự động điều chỉnh độ rộng cột
                    ws.Columns.AutoFit();

                    // Thêm border cho toàn bộ dữ liệu
                    Excel.Range dataRange = ws.Range[ws.Cells[1, 1], ws.Cells[row - 1, 3]];
                    dataRange.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;

                    // Lưu file
                    wb.SaveAs(saveDialog.FileName);
                    MessageBox.Show("Xuất file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Cleanup
                    wb.Close();
                    excel.Quit();
                    Marshal.ReleaseComObject(ws);
                    Marshal.ReleaseComObject(wb);
                    Marshal.ReleaseComObject(excel);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi khi xuất file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //---------------------- Xuất file Excel từ bảng Báo cáo theo ngày  ----------------------
        private void btnXuatBaoCaoTheoNgay_Click(object sender, EventArgs e)
        {
            // Kiểm tra có dữ liệu để xuất không
            if (flp_baocaotheongay.Controls.Count > 0)
            {
                // Cấu hình SaveFileDialog
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Files|*.xlsx",
                    Title = "Xuất báo cáo theo ngày",
                    FileName = "BaoCaoTheoNgay_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx"
                };

                // Nếu người dùng chọn nơi lưu file
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    Excel.Application excelApp = null;
                    Excel.Workbook workbook = null;
                    Excel.Worksheet worksheet = null;

                    try
                    {
                        // Tạo ứng dụng Excel mới
                        excelApp = new Excel.Application();

                        // Tạo workbook mới
                        workbook = excelApp.Workbooks.Add(Type.Missing);

                        // Chọn worksheet đầu tiên
                        worksheet = (Excel.Worksheet)workbook.Sheets[1];

                        // Đặt tên worksheet
                        worksheet.Name = "Báo Cáo Theo Ngày";

                        // Thêm tiêu đề báo cáo
                        worksheet.Cells[1, 1] = "Báo Cáo Theo Ngày";
                        Excel.Range titleRange = worksheet.Range[worksheet.Cells[1, 1], worksheet.Cells[1, 5]];
                        titleRange.Merge();
                        titleRange.Font.Bold = true;
                        titleRange.Font.Size = 16;
                        titleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                        // Thêm thông tin ngày báo cáo
                        worksheet.Cells[2, 1] = "Ngày báo cáo:";
                        worksheet.Cells[2, 2] = DateTime.Now.ToString("dd/MM/yyyy");

                        // Thêm header cho dữ liệu
                        string[] headers = { "Mã Đơn Hàng", "Ngày", "Khách Hàng", "Tổng Số Lượng", "Tổng Tiền (VNĐ)" };
                        for (int i = 0; i < headers.Length; i++)
                        {
                            worksheet.Cells[4, i + 1] = headers[i];
                        }

                        // Định dạng header
                        Excel.Range headerRange = worksheet.Range[worksheet.Cells[4, 1], worksheet.Cells[4, headers.Length]];
                        headerRange.Font.Bold = true;
                        headerRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);

                        // Duyệt qua các panel và điền dữ liệu
                        int row = 5; // Bắt đầu từ dòng thứ 5
                        foreach (Panel panel in flp_baocaotheongay.Controls)
                        {
                            // Trích xuất dữ liệu từ các Label trong panel
                            string maHD = panel.Controls.OfType<Label>()
                                .First(l => l.Text.StartsWith("Mã ĐH:")).Text.Replace("Mã ĐH: ", "");

                            string ngayLap = panel.Controls.OfType<Label>()
                                .First(l => l.Text.Contains("/")).Text.Replace("Ngày: ", "");

                            string tenKhachHang = panel.Controls.OfType<Label>()
                                .First(l => l.Text.StartsWith("Khách hàng:")).Text.Replace("Khách hàng: ", "");

                            string tongSoLuong = panel.Controls.OfType<Label>()
                                .First(l => l.Text.StartsWith("Tổng SL:")).Text.Replace("Tổng SL: ", "");

                            string tongTien = panel.Controls.OfType<Label>()
                                .First(l => l.Text.StartsWith("Tổng tiền:")).Text
                                .Replace("Tổng tiền: ", "")
                                .Replace(" VNĐ", "")
                                .Replace(".", ""); // Loại bỏ dấu chấm ngăn cách hàng nghìn

                            // Điền dữ liệu vào Excel
                            worksheet.Cells[row, 1] = maHD;
                            worksheet.Cells[row, 2] = ngayLap;
                            worksheet.Cells[row, 3] = tenKhachHang;
                            worksheet.Cells[row, 4] = tongSoLuong;
                            worksheet.Cells[row, 5] = tongTien;

                            row++;
                        }

                        // Tự động điều chỉnh độ rộng cột
                        worksheet.Columns.AutoFit();

                        // Thêm đường viền cho vùng dữ liệu
                        Excel.Range dataRange = worksheet.Range[worksheet.Cells[4, 1], worksheet.Cells[row - 1, headers.Length]];
                        dataRange.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                        dataRange.Borders.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Black);

                        // Lưu file
                        workbook.SaveAs(saveFileDialog.FileName,
                            Type.Missing, Type.Missing, Type.Missing, Type.Missing,
                            Type.Missing, Excel.XlSaveAsAccessMode.xlExclusive);

                        // Thông báo xuất file thành công
                        MessageBox.Show("Xuất báo cáo thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        // Thông báo lỗi nếu có
                        MessageBox.Show("Lỗi xuất báo cáo: " + ex.Message, "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        // Đóng và giải phóng tài nguyên Excel
                        if (workbook != null)
                            workbook.Close(false, Type.Missing, Type.Missing);

                        if (excelApp != null)
                            excelApp.Quit();

                        // Giải phóng bộ nhớ
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet);
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);

                        worksheet = null;
                        workbook = null;
                        excelApp = null;

                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                    }
                }
            }
            else
            {
                // Thông báo không có dữ liệu
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            // Cấu hình chi tiết cho FlowLayoutPanel
            flp_baocaotheongay.AutoScroll = true;
            flp_baocaotheongay.FlowDirection = FlowDirection.TopDown;
            flp_baocaotheongay.WrapContents = true;

            // Đảm bảo panel luôn có thể cuộn đến cuối
            flp_baocaotheongay.VerticalScroll.Visible = true;
            flp_baocaotheongay.VerticalScroll.LargeChange = flp_baocaotheongay.VerticalScroll.Maximum;
        }
    }
    }

