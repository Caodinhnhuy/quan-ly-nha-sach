using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;
using System.Linq;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using System.IO;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

namespace QL_NhaSach
{
    public partial class frmThongKe : Form
    {
        private string connectionString = "Data Source=LAPTOP-B5IMLAC3;database=QL_NhaSachDo;Integrated Security=True";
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
                    d.MAKM AS MaKhuyenMai,
                    SUM(ct.THANHTIEN) AS TongTien,
                    ISNULL(kh.PhanTramGiam, 0) AS PhanTramGiam,
                    ROUND(SUM(ct.THANHTIEN) * ISNULL(kh.PhanTramGiam, 0) / 100, 0) AS TienGiam,
                    ROUND(SUM(ct.THANHTIEN) * (1 - ISNULL(kh.PhanTramGiam, 0) / 100), 0) AS ThanhTien
                FROM 
                    HOADON d
                    JOIN CHITIETHD ct ON d.MAHD = ct.MAHD
                    LEFT JOIN KHUYENMAI kh ON d.MAKM = kh.MaKM
                WHERE 
                    MONTH(d.NGAYBAN) = @Thang AND YEAR(d.NGAYBAN) = @Nam
                GROUP BY 
                    d.MAHD, d.NGAYBAN, d.TENKH, d.MAKM, kh.PhanTramGiam
                ORDER BY 
                    d.NGAYBAN
            ";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Thang", month ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Nam", year ?? (object)DBNull.Value);

                    flp_baocaotheongay.Controls.Clear();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        bool hasData = false;
                        while (reader.Read())
                        {
                            hasData = true;
                            string maHD = reader["MaHoaDon"].ToString();
                            DateTime ngayBan = Convert.ToDateTime(reader["NgayBan"]);
                            string tenKhachHang = reader["TenKhachHang"].ToString();
                            string maKM = reader["MaKhuyenMai"].ToString();
                            decimal tongTien = Convert.ToDecimal(reader["TongTien"]);
                            decimal tienGiam = Convert.ToDecimal(reader["TienGiam"]);
                            decimal thanhTien = Convert.ToDecimal(reader["ThanhTien"]);

                            Panel panel = CreatePanelForInvoice(maHD, ngayBan, tenKhachHang, tongTien, maKM, tienGiam, thanhTien);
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
        private Panel CreatePanelForInvoice(string maHD, DateTime ngayBan, string tenKhachHang, decimal tongTien, string maKM, decimal tienGiam, decimal thanhTien)
        {
            Panel panel = new Panel
            {
                Size = new Size(400, 280),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10),
                BackColor = Color.WhiteSmoke
            };

            Label lblMaDonHang = new Label
            {
                Text = "Mã ĐH: " + maHD,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 51, 102),
                Location = new Point(10, 10),
                AutoSize = true
            };

            Label lblNgayLap = new Label
            {
                Text = "Ngày: " + ngayBan.ToString("dd/MM/yyyy"),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Black,
                Location = new Point(10, 40),
                AutoSize = true
            };

            Label lblTenKhachHang = new Label
            {
                Text = "Khách hàng: " + (string.IsNullOrEmpty(tenKhachHang) ? "Khách vãng lai" : tenKhachHang),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Black,
                Location = new Point(10, 70),
                AutoSize = true,
                MaximumSize = new Size(380, 0)
            };

            Label lblTongTien = new Label
            {
                Text = "Tổng tiền: " + tongTien.ToString("N0") + " VNĐ",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Black,
                Location = new Point(10, 100),
                AutoSize = true
            };

            Label lblMaKM = new Label
            {
                Text = "Mã KM: " + (string.IsNullOrEmpty(maKM) ? "Không áp dụng" : maKM),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Black,
                Location = new Point(10, 130),
                AutoSize = true
            };

            Label lblTienGiam = new Label
            {
                Text = "Tiền giảm: " + tienGiam.ToString("N0") + " VNĐ",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Black,
                Location = new Point(10, 160),
                AutoSize = true
            };

            Label lblThanhTien = new Label
            {
                Text = "Thành tiền: " + thanhTien.ToString("N0") + " VNĐ",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.Red,
                Location = new Point(10, 190),
                AutoSize = true
            };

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

            panel.Controls.Add(lblMaDonHang);
            panel.Controls.Add(lblNgayLap);
            panel.Controls.Add(lblTenKhachHang);
            panel.Controls.Add(lblTongTien);
            panel.Controls.Add(lblMaKM);
            panel.Controls.Add(lblTienGiam);
            panel.Controls.Add(lblThanhTien);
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
                    s.TENSACH AS [Tên Sách],
                    ct.SOLUONG AS [Số Lượng],
                    ROUND(ct.THANHTIEN * (1 - ISNULL(kh.PhanTramGiam, 0) / 100), 0) AS [Thành Tiền]
                FROM 
                    CHITIETHD ct
                    JOIN SACH s ON ct.MASACH = s.MASACH
                    JOIN HOADON d ON ct.MAHD = d.MAHD
                    LEFT JOIN KHUYENMAI kh ON d.MAKM = kh.MaKM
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

                    Form detailsForm = new Form
                    {
                        Text = "Chi tiết đơn hàng " + maHD,
                        Size = new Size(700, 500),
                        StartPosition = FormStartPosition.CenterScreen
                    };

                    DataGridView dgv = new DataGridView
                    {
                        Dock = DockStyle.Fill,
                        DataSource = dt,
                        ReadOnly = true,
                        AllowUserToAddRows = false,
                        AllowUserToDeleteRows = false,
                        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                        BackgroundColor = Color.White
                    };

                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 120, 215);
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgv.ColumnHeadersHeight = 60;
                    dgv.RowTemplate.Height = 40;
                    dgv.EnableHeadersVisualStyles = false;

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
        SELECT 
            d.MAHD AS [Mã hóa đơn],
            d.NGAYBAN AS [Ngày bán],
            d.TENKH AS [Khách hàng],
            d.MAKM AS [Mã KM],
            SUM(ct.THANHTIEN) AS [Tổng tiền],
            ISNULL(kh.PhanTramGiam, 0) AS [Phần trăm giảm],
            ROUND(SUM(ct.THANHTIEN) * ISNULL(kh.PhanTramGiam, 0) / 100, 0) AS [Tiền giảm],
            ROUND(SUM(ct.THANHTIEN) * (1 - ISNULL(kh.PhanTramGiam, 0) / 100), 0) AS [Thành tiền]
        FROM 
            HOADON d
            JOIN CHITIETHD ct ON d.MAHD = ct.MAHD
            LEFT JOIN KHUYENMAI kh ON d.MAKM = kh.MaKM
        WHERE 
            d.NGAYBAN BETWEEN @startDate AND @endDate
        GROUP BY 
            d.MAHD, d.NGAYBAN, d.TENKH, d.MAKM, kh.PhanTramGiam
        ORDER BY 
            d.NGAYBAN";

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

                // Tùy chỉnh giao diện như bạn đã làm
                dtgv_hoadon.BorderStyle = BorderStyle.None;
                dtgv_hoadon.BackgroundColor = Color.FromArgb(245, 245, 245);
                dtgv_hoadon.DefaultCellStyle.BackColor = Color.White;
                dtgv_hoadon.DefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64);
                dtgv_hoadon.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 224, 224);
                dtgv_hoadon.DefaultCellStyle.SelectionForeColor = Color.Black;

                dtgv_hoadon.EnableHeadersVisualStyles = false;
                dtgv_hoadon.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 144, 255);
                dtgv_hoadon.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dtgv_hoadon.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                dtgv_hoadon.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dtgv_hoadon.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 5, 0, 5);
                dtgv_hoadon.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(65, 105, 225);
                dtgv_hoadon.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Raised;
                dtgv_hoadon.ColumnHeadersHeight = 60;

                dtgv_hoadon.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
                dtgv_hoadon.RowsDefaultCellStyle.BackColor = Color.White;
                foreach (DataGridViewRow row in dtgv_hoadon.Rows)
                {
                    row.Height = 60;
                }

                dtgv_hoadon.ScrollBars = ScrollBars.Both;

                foreach (string column in new[] { "Tổng tiền", "Phần trăm giảm", "Tiền giảm", "Thành tiền" })
                {
                    if (dtgv_hoadon.Columns.Contains(column))
                    {
                        dtgv_hoadon.Columns[column].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        dtgv_hoadon.Columns[column].DefaultCellStyle.Padding = new Padding(0, 5, 5, 5);
                        dtgv_hoadon.Columns[column].DefaultCellStyle.Format = "N0";
                    }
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
            // Cập nhật truy vấn SQL để CHỈ hiển thị những tháng có dữ liệu bán HOẶC nhập
            string query = @"
    -- Bảng tạm 1: Tính tổng tiền nhập sách (Chi phí) theo từng tháng
    WITH NhapSach AS (
        SELECT
            MONTH(PN.NGAYNHAP) as Thang,
            SUM(CTPN.THANHTIEN) as TienNhapSach
        FROM CHITIETPHIEUNHAP CTPN
        JOIN PHIEUNHAP PN ON CTPN.MAPN = PN.MAPN
        WHERE YEAR(PN.NGAYNHAP) = @Year
        GROUP BY MONTH(PN.NGAYNHAP)
    ),
    -- Bảng tạm 2: Tính tổng tiền bán sách (Doanh thu) và số sách bán theo từng tháng
    BanSach AS (
        SELECT 
            MONTH(HD.NGAYBAN) as Thang,
            SUM(CT.SOLUONG) as SoSachBan,
            SUM(CT.THANHTIEN) as TienBanSach
        FROM CHITIETHD CT
        JOIN HOADON HD ON CT.MAHD = HD.MAHD
        WHERE YEAR(HD.NGAYBAN) = @Year
        GROUP BY MONTH(HD.NGAYBAN)
    )
    -- Bảng tạm 3: Tính tổng Lương Nhân Viên theo từng tháng (Giữ nguyên giả định 0)
    -- LƯU Ý: Phần này chỉ được sử dụng trong SELECT, không ảnh hưởng đến việc lọc tháng.
    -- Nếu có bảng lương, logic sẽ phức tạp hơn. Ta giữ nguyên cho đơn giản.
    , LuongNV AS (
        SELECT Thang, 0 AS LuongNhanVien 
        FROM BanSach
        UNION
        SELECT Thang, 0 AS LuongNhanVien
        FROM NhapSach
    )

    -- Kết hợp dữ liệu từ 2 bảng tạm BanSach và NhapSach
    SELECT 
        ISNULL(BS.Thang, NS.Thang) as [Tháng],
        ISNULL(BS.SoSachBan, 0) as [Số sách bán],
        ISNULL(BS.TienBanSach, 0) as [Tiền bán sách],
        ISNULL(NS.TienNhapSach, 0) as [Tiền nhập sách],
        -- Giả định LuongNhanVien là 0 cho các tháng này
        0 as [Lương nhân viên], 
        ISNULL(BS.TienBanSach, 0) - ISNULL(NS.TienNhapSach, 0) - 0 as [Lợi nhuận]
    FROM BanSach BS
    FULL OUTER JOIN NhapSach NS ON BS.Thang = NS.Thang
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

                    // Kiểm tra dữ liệu (Giữ nguyên)
                    if (dataTable.Rows.Count == 0)
                    {
                        MessageBox.Show("Không có dữ liệu thu/chi cho năm này.");
                        dgv_baocaothuchi.DataSource = null; // Xóa dữ liệu cũ nếu không có dữ liệu mới
                        return;
                    }

                    dgv_baocaothuchi.DataSource = dataTable;
                    dgv_baocaothuchi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    // Định dạng cột (Giữ nguyên)
                    string[] columnsToFormat = { "Tiền bán sách", "Tiền nhập sách", "Lương nhân viên", "Lợi nhuận" };
                    foreach (string column in columnsToFormat)
                    {
                        if (dgv_baocaothuchi.Columns.Contains(column))
                        {
                            dgv_baocaothuchi.Columns[column].DefaultCellStyle.Format = "N0";
                            dgv_baocaothuchi.Columns[column].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            dgv_baocaothuchi.Columns[column].DefaultCellStyle.Padding = new Padding(0, 5, 5, 5);
                        }
                    }

                    // Tùy chỉnh giao diện DataGridView (Giữ nguyên)
                    dgv_baocaothuchi.BorderStyle = BorderStyle.None;
                    dgv_baocaothuchi.BackgroundColor = System.Drawing.Color.FromArgb(245, 245, 245);
                    dgv_baocaothuchi.DefaultCellStyle.BackColor = System.Drawing.Color.White;
                    dgv_baocaothuchi.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
                    dgv_baocaothuchi.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(224, 224, 224);
                    dgv_baocaothuchi.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
                    dgv_baocaothuchi.EnableHeadersVisualStyles = false;
                    dgv_baocaothuchi.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(30, 144, 255);
                    dgv_baocaothuchi.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                    dgv_baocaothuchi.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
                    dgv_baocaothuchi.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgv_baocaothuchi.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 5, 0, 5);
                    dgv_baocaothuchi.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(65, 105, 225);
                    dgv_baocaothuchi.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Raised;
                    dgv_baocaothuchi.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
                    dgv_baocaothuchi.RowsDefaultCellStyle.BackColor = System.Drawing.Color.White;
                    dgv_baocaothuchi.ScrollBars = ScrollBars.Both;

                    foreach (DataGridViewRow row in dgv_baocaothuchi.Rows)
                    {
                        row.Height = 35;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }        //---------------------- Sách bán chạy ----------------------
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
        //---------------------- Xuất file Excel từ GridView (Sử dụng EPPlus v4.5.3.3) ----------------------
        private void ExportToExcel(DataGridView dgv, string sheetName)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*";
                saveDialog.FilterIndex = 1;
                saveDialog.FileName = sheetName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    // KHÔNG CẦN DÒNG NÀO VỀ LICENSE HOẶC LICENSECONTEXT CHO V4.5.3.3

                    using (ExcelPackage excelPackage = new ExcelPackage())
                    {
                        ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add(sheetName);

                        // Export header
                        for (int i = 0; i < dgv.Columns.Count; i++)
                        {
                            worksheet.Cells[1, i + 1].Value = dgv.Columns[i].HeaderText;
                            worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                            // Đảm bảo bạn có using OfficeOpenXml.Style; và using System.Drawing;
                            worksheet.Cells[1, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                            worksheet.Cells[1, i + 1].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                        }

                        // Export content
                        for (int i = 0; i < dgv.Rows.Count; i++)
                        {
                            for (int j = 0; j < dgv.Columns.Count; j++)
                            {
                                if (dgv.Rows[i].Cells[j].Value != null)
                                {
                                    string headerText = dgv.Columns[j].HeaderText;

                                    // Kiểm tra và định dạng cột số (tiền, số lượng, lợi nhuận)
                                    if (headerText.Contains("tiền") || headerText.Contains("Tiền") ||
                                        headerText.Contains("lương") || headerText.Contains("Lương") ||
                                        headerText.Contains("Lợi nhuận") || headerText.Contains("Số lượng") ||
                                        dgv.Columns[j].ValueType == typeof(decimal) ||
                                        dgv.Columns[j].ValueType == typeof(int) ||
                                        dgv.Columns[j].ValueType == typeof(double))
                                    {
                                        // Chuyển đổi giá trị sang số để định dạng đúng
                                        string cellValue = dgv.Rows[i].Cells[j].Value.ToString()
                                                                .Replace(".", "") // Xóa dấu chấm phân cách hàng ngàn
                                                                .Replace(",", ""); // Xóa dấu phẩy phân cách hàng ngàn

                                        if (decimal.TryParse(cellValue, out decimal numericValue))
                                        {
                                            worksheet.Cells[i + 2, j + 1].Value = numericValue;
                                            worksheet.Cells[i + 2, j + 1].Style.Numberformat.Format = "#,##0"; // Định dạng số
                                        }
                                        else
                                        {
                                            // Giữ nguyên giá trị text nếu không phải là số
                                            worksheet.Cells[i + 2, j + 1].Value = dgv.Rows[i].Cells[j].Value.ToString();
                                        }
                                    }
                                    else
                                    {
                                        // Gán giá trị không phải số
                                        worksheet.Cells[i + 2, j + 1].Value = dgv.Rows[i].Cells[j].Value;
                                    }
                                }
                            }
                        }

                        // Tự động điều chỉnh độ rộng cột
                        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                        // Thêm border cho toàn bộ dữ liệu
                        using (OfficeOpenXml.ExcelRange range = worksheet.Cells[1, 1, dgv.Rows.Count + 1, dgv.Columns.Count])
                        {
                            range.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            range.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            range.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            range.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        }

                        // Lưu file
                        System.IO.FileInfo excelFile = new System.IO.FileInfo(saveDialog.FileName);
                        excelPackage.SaveAs(excelFile);

                        MessageBox.Show("Xuất file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi khi xuất file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //---------------------- Xuất file Excel từ FlowLayoutPanel (Báo cáo theo ngày) ----------------------
        private void btnXuatBaoCaoTheoNgay_Click(object sender, EventArgs e)
        {
            if (flp_baocaotheongay.Controls.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*";
                saveDialog.FilterIndex = 1;
                saveDialog.FileName = "BaoCaoTheoNgay_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    // KHÔNG CẦN DÒNG NÀO VỀ LICENSE HOẶC LICENSECONTEXT CHO V4.5.3.3

                    using (ExcelPackage excelPackage = new ExcelPackage())
                    {
                        ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add("BaoCaoTheoNgay");

                        // Tiêu đề báo cáo
                        worksheet.Cells[1, 1].Value = "BÁO CÁO DOANH THU THEO NGÀY";
                        worksheet.Cells[1, 1, 1, 8].Merge = true;
                        worksheet.Cells[1, 1].Style.Font.Bold = true;
                        worksheet.Cells[1, 1].Style.Font.Size = 16;
                        worksheet.Cells[1, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                        // Header
                        string[] headers = { "Mã HĐ", "Ngày bán", "Khách hàng", "Tổng tiền", "Mã KM", "Tiền giảm", "Thành tiền" };
                        for (int i = 0; i < headers.Length; i++)
                        {
                            worksheet.Cells[3, i + 1].Value = headers[i];
                            worksheet.Cells[3, i + 1].Style.Font.Bold = true;
                            worksheet.Cells[3, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            worksheet.Cells[3, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                            worksheet.Cells[3, i + 1].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                        }

                        // Dữ liệu từ các panel
                        int row = 4;
                        foreach (Panel panel in flp_baocaotheongay.Controls)
                        {
                            string maHD = "", ngayBan = "", tenKH = "", tongTien = "", maKM = "", tienGiam = "", thanhTien = "";

                            foreach (Control control in panel.Controls)
                            {
                                // ... (Phần lấy dữ liệu label giữ nguyên) ...
                                if (control is Label label)
                                {
                                    if (label.Text.StartsWith("Mã ĐH:"))
                                        maHD = label.Text.Replace("Mã ĐH: ", "");
                                    else if (label.Text.StartsWith("Ngày:"))
                                        ngayBan = label.Text.Replace("Ngày: ", "");
                                    else if (label.Text.StartsWith("Khách hàng:"))
                                        tenKH = label.Text.Replace("Khách hàng: ", "");
                                    else if (label.Text.StartsWith("Tổng tiền:"))
                                        tongTien = label.Text.Replace("Tổng tiền: ", "").Replace(" VNĐ", "").Replace(".", "").Replace(",", "");
                                    else if (label.Text.StartsWith("Mã KM:"))
                                        maKM = label.Text.Replace("Mã KM: ", "");
                                    else if (label.Text.StartsWith("Tiền giảm:"))
                                        tienGiam = label.Text.Replace("Tiền giảm: ", "").Replace(" VNĐ", "").Replace(".", "").Replace(",", "");
                                    else if (label.Text.StartsWith("Thành tiền:"))
                                        thanhTien = label.Text.Replace("Thành tiền: ", "").Replace(" VNĐ", "").Replace(".", "").Replace(",", "");
                                }
                            }

                            // Ghi dữ liệu vào Excel
                            worksheet.Cells[row, 1].Value = maHD;
                            worksheet.Cells[row, 2].Value = ngayBan;
                            worksheet.Cells[row, 3].Value = tenKH;

                            if (decimal.TryParse(tongTien, out decimal tongTienValue))
                                worksheet.Cells[row, 4].Value = tongTienValue;

                            worksheet.Cells[row, 5].Value = maKM;

                            if (decimal.TryParse(tienGiam, out decimal tienGiamValue))
                                worksheet.Cells[row, 6].Value = tienGiamValue;

                            if (decimal.TryParse(thanhTien, out decimal thanhTienValue))
                                worksheet.Cells[row, 7].Value = thanhTienValue;

                            // Định dạng số
                            worksheet.Cells[row, 4].Style.Numberformat.Format = "#,##0";
                            worksheet.Cells[row, 6].Style.Numberformat.Format = "#,##0";
                            worksheet.Cells[row, 7].Style.Numberformat.Format = "#,##0";

                            row++;
                        }

                        // Tự động điều chỉnh độ rộng cột
                        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                        // Thêm border cho toàn bộ dữ liệu
                        using (OfficeOpenXml.ExcelRange range = worksheet.Cells[3, 1, row - 1, 7])
                        {
                            range.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            range.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            range.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            range.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        }

                        // Lưu file
                        System.IO.FileInfo excelFile = new System.IO.FileInfo(saveDialog.FileName);
                        excelPackage.SaveAs(excelFile);

                        MessageBox.Show("Xuất file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi khi xuất file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Các phương thức xuất khác giữ nguyên, nhưng sẽ sử dụng ExportToExcel mới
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

        private void flp_baocaotheongay_Paint(object sender, PaintEventArgs e)
        {

        }
    }
    }

