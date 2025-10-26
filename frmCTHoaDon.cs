using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Microsoft.VisualBasic;


namespace QL_NhaSach
{
    public partial class frmCTHoaDon : Form
    {
        int bChonHD = 0; // =1 khi đang xem chi tiết hóa đơn, =0 khi đang tạo/ thêm sách
        string mahd;
        DBConnect db = new DBConnect();
        private string role;

        // Biến giữ tổng gốc tạm (không format) — dùng để in, hiển thị, ...
        decimal tongTienGoc_HienTai = 0m;

        // Khi áp mã ở trạng thái thêm sách (chưa lưu MAKM), lưu tạm MAKM
        string pendingMaKM = null;

        public frmCTHoaDon(string role, string MANV)
        {
            InitializeComponent();
            this.role = role;
            txt_nhanvien.Text = MANV;

            // Khởi tạo
            lstv_hoadon_SelectedIndexChanged();
            lstv_ChonSach_SelectedIndexChanged();
            GenerateNewMaHD();
        }

        private void GenerateNewMaHD()
        {
            Random rd = new Random();
            string newMaHD;
            do
            {
                newMaHD = rd.Next(0, 9999999).ToString();
                txt_MaHD.Text = newMaHD;
            } while (db.checkExit("HOADON", "MAHD", txt_MaHD.Text));
        }
        private void frmCTHoaDon_Load(object sender, EventArgs e)
        {

            if (role == "Staff") btn_XoaHD.Enabled = false;

            btn_addmakm.Enabled = false;

            lstv_hoadon.ItemCheck += lstv_hoadon_ItemCheck;

            ExecuteUpdateTinhTrangKhuyenMai();

            LoadCombobox_KM();
        }
        private void lstv_hoadon_SelectedIndexChanged()
        {
            db.openConnect();

            DateTime ngayHienTai = DateTime.Now;

            string ngayHienTaiStr = ngayHienTai.ToString("yyyy-MM-dd");

            string sql = @"
           SELECT HD.MAHD, HD.NGAYBAN, HD.TENKH, HD.TONGTIEN, HD.MAKM,
           ISNULL(KM.PhanTramGiam, 0) AS PhanTramGiam,
           (HD.TONGTIEN - (HD.TONGTIEN * ISNULL(KM.PhanTramGiam,0) / 100.0)) AS TienSauKM
           FROM HOADON HD
           LEFT JOIN KHUYENMAI KM ON HD.MAKM = KM.MAKM
           ORDER BY HD.NGAYBAN DESC";
            SqlCommand cmd = new SqlCommand(sql, db.Connect);

            cmd.Parameters.AddWithValue("@ngay", ngayHienTaiStr);

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataSet ds = new DataSet();

            da.Fill(ds);

            db.closeConnect();

            DataTable dt = ds.Tables[0];

            this.lstv_hoadon.Clear();

            this.lstv_hoadon.Items.Clear();

            this.lstv_hoadon.View = View.Details;

            this.lstv_hoadon.Columns.Add("MÃ HÓA ĐƠN", 110);

            this.lstv_hoadon.Columns.Add("NGÀY LẬP", 100);

            this.lstv_hoadon.Columns.Add("TÊN KHÁCH HÀNG", 190);

            this.lstv_hoadon.Columns.Add("TỔNG TIỀN", 100); // lưu gốc

            this.lstv_hoadon.Columns.Add("Mã KM", 80);

            this.lstv_hoadon.Columns.Add("Giảm (%)", 70);

            this.lstv_hoadon.Columns.Add("Tiền sau KM", 120);

            this.lstv_hoadon.GridLines = true;

            this.lstv_hoadon.FullRowSelect = true;

            this.lstv_hoadon.CheckBoxes = true;

            foreach (DataRow row in dt.Rows)

            {

                ListViewItem item = new ListViewItem(row["MAHD"].ToString());

                item.SubItems.Add(Convert.ToDateTime(row["NGAYBAN"]).ToString("dd/MM/yyyy"));

                item.SubItems.Add(row["TENKH"].ToString());

                decimal tongGoc = 0m;

                if (row["TONGTIEN"] != DBNull.Value)

                    tongGoc = Convert.ToDecimal(row["TONGTIEN"]);

                item.SubItems.Add(tongGoc.ToString("N0"));

                item.SubItems.Add(row["MAKM"] == DBNull.Value ? "" : row["MAKM"].ToString());

                item.SubItems.Add(row["PhanTramGiam"].ToString());

                decimal tienSauKM = 0m;

                if (row["TienSauKM"] != DBNull.Value)

                    tienSauKM = Convert.ToDecimal(row["TienSauKM"]);

                item.SubItems.Add(tienSauKM.ToString("N0"));

                this.lstv_hoadon.Items.Add(item);
            }
        }

        private void lstv_ChonSach_SelectedIndexChanged()
        {
            db.openConnect();
            string sql = "select MASACH, TENSACH, GIASACH, SL from Sach";
            SqlCommand cmd = new SqlCommand(sql, db.Connect);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            db.closeConnect();

            DataTable dt = ds.Tables[0];
            this.lstv_ChonSach.Clear();
            this.lstv_ChonSach.Items.Clear();
            this.lstv_ChonSach.View = View.Details;
            this.lstv_ChonSach.Columns.Add("MÃ SÁCH", 110);
            this.lstv_ChonSach.Columns.Add("TÊN SÁCH", 200);
            this.lstv_ChonSach.Columns.Add("GIÁ SÁCH", 100);
            this.lstv_ChonSach.Columns.Add("SỐ LƯỢNG", 100);
            this.lstv_ChonSach.GridLines = true;
            this.lstv_ChonSach.FullRowSelect = true;
            this.lstv_ChonSach.CheckBoxes = true;

            foreach (DataRow row in dt.Rows)
            {
                ListViewItem item = new ListViewItem(row["MASACH"].ToString());
                item.SubItems.Add(row["TENSACH"].ToString());
                item.SubItems.Add(row["GIASACH"].ToString());
                item.SubItems.Add(row["SL"].ToString());

                this.lstv_ChonSach.Items.Add(item);
            }
        }

        // Load chi tiết hóa đơn: đọc CHITIETHD, hiển thị cột "Tiền sau KM" nếu MAKM đã có
        private void lstv_ChiTietHoaDon_SelectedIndexChanged()
        {
            if (string.IsNullOrWhiteSpace(txt_MaHD.Text)) return;

            db.openConnect();

            // Lấy chi tiết hóa đơn từ DB
            string sql = "select MAHD, MASACH, SOLUONG, GIASACH, THANHTIEN from CHITIETHD where MAHD=@MAHD";
            SqlCommand cmd = new SqlCommand(sql, db.Connect);
            cmd.Parameters.AddWithValue("@MAHD", txt_MaHD.Text);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);

            // Lấy phần trăm giảm của hóa đơn (nếu đã có MAKM trong HOADON)
            string sqlGetKM = "SELECT KM.PhanTramGiam FROM HOADON H LEFT JOIN KHUYENMAI KM ON H.MAKM = KM.MaKM WHERE H.MAHD = @MAHD";
            SqlCommand cmdKm = new SqlCommand(sqlGetKM, db.Connect);
            cmdKm.Parameters.AddWithValue("@MAHD", txt_MaHD.Text);
            object objPtg = cmdKm.ExecuteScalar();
            decimal phanTramGiam = 0m;
            if (objPtg != null && objPtg != DBNull.Value)
                phanTramGiam = Convert.ToDecimal(objPtg);

            db.closeConnect();

            DataTable dt = ds.Tables[0];

            // ... (Giữ nguyên phần code thêm cột vào ListView) ...
            this.lstv_ChiTietHoaDon.Clear();
            this.lstv_ChiTietHoaDon.Items.Clear();
            this.lstv_ChiTietHoaDon.View = View.Details;
            this.lstv_ChiTietHoaDon.Columns.Add("MÃ HÓA ĐƠN", 110);
            this.lstv_ChiTietHoaDon.Columns.Add("MÃ SÁCH", 110);
            this.lstv_ChiTietHoaDon.Columns.Add("SỐ LƯỢNG", 110);
            this.lstv_ChiTietHoaDon.Columns.Add("GIÁ SÁCH", 150);
            this.lstv_ChiTietHoaDon.Columns.Add("THÀNH TIỀN", 190);
            this.lstv_ChiTietHoaDon.Columns.Add("TIỀN SAU KM", 150);
            this.lstv_ChiTietHoaDon.GridLines = true;
            this.lstv_ChiTietHoaDon.FullRowSelect = true;

            decimal tongTienGoc = 0m;
            decimal tongSauKM = 0m;

            foreach (DataRow row in dt.Rows)
            {
                ListViewItem item = new ListViewItem(row["MAHD"].ToString());
                item.SubItems.Add(row["MASACH"].ToString());
                item.SubItems.Add(row["SOLUONG"].ToString());
                item.SubItems.Add(row["GIASACH"].ToString());

                decimal thanhTien = 0m;
                if (row["THANHTIEN"] != DBNull.Value)
                    thanhTien = Convert.ToDecimal(row["THANHTIEN"]);
                item.SubItems.Add(thanhTien.ToString("N0"));

                decimal tienSau = thanhTien;
                // Kiểm tra xem có khuyến mãi hay không để tính lại tiền
                if (phanTramGiam > 0)
                    tienSau = thanhTien - (thanhTien * phanTramGiam / 100m);

                item.SubItems.Add(tienSau.ToString("N0"));
                this.lstv_ChiTietHoaDon.Items.Add(item);

                tongTienGoc += thanhTien;
                tongSauKM += tienSau;
            }

            tongTienGoc_HienTai = tongTienGoc;

            // Hiển thị tổng tiền sau KM nếu có
            if (phanTramGiam > 0)
            {
                txt_tienkhtra.Text = tongSauKM.ToString("N0");
            }
            // Nếu không có khuyến mãi, hiển thị tổng tiền gốc
            else
            {
                txt_tienkhtra.Text = tongTienGoc.ToString("N0");
            }
        }

        private void btn_CTHD_Click(object sender, EventArgs e)
        {
            int count = 0;

            // Nếu có chọn 1 hóa đơn thì lấy tên hiển thị ở textbox bên trái
            foreach (ListViewItem item in this.lstv_hoadon.Items)
            {
                if (item.Checked)
                {
                    count++;
                    txt_TenKhachHang.Text = item.SubItems[2].Text;
                }
            }

            if (count == 1)
            {
                try
                {
                    decimal tongSau = 0m;

                    foreach (ListViewItem it in lstv_ChiTietHoaDon.Items)
                    {
                        // SubItems mapping: 
                        // [1]=MASACH, [2]=Tên sách, [3]=Số lượng, [4]=Đơn giá, [5]=Thành tiền (sau KM)
                        decimal soLuong = 0m, donGia = 0m, thanhTienSau = 0m;

                        decimal.TryParse(it.SubItems[3].Text, out soLuong);
                        decimal.TryParse(it.SubItems[4].Text, out donGia);

                        // Lấy từ cột thành tiền sau KM nếu có
                        decimal.TryParse(it.SubItems[5].Text.Replace(",", ""), out thanhTienSau);

                        // Nếu chưa có KM thì tự tính lại
                        if (thanhTienSau == 0 && soLuong > 0 && donGia > 0)
                            thanhTienSau = soLuong * donGia;

                        tongSau += thanhTienSau;
                    }

                    // Cập nhật xuống SQL
                    db.openConnect();
                    string sqlUpdateTong = "UPDATE HOADON SET TONGTIEN=@TONGTIEN WHERE MAHD=@MAHD";
                    using (SqlCommand cmd2 = new SqlCommand(sqlUpdateTong, db.Connect))
                    {
                        cmd2.Parameters.Add("@TONGTIEN", SqlDbType.Decimal).Value = tongSau;
                        cmd2.Parameters.AddWithValue("@MAHD", txt_MaHD.Text);
                        cmd2.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu tổng tiền sau KM: " + ex.Message);
                }
                finally
                {
                    db.closeConnect();
                }

                // Load lại chi tiết
                bChonHD = 1;
                foreach (ListViewItem item in this.lstv_hoadon.Items)
                {
                    if (item.Checked)
                    {
                        mahd = item.SubItems[0].Text;
                        txt_MaHD.Text = mahd;
                        txt_TenKH.Text = item.SubItems[2].Text;
                    }
                }

                lstv_ChiTietHoaDon_SelectedIndexChanged();

                // Bật chức năng chỉnh sửa
                btn_addmakm.Enabled = true;
                txt_tienkhtra.Enabled = true;
                btn_ThemHD.Text = "LƯU HÓA ĐƠN";

                txt_MaHD.ReadOnly = true;
                txt_TenKH.ReadOnly = true;
            }
            else if (count == 0)
            {
                MessageBox.Show("CHƯA CHỌN HÓA ĐƠN NÀO!", "THÔNG BÁO");
            }
            else
            {
                MessageBox.Show("KHÔNG THỂ XEM CHI TIẾT CÙNG LÚC NHIỀU HÓA ĐƠN!", "THÔNG BÁO");
            }
        }
        private void btn_XoaHD_Click(object sender, EventArgs e)
        {
            int countChecked = lstv_hoadon.CheckedItems.Count;

            if (countChecked == 0)
            {
                MessageBox.Show("KHÔNG CÓ GÌ ĐỂ XÓA!", "THÔNG BÁO");
                return;
            }

            DialogResult d = MessageBox.Show("BẠN CÓ CHẮC CHẮN MUỐN XÓA HÓA ĐƠN ĐÃ CHỌN?",
                                              "XÁC NHẬN",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Warning,
                                              MessageBoxDefaultButton.Button2);
            if (d != DialogResult.Yes)
                return;

            try
            {
                db.openConnect();

                foreach (ListViewItem item in lstv_hoadon.CheckedItems)
                {
                    string mahdDel = item.Text.Trim();

                    // 🔹 Lấy danh sách chi tiết hóa đơn (trước khi xóa)
                    List<(string MaSach, int SoLuong)> chiTietList = new List<(string, int)>();
                    string sqlGetCT = "SELECT MASACH, SOLUONG FROM CHITIETHD WHERE MAHD = @MAHD";

                    using (SqlCommand cmd = new SqlCommand(sqlGetCT, db.Connect))
                    {
                        cmd.Parameters.AddWithValue("@MAHD", mahdDel);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                chiTietList.Add((
                                    reader["MASACH"].ToString(),
                                    Convert.ToInt32(reader["SOLUONG"])
                                ));
                            }
                        }
                    } // 👉 Reader đã Dispose ở đây, có thể tiếp tục chạy UPDATE an toàn

                    // 🔹 Cộng lại kho cho từng sách trong hóa đơn
                    foreach (var ct in chiTietList)
                    {
                        string sqlUpdateKho = "UPDATE SACH SET SL = SL + @SL WHERE MASACH = @MASACH";
                        using (SqlCommand cmd = new SqlCommand(sqlUpdateKho, db.Connect))
                        {
                            cmd.Parameters.AddWithValue("@SL", ct.SoLuong);
                            cmd.Parameters.AddWithValue("@MASACH", ct.MaSach);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // 🔹 Xóa chi tiết hóa đơn
                    string sqlDelCT = "DELETE FROM CHITIETHD WHERE MAHD = @MAHD";
                    using (SqlCommand cmd = new SqlCommand(sqlDelCT, db.Connect))
                    {
                        cmd.Parameters.AddWithValue("@MAHD", mahdDel);
                        cmd.ExecuteNonQuery();
                    }

                    // 🔹 Xóa hóa đơn
                    string sqlDelHD = "DELETE FROM HOADON WHERE MAHD = @MAHD";
                    using (SqlCommand cmd = new SqlCommand(sqlDelHD, db.Connect))
                    {
                        cmd.Parameters.AddWithValue("@MAHD", mahdDel);
                        cmd.ExecuteNonQuery();
                    }

                    // Xóa khỏi giao diện
                    item.Remove();
                }
                // 🔄 Reset vùng hiển thị chi tiết hóa đơn
                lstv_ChiTietHoaDon.Items.Clear();
                txt_TenKH.Text = "";
                txt_tienkhtra.Text = "0";

                // 🔄 Bỏ chọn toàn bộ sách trong danh sách chọn
                foreach (ListViewItem sach in lstv_ChonSach.Items)
                {
                    sach.Checked = false;
                }

                // 🔄 Đồng bộ giao diện hiển thị lại danh sách sách
                lstv_ChonSach_SelectedIndexChanged();


                MessageBox.Show("Đã xóa hóa đơn và CẬP NHẬT lại tồn kho thành công!", "THÔNG BÁO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.closeConnect();
            }
        }

        private void btn_ChonSach_Click(object sender, EventArgs e)
        {
            if (txt_TenKH.Text == "")
            {
                MessageBox.Show("NHẬP TÊN KHÁCH HÀNG!", "THÔNG BÁO");
                txt_TenKH.ReadOnly = false;
                return;
            }

            txt_MaHD.ReadOnly = true;
            int dem = lstv_ChonSach.CheckedItems.Count;

            if (dem == 1)
            {
                foreach (ListViewItem item in lstv_ChonSach.CheckedItems)
                {
                    db.openConnect();
                    string query4 = "SELECT SL FROM SACH WHERE MASACH = @MASACH";
                    int soluongTonKho = 0;
                    using (SqlCommand cmd = new SqlCommand(query4, db.Connect))
                    {
                        cmd.Parameters.AddWithValue("@MASACH", item.SubItems[0].Text);
                        object r = cmd.ExecuteScalar();
                        soluongTonKho = (r != null && r != DBNull.Value) ? Convert.ToInt32(r) : 0;
                    }

                    int soLuongNhap = Convert.ToInt32(nud_sl.Value);
                    if (soluongTonKho >= soLuongNhap)
                    {
                        int soluongBan = soLuongNhap;
                        int dongia = Convert.ToInt32(item.SubItems[2].Text);
                        decimal thanhtien = dongia * soluongBan;

                        DateTime ngaylap = dateTimePicker_NgayLap.Value;
                        string query1 = "IF NOT EXISTS (SELECT 1 FROM HOADON WHERE MAHD = @MAHD) " +
                                       "INSERT INTO HOADON (MAHD, NGAYBAN, MANV, TENKH, TONGTIEN) VALUES (@MAHD, @NGAYBAN, @MANV, @TENKH, 0)";

                        try
                        {
                            using (SqlCommand cmd = new SqlCommand(query1, db.Connect))
                            {
                                cmd.Parameters.AddWithValue("@MAHD", txt_MaHD.Text);
                                cmd.Parameters.AddWithValue("@NGAYBAN", ngaylap.ToString("yyyy-MM-dd"));
                                cmd.Parameters.AddWithValue("@MANV", txt_nhanvien.Text);
                                cmd.Parameters.AddWithValue("@TENKH", txt_TenKH.Text);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi khi tạo hóa đơn: " + ex.Message);
                            db.closeConnect();
                            return;
                        }

                        // QUAN TRỌNG: Kiểm tra cả trên ListView và database
                        int soLuongHienCo = 0;
                        bool sachDaCoTrongListView = false;

                        // Kiểm tra trên ListView trước
                        foreach (ListViewItem chiTietItem in lstv_ChiTietHoaDon.Items)
                        {
                            if (chiTietItem.SubItems[1].Text == item.SubItems[0].Text) // So sánh MASACH
                            {
                                soLuongHienCo = Convert.ToInt32(chiTietItem.SubItems[2].Text);
                                sachDaCoTrongListView = true;
                                break;
                            }
                        }

                        // Nếu không tìm thấy trên ListView, kiểm tra database
                        if (!sachDaCoTrongListView)
                        {
                            string queryCheck = "SELECT SOLUONG FROM CHITIETHD WHERE MAHD = @MAHD AND MASACH = @MASACH";
                            using (SqlCommand cmd = new SqlCommand(queryCheck, db.Connect))
                            {
                                cmd.Parameters.AddWithValue("@MAHD", txt_MaHD.Text);
                                cmd.Parameters.AddWithValue("@MASACH", item.SubItems[0].Text);
                                object result = cmd.ExecuteScalar();
                                if (result != null && result != DBNull.Value)
                                {
                                    soLuongHienCo = Convert.ToInt32(result);
                                }
                            }
                        }

                        int soluongMoi = soLuongHienCo + soluongBan;
                        decimal thanhTienMoi = dongia * soluongMoi;

                        // Cập nhật database
                        if (soLuongHienCo > 0)
                        {
                            string queryUpdateCTHD = "UPDATE CHITIETHD SET SOLUONG = @SOLUONG, THANHTIEN = @THANHTIEN WHERE MAHD = @MAHD AND MASACH = @MASACH";
                            using (SqlCommand cmd = new SqlCommand(queryUpdateCTHD, db.Connect))
                            {
                                cmd.Parameters.AddWithValue("@SOLUONG", soluongMoi);
                                cmd.Parameters.AddWithValue("@THANHTIEN", thanhTienMoi);
                                cmd.Parameters.AddWithValue("@MAHD", txt_MaHD.Text);
                                cmd.Parameters.AddWithValue("@MASACH", item.SubItems[0].Text);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            string query3 = "INSERT INTO CHITIETHD (MAHD, MASACH, SOLUONG, GIASACH, THANHTIEN) VALUES (@MAHD, @MASACH, @SOLUONG, @GIASACH, @THANHTIEN)";
                            using (SqlCommand cmd = new SqlCommand(query3, db.Connect))
                            {
                                cmd.Parameters.AddWithValue("@MAHD", txt_MaHD.Text);
                                cmd.Parameters.AddWithValue("@MASACH", item.SubItems[0].Text);
                                cmd.Parameters.AddWithValue("@SOLUONG", soluongBan);
                                cmd.Parameters.AddWithValue("@GIASACH", dongia);
                                cmd.Parameters.AddWithValue("@THANHTIEN", thanhtien);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Cập nhật tồn kho
                        int soluongConLai = soluongTonKho - soluongBan;
                        string query5 = "UPDATE SACH SET SL = @SL WHERE MASACH = @MASACH";
                        using (SqlCommand cmd = new SqlCommand(query5, db.Connect))
                        {
                            cmd.Parameters.AddWithValue("@SL", soluongConLai);
                            cmd.Parameters.AddWithValue("@MASACH", item.SubItems[0].Text);
                            cmd.ExecuteNonQuery();
                        }

                        // Cập nhật tổng tiền
                        decimal tongTien = 0m;
                        string sqlTong = "SELECT SUM(THANHTIEN) FROM CHITIETHD WHERE MAHD = @MAHD";
                        using (SqlCommand cmd = new SqlCommand(sqlTong, db.Connect))
                        {
                            cmd.Parameters.AddWithValue("@MAHD", txt_MaHD.Text);
                            object res = cmd.ExecuteScalar();
                            if (res != DBNull.Value && res != null)
                                tongTien = Convert.ToDecimal(res);
                        }

                        string sqlUpdateTong = "UPDATE HOADON SET TONGTIEN=@TONGTIEN WHERE MAHD=@MAHD";
                        using (SqlCommand cmd = new SqlCommand(sqlUpdateTong, db.Connect))
                        {
                            cmd.Parameters.AddWithValue("@TONGTIEN", tongTien);
                            cmd.Parameters.AddWithValue("@MAHD", txt_MaHD.Text);
                            cmd.ExecuteNonQuery();
                        }

                        tongTienGoc_HienTai = tongTien;

                        // Cập nhật hiển thị tiền
                        if (!string.IsNullOrEmpty(pendingMaKM))
                        {
                            decimal pendingPtg = 0m;
                            string sqlGetPending = "SELECT PhanTramGiam FROM KhuyenMai WHERE MaKM=@MaKM";
                            using (SqlCommand c2 = new SqlCommand(sqlGetPending, db.Connect))
                            {
                                c2.Parameters.AddWithValue("@MaKM", pendingMaKM);
                                object r = c2.ExecuteScalar();
                                if (r != null && r != DBNull.Value)
                                    pendingPtg = Convert.ToDecimal(r);
                            }

                            if (pendingPtg > 0)
                            {
                                decimal after = tongTien - (tongTien * pendingPtg / 100m);
                                txt_tienkhtra.Text = after.ToString("N0");
                            }
                            else
                            {
                                txt_tienkhtra.Text = tongTien.ToString("N0");
                            }
                        }
                        else
                        {
                            txt_tienkhtra.Text = tongTien.ToString("N0");
                        }

                        MessageBox.Show("Đã thêm sách vào hóa đơn!", "THÔNG BÁO");
                    }
                    else
                    {
                        MessageBox.Show("KHÔNG CÒN ĐỦ SÁCH '" + item.SubItems[1].Text + "' TRONG KHO", "THÔNG BÁO");
                    }

                    db.closeConnect();
                }

                nud_sl.Value = 1;
                txt_timkiemmasach.Clear();

                // QUAN TRỌNG: Luôn reload lại ListView từ database để đảm bảo đồng bộ
                lstv_ChiTietHoaDon_SelectedIndexChanged();
                CapNhatTienKhachTra();

                btn_addmakm.Enabled = true;
            }
            else if (dem == 0)
            {
                MessageBox.Show("CHƯA CHỌN SÁCH!", "THÔNG BÁO");
            }
            else
            {
                MessageBox.Show("CHỌN TỪNG SÁCH VÀ NHẬP SỐ LƯỢNG!", "THÔNG BÁO");
            }
        }

        private void btn_ThemHD_Click(object sender, EventArgs e)
        {
            // 🟡 Bước 0: Kiểm tra hóa đơn có sản phẩm
            if (!db.checkExit("CHITIETHD", "MAHD", txt_MaHD.Text) && lstv_ChiTietHoaDon.Items.Count == 0)
            {
                MessageBox.Show("Hóa đơn chưa có sản phẩm nào, không thể hoàn thành!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                db.openConnect();
                string maHD = txt_MaHD.Text.Trim();

                // 🟢 BƯỚC 1: HOÀN TRẢ TỒN KHO CŨ TRƯỚC KHI CẬP NHẬT
                string sqlHoanKho = @"
            UPDATE SACH
            SET SL = SL + ISNULL((
                SELECT SUM(SOLUONG)
                FROM CHITIETHD
                WHERE CHITIETHD.MASACH = SACH.MASACH AND MAHD = @MAHD
            ), 0)";
                using (SqlCommand cmd = new SqlCommand(sqlHoanKho, db.Connect))
                {
                    cmd.Parameters.AddWithValue("@MAHD", maHD);
                    cmd.ExecuteNonQuery();
                }

                // 🟢 BƯỚC 2: XÓA TOÀN BỘ CHITIETHD CŨ (đảm bảo đồng bộ với ListView)
                string sqlDeleteCTHD = "DELETE FROM CHITIETHD WHERE MAHD = @MAHD";
                using (SqlCommand cmd = new SqlCommand(sqlDeleteCTHD, db.Connect))
                {
                    cmd.Parameters.AddWithValue("@MAHD", maHD);
                    cmd.ExecuteNonQuery();
                }

                // 🟢 BƯỚC 3: THÊM LẠI CHI TIẾT MỚI & TRỪ TỒN KHO
                decimal tongTienGoc = 0m;
                foreach (ListViewItem item in lstv_ChiTietHoaDon.Items)
                {
                    string maSach = item.SubItems[1].Text;
                    int soLuong = Convert.ToInt32(item.SubItems[2].Text);
                    decimal donGia = Convert.ToDecimal(item.SubItems[3].Text);
                    decimal thanhTien = soLuong * donGia;
                    tongTienGoc += thanhTien;

                    // 🔹 Kiểm tra tồn kho
                    int tonKho = 0;
                    using (SqlCommand cmd = new SqlCommand("SELECT SL FROM SACH WHERE MASACH=@MASACH", db.Connect))
                    {
                        cmd.Parameters.AddWithValue("@MASACH", maSach);
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            tonKho = Convert.ToInt32(result);
                    }

                    if (soLuong > tonKho)
                    {
                        MessageBox.Show($"Không đủ hàng cho sách {maSach} (Còn {tonKho} cuốn).", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        db.closeConnect();
                        return;
                    }

                    // 🔹 Thêm chi tiết mới
                    string sqlInsert = @"INSERT INTO CHITIETHD (MAHD, MASACH, SOLUONG, GIASACH, THANHTIEN)
                                 VALUES (@MAHD, @MASACH, @SOLUONG, @GIASACH, @THANHTIEN)";
                    using (SqlCommand cmd = new SqlCommand(sqlInsert, db.Connect))
                    {
                        cmd.Parameters.AddWithValue("@MAHD", maHD);
                        cmd.Parameters.AddWithValue("@MASACH", maSach);
                        cmd.Parameters.AddWithValue("@SOLUONG", soLuong);
                        cmd.Parameters.AddWithValue("@GIASACH", donGia);
                        cmd.Parameters.AddWithValue("@THANHTIEN", thanhTien);
                        cmd.ExecuteNonQuery();
                    }

                    // 🔹 Trừ tồn kho thật
                    string sqlTru = "UPDATE SACH SET SL = SL - @SL WHERE MASACH = @MASACH";
                    using (SqlCommand cmd = new SqlCommand(sqlTru, db.Connect))
                    {
                        cmd.Parameters.AddWithValue("@SL", soLuong);
                        cmd.Parameters.AddWithValue("@MASACH", maSach);
                        cmd.ExecuteNonQuery();
                    }
                }

                // 🟢 BƯỚC 4: CẬP NHẬT BẢNG HOADON
                string sqlUpdateHD = "UPDATE HOADON SET TENKH = @TENKH, TONGTIEN = @TONGTIEN";
                if (!string.IsNullOrEmpty(pendingMaKM))
                    sqlUpdateHD += ", MAKM = @MAKM";
                sqlUpdateHD += " WHERE MAHD = @MAHD";

                using (SqlCommand cmd = new SqlCommand(sqlUpdateHD, db.Connect))
                {
                    cmd.Parameters.AddWithValue("@TENKH", txt_TenKH.Text.Trim());
                    cmd.Parameters.AddWithValue("@TONGTIEN", tongTienGoc);
                    cmd.Parameters.AddWithValue("@MAHD", maHD);
                    if (!string.IsNullOrEmpty(pendingMaKM))
                        cmd.Parameters.AddWithValue("@MAKM", pendingMaKM);
                    cmd.ExecuteNonQuery();
                }

                // 🟢 Reset biến và UI
                pendingMaKM = null;
                MessageBox.Show("Đã lưu hóa đơn & cập nhật tồn kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.closeConnect();
            }

            // 🟢 BƯỚC 5: TẢI LẠI GIAO DIỆN
            lstv_hoadon_SelectedIndexChanged();
            string mahdCur = txt_MaHD.Text.Trim();
            foreach (ListViewItem item in lstv_hoadon.Items)
            {
                if (item.SubItems[0].Text.Trim() == mahdCur)
                {
                    item.Checked = true;
                    item.Selected = true;
                    lstv_hoadon.EnsureVisible(item.Index);
                    break;
                }
            }

            btn_addmakm.Enabled = false;
            ExecuteUpdateTinhTrangKhuyenMai();
            lstv_ChonSach_SelectedIndexChanged();
            GenerateNewMaHD();
            txt_TenKH.Text = "";
            tongTienGoc_HienTai = 0;
            txt_TenKH.ReadOnly = false;
            txt_tienkhtra.Text = "0";
            btn_ThemHD.Text = "THÊM HÓA ĐƠN";
        }


        private async void btn_xuathd_Click(object sender, EventArgs e)
        {
            // 🟢 1️⃣ Kiểm tra hóa đơn được chọn
            var checkedItems = lstv_hoadon.CheckedItems;
            if (checkedItems.Count == 0)
            {
                MessageBox.Show("Chưa chọn hóa đơn nào để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (checkedItems.Count > 1)
            {
                MessageBox.Show("Không thể in nhiều hóa đơn cùng lúc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maHDExport = checkedItems[0].SubItems[0].Text;

            try
            {
                int tongTien = 0;

                // 🟢 2️⃣ Lấy tổng tiền (chạy async để không treo UI)
                await Task.Run(() =>
                {
                    db.openConnect();
                    string query = "SELECT TONGTIEN FROM HOADON WHERE MAHD = @MAHD";
                    using (SqlCommand cmd = new SqlCommand(query, db.Connect))
                    {
                        cmd.Parameters.AddWithValue("@MAHD", maHDExport);
                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value && result != null)
                            tongTien = Convert.ToInt32(result);
                    }
                    db.closeConnect();
                });

                // 🟢 3️⃣ Tạo và thiết lập Crystal Report (Đã sửa lỗi kết nối)
                rptHoaDon report = new rptHoaDon();

                // Lấy thông tin Server và DB Name từ lớp DBConnect
                string serverName = db.StrSeverName;
                string databaseName = db.StrDBName;

                // --- BẮT ĐẦU CẤU HÌNH KẾT NỐI CHO CRYSTAL REPORT ---

                // Hàm cục bộ để thiết lập kết nối (tránh lặp code)
                Action<CrystalDecisions.CrystalReports.Engine.ReportDocument> SetLogonInfo = (rptDoc) =>
                {
                    foreach (CrystalDecisions.CrystalReports.Engine.Table table in rptDoc.Database.Tables)
                    {
                        CrystalDecisions.Shared.TableLogOnInfo tableLogOnInfo = table.LogOnInfo;
                        tableLogOnInfo.ConnectionInfo.ServerName = serverName;
                        tableLogOnInfo.ConnectionInfo.DatabaseName = databaseName;
                        // Buộc sử dụng Windows Authentication (Integrated Security)
                        tableLogOnInfo.ConnectionInfo.IntegratedSecurity = true;
                        tableLogOnInfo.ConnectionInfo.UserID = "";
                        tableLogOnInfo.ConnectionInfo.Password = "";
                        table.ApplyLogOnInfo(tableLogOnInfo);
                    }
                };

                // Thiết lập cho Báo cáo chính
                SetLogonInfo(report);

                // Thiết lập cho tất cả các SubReport (Báo cáo con) nếu có
                foreach (CrystalDecisions.CrystalReports.Engine.ReportDocument subReport in report.Subreports)
                {
                    SetLogonInfo(subReport);
                }

                // --- KẾT THÚC CẤU HÌNH KẾT NỐI ---

                // Thiết lập Parameters
                report.SetParameterValue("pMaHD", maHDExport);
                report.SetParameterValue("p_tientruockhigiam", tongTien);

                // 🟢 4️⃣ Mở form xuất hóa đơn
                frmXuatHD frm = new frmXuatHD();
                frm.crv_hd.ReportSource = report;
                frm.crv_hd.Refresh();
                frm.ShowDialog();

                // 🟢 5️⃣ Cập nhật trạng thái hóa đơn
                string sqlUpdate = "UPDATE HOADON SET TINHTRANG = N'Đã xuất' WHERE MAHD = @MAHD";
                db.openConnect();
                using (SqlCommand cmd = new SqlCommand(sqlUpdate, db.Connect))
                {
                    cmd.Parameters.AddWithValue("@MAHD", maHDExport);
                    cmd.ExecuteNonQuery();
                }
                db.closeConnect();

                // 🟢 6️⃣ Làm mới giao diện
                lstv_hoadon_SelectedIndexChanged();
                txt_TenKhachHang.Clear();
                lstv_ChiTietHoaDon.Items.Clear();
                txt_tienkhtra.Clear();
                txt_tienkhtra.Enabled = false;
                btn_addmakm.Enabled = false;

                MessageBox.Show("Xuất hóa đơn thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Đảm bảo kết nối luôn đóng trong trường hợp lỗi
                db.closeConnect();
                MessageBox.Show("Lỗi khi xuất hóa đơn:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void txt_timkiemmasach_TextChanged(object sender, EventArgs e)
        {
            string maSachCanTim = txt_timkiemmasach.Text.Trim();

            if (string.IsNullOrWhiteSpace(maSachCanTim))
            {
                foreach (ListViewItem item in lstv_ChonSach.Items)
                {
                    item.Selected = false;
                    item.Checked = false;
                }
                return;
            }

            foreach (ListViewItem item in lstv_ChonSach.Items)
            {
                if (item.SubItems[0].Text.IndexOf(maSachCanTim, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    item.Selected = true;
                    item.Checked = true;
                    item.EnsureVisible();
                }
                else
                {
                    item.Checked = false;
                    item.Selected = false;
                }
            }
        }

        private void txt_tienkhtra_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        public void ExecuteUpdateTinhTrangKhuyenMai()
        {
            try
            {
                db.openConnect();
                using (SqlCommand cmd = new SqlCommand("sp_UpdateTinhTrangKhuyenMai", db.Connect))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật tình trạng khuyến mãi: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.closeConnect();
            }

            LoadCombobox_KM();
        }

        private void LoadCombobox_KM()
        {
            DataTable dtb = new DataTable();
            try
            {
                db.openConnect();
                string sql = "SELECT MaKM, TenKM FROM KhuyenMai WHERE TinhTrang = N'Còn hiệu lực'";
                using (SqlDataAdapter da = new SqlDataAdapter(sql, db.Connect))
                {
                    da.Fill(dtb);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load khuyến mãi: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.closeConnect();
            }

            cbo_makm.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo_makm.DisplayMember = "TenKM";
            cbo_makm.ValueMember = "MaKM";
            cbo_makm.DataSource = dtb;
            cbo_makm.SelectedIndex = dtb.Rows.Count > 0 ? 0 : -1;
        }

        // Không tự động cập nhật khi chọn combobox, vì chúng ta có nút btn_addmakm để "Áp mã".
        private void cbo_makm_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        // Biến toàn cục
        private decimal pendingGiam = 0m;    // mã KM tạm thời
        private decimal GetAppliedDiscountPercent()
        {
            // Nếu có pending (trong quá trình tạo hóa đơn) -> dùng pending
            if (!string.IsNullOrEmpty(pendingMaKM))
                return pendingGiam;

            // Nếu đang xem hóa đơn đã lưu -> lấy % từ DB (nếu HOADON.MAKM có giá trị)
            if (!string.IsNullOrWhiteSpace(txt_MaHD.Text))
            {
                try
                {
                    db.openConnect();
                    string sql = "SELECT ISNULL(KM.PhanTramGiam, 0) " +
                                 "FROM HOADON H LEFT JOIN KHUYENMAI KM ON H.MAKM = KM.MaKM WHERE H.MAHD = @MAHD";
                    using (SqlCommand cmd = new SqlCommand(sql, db.Connect))
                    {
                        cmd.Parameters.AddWithValue("@MAHD", txt_MaHD.Text.Trim());
                        object o = cmd.ExecuteScalar();
                        if (o != null && o != DBNull.Value)
                            return Convert.ToDecimal(o);
                    }
                }
                catch
                {
                    // ignore -> trả 0 nếu lỗi
                }
                finally
                {
                    db.closeConnect();
                }
            }

            return 0m;
        }

        private void btn_addmakm_Click(object sender, EventArgs e)
        {
            if (cbo_makm.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn mã khuyến mãi!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txt_MaHD.Text))
            {
                MessageBox.Show("Bạn chưa chọn hoặc tạo hóa đơn để áp mã!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (lstv_ChiTietHoaDon.Items.Count == 0)
            {
                MessageBox.Show("Hóa đơn chưa có sản phẩm nào, không thể áp mã!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedMaKM = cbo_makm.SelectedValue.ToString();
            decimal phanTramGiam = 0m;

            // Lấy % từ DB (kiểm tra tồn tại & hợp lệ)
            try
            {
                db.openConnect();
                string sql = "SELECT PhanTramGiam FROM KhuyenMai WHERE MaKM = @MaKM AND TinhTrang = N'Còn hiệu lực'";

                using (SqlCommand cmd = new SqlCommand(sql, db.Connect))
                {
                    cmd.Parameters.AddWithValue("@MaKM", selectedMaKM);
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        phanTramGiam = Convert.ToDecimal(result);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy khuyến mãi: " + ex.Message);
                return;
            }
            finally
            {
                db.closeConnect();
            }

            if (phanTramGiam <= 0)
            {
                MessageBox.Show("Mã khuyến mãi không hợp lệ hoặc đã hết hạn!");
                return;
            }

            // 🚀 Chỉ áp tạm thời (KHÔNG lưu DB, kể cả khi đang xem hóa đơn đã lưu)
            pendingMaKM = selectedMaKM;
            pendingGiam = phanTramGiam;

            CapNhatTienKhachTra(); // cập nhật tiền thể hiện và cột TIỀN SAU KM
            MessageBox.Show($"Áp mã khuyến mãi {pendingMaKM} (-{pendingGiam}%) tạm thời thành công!",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void txt_TenKhachHang_TextChanged(object sender, EventArgs e)
        {

        }

        private void pn_KH_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pn_HD_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lstv_hoadon_SelectedIndexChanged(object sender, EventArgs e)
        {
            // overload event handler if needed
        }

        private void lstv_hoadon_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.NewValue == CheckState.Checked)
            {
                foreach (ListViewItem item in lstv_hoadon.Items)
                {
                    if (item.Index != e.Index)
                    {
                        item.Checked = false;
                    }
                }
            }
            txt_tienkhtra.Clear();
        }

        private void txt_tienkhtra_TextChanged(object sender, EventArgs e)
        {

        }

        private void lstv_ChiTietHoaDon_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txt_TenKH_TextChanged(object sender, EventArgs e)
        {
            lstv_ChiTietHoaDon.Items.Clear();
            // Reset tổng tiền
            tongTienGoc_HienTai = 0;
            txt_tienkhtra.Text = "0";
            txt_TenKhachHang.Text = txt_TenKH.Text;
        }

        private void lstv_ChiTietHoaDon_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            if (e.Item.Checked)
            {
                // Lấy thông tin sách từ item
                string maSach = e.Item.SubItems[0].Text;
                string tenSach = e.Item.SubItems[1].Text;
                decimal gia = decimal.Parse(e.Item.SubItems[2].Text);

                // Thêm vào bảng chi tiết
                ListViewItem chiTiet = new ListViewItem(maSach);
                chiTiet.SubItems.Add(tenSach);
                chiTiet.SubItems.Add(gia.ToString("N0"));
                lstv_ChiTietHoaDon.Items.Add(chiTiet);

                // Cập nhật tổng tiền
                tongTienGoc_HienTai += gia;
                txt_tienkhtra.Text = tongTienGoc_HienTai.ToString("N0");
            }
            else
            {
                // Nếu bỏ chọn thì xóa khỏi chi tiết
                string maSach = e.Item.SubItems[0].Text;
                foreach (ListViewItem row in lstv_ChiTietHoaDon.Items)
                {
                    if (row.SubItems[0].Text == maSach)
                    {
                        lstv_ChiTietHoaDon.Items.Remove(row);
                        break;
                    }
                }

                // Cập nhật lại tổng tiền
                decimal gia = decimal.Parse(e.Item.SubItems[2].Text);
                tongTienGoc_HienTai -= gia;
                txt_tienkhtra.Text = tongTienGoc_HienTai.ToString("N0");
            }
        }

        private void txt_MaHD_TextChanged(object sender, EventArgs e)
        {

        }
        private void CapNhatTienKhachTra()
        {
            decimal tongGoc = 0m;
            decimal tongSau = 0m;

            // Ưu tiên KM tạm nếu đang tạo hóa đơn mới
            decimal phanTram = 0m;
            if (bChonHD == 0 && !string.IsNullOrEmpty(pendingMaKM) && pendingGiam > 0)
            {
                phanTram = pendingGiam;
            }
            else
            {
                phanTram = GetAppliedDiscountPercent();
            }

            // CHÚ Ý: layout lstv_ChiTietHoaDon của bạn:
            // 0: MAHD, 1: MASACH, 2: SOLUONG, 3: GIASACH, 4: THANHTIEN(gốc), 5: TIỀN SAU KM
            foreach (ListViewItem it in lstv_ChiTietHoaDon.Items)
            {
                // Parse số (loại bỏ dấu phân cách ngàn)
                string sGia = it.SubItems[3].Text.Replace(",", "").Replace(".", "").Trim();
                string sSL = it.SubItems[2].Text.Trim();

                decimal donGia = 0m;
                int soLuong = 0;

                decimal.TryParse(sGia, NumberStyles.Number, CultureInfo.InvariantCulture, out donGia);
                int.TryParse(sSL, out soLuong);

                decimal tienGoc = donGia * soLuong;
                decimal tienSau = tienGoc;

                if (phanTram > 0)
                    tienSau = Math.Round(tienGoc - (tienGoc * phanTram / 100m), 0);

                // cập nhật hiển thị
                it.SubItems[4].Text = tienGoc.ToString("N0"); // gốc
                it.SubItems[5].Text = tienSau.ToString("N0"); // sau KM

                tongGoc += tienGoc;
                tongSau += tienSau;
            }

            tongTienGoc_HienTai = tongGoc; // giữ lại tổng gốc để in ấn
            txt_tienkhtra.Text = tongSau.ToString("N0");
        }

        private void btn_SuaSL_Click_1(object sender, EventArgs e)
        {
            if (lstv_ChiTietHoaDon.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ListViewItem item = lstv_ChiTietHoaDon.SelectedItems[0];
            string maSach = item.SubItems[1].Text;

            int soLuongCu = int.Parse(item.SubItems[2].Text);
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Nhập số lượng mới:",
                "Sửa số lượng",
                soLuongCu.ToString()
            );

            if (string.IsNullOrEmpty(input)) return;
            if (!int.TryParse(input, out int newSL) || newSL <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ!");
                return;
            }

            if (newSL == soLuongCu)
                return;

            // ✅ Chỉ sửa tạm trên giao diện
            item.SubItems[2].Text = newSL.ToString();

            decimal donGia = decimal.Parse(item.SubItems[3].Text, NumberStyles.Number);
            item.SubItems[4].Text = (donGia * newSL).ToString("N0");

            CapNhatTienKhachTra();
        }




        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (lstv_ChiTietHoaDon.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ListViewItem item = lstv_ChiTietHoaDon.SelectedItems[0];
            lstv_ChiTietHoaDon.Items.Remove(item);

            CapNhatTienKhachTra(); // Cập nhật lại tổng tiền

            // ❌ Không cập nhật DB, chỉ thay đổi tạm
        }

        private void lstv_ChonSach_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txt_nhanvien_TextChanged(object sender, EventArgs e)
        {

        }

        private void lstv_ChonSach_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.NewValue == CheckState.Checked)
            {
                foreach (ListViewItem item in lstv_ChonSach.Items)
                {
                    if (item.Index != e.Index)
                    {
                        item.Checked = false;
                    }
                }
            }
        }
    }
}
