using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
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

        private void lstv_hoadon_SelectedIndexChanged()
        {
            db.openConnect();
            DateTime ngayHienTai = DateTime.Now;
            string ngayHienTaiStr = ngayHienTai.ToString("yyyy-MM-dd");

            // Lấy TONGTIEN (lưu trữ là tổng gốc). TienSauKM tính toán ở truy vấn và sẽ hiện lên cột cuối.
            string sql = $@"
                SELECT HD.MAHD, HD.NGAYBAN, HD.TENKH, HD.TONGTIEN, HD.MAKM,
                       ISNULL(KM.PhanTramGiam, 0) AS PhanTramGiam,
                       (HD.TONGTIEN - (HD.TONGTIEN * ISNULL(KM.PhanTramGiam,0) / 100.0)) AS TienSauKM
                FROM HOADON HD
                LEFT JOIN KHUYENMAI KM ON HD.MAKM = KM.MAKM
                WHERE HD.NGAYBAN = @ngay AND HD.TinhTrang = 0";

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

                // TONGTIEN (gốc) hiển thị định dạng
                decimal tongGoc = 0m;
                if (row["TONGTIEN"] != DBNull.Value)
                    tongGoc = Convert.ToDecimal(row["TONGTIEN"]);
                item.SubItems.Add(tongGoc.ToString("N0"));

                item.SubItems.Add(row["MAKM"] == DBNull.Value ? "" : row["MAKM"].ToString());
                item.SubItems.Add(row["PhanTramGiam"].ToString());

                // Tiền sau KM (tính toán)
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

            // Lấy chi tiết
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

            decimal tongTien = 0m;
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
                if (phanTramGiam > 0)
                    tienSau = thanhTien - (thanhTien * phanTramGiam / 100m);

                item.SubItems.Add(tienSau.ToString("N0"));

                this.lstv_ChiTietHoaDon.Items.Add(item);

                tongTien += thanhTien;
                tongSauKM += tienSau;
            }

            tongTienGoc_HienTai = tongTien;

            // Nếu hóa đơn đã có MAKM trong DB: hiển thị tiền khách trả = tongSauKM
            // Nếu chưa có MAKM nhưng có pendingMaKM và đang xử lý (txt_MaHD = current) -> hiển thị theo pending
            decimal showTien = tongTien;
            if (!string.IsNullOrEmpty(txt_MaHD.Text))
            {
                // Nếu hóa đơn đã có MAKM in DB => phanTramGiam đã lấy ở trên
                if (phanTramGiam > 0)
                    showTien = tongSauKM;
                else if (!string.IsNullOrEmpty(pendingMaKM))
                {
                    // Nếu đang tạo hóa đơn và có pendingMaKM áp cho maHD này
                    // Lấy % của pendingMaKM
                    db.openConnect();
                    decimal pendingPtg = 0m;
                    string sqlGetPending = "SELECT PhanTramGiam FROM KhuyenMai WHERE MaKM=@MaKM";
                    using (SqlCommand c2 = new SqlCommand(sqlGetPending, db.Connect))
                    {
                        c2.Parameters.AddWithValue("@MaKM", pendingMaKM);
                        object r = c2.ExecuteScalar();
                        if (r != null && r != DBNull.Value) pendingPtg = Convert.ToDecimal(r);
                    }
                    db.closeConnect();

                    if (pendingPtg > 0)
                    {
                        showTien = tongTien - (tongTien * pendingPtg / 100m);
                        // Update cột Tiền sau KM in listview for display (we already set item.SubItems[5] earlier based on DB KM)
                        // We'll re-calc all items' column 5 above if needed when pendingMaKM exists.
                    }
                }
            }

            txt_tienkhtra.Text = showTien.ToString("N0");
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
                    // Cập nhật textbox nhỏ (nếu có) - giữ tương thích với code cũ
                    txt_TenKhachHang.Text = item.SubItems[2].Text;
                }
            }

            if (count == 1)
            {
                bChonHD = 1;

                // Lấy mã của hóa đơn được chọn, gán vào txt_MaHD và txt_TenKH để có thể chỉnh tên
                foreach (ListViewItem item in this.lstv_hoadon.Items)
                {
                    if (item.Checked == true)
                    {
                        mahd = item.SubItems[0].Text;
                        txt_MaHD.Text = mahd;
                        txt_TenKH.Text = item.SubItems[2].Text;  // cho phép sửa tên ngay
                    }
                }

                // Load chi tiết hiển thị bên phải
                lstv_ChiTietHoaDon_SelectedIndexChanged();

                // Chuyển UI sang chế độ xem / chỉnh sửa thông tin hóa đơn
                btn_addmakm.Enabled = true;        // vẫn cho áp mã (nếu muốn)
                txt_tienkhtra.Enabled = true;

                // Đổi nút "THÊM HÓA ĐƠN" thành "LƯU HÓA ĐƠN"
                btn_ThemHD.Text = "LƯU HÓA ĐƠN";

                // Khóa mã hóa đơn (không cho thay đổi MAHD), cho phép sửa tên khách hàng
                txt_MaHD.ReadOnly = true;
                txt_TenKH.ReadOnly = false;

                // Vô hiệu phần chọn sách khi đang xem hóa đơn (không cho thêm sách ở chế độ xem)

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

            if (countChecked > 0)
            {
                DialogResult d = MessageBox.Show("BẠN CÓ CHẮC CHẮN MUỐN XÓA?",
                                                  "THÔNG BÁO",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Warning,
                                                  MessageBoxDefaultButton.Button2);

                if (d == DialogResult.Yes)
                {
                    try
                    {
                        db.openConnect();
                        foreach (ListViewItem item in lstv_hoadon.CheckedItems)
                        {
                            string mahdDel = item.Text;

                            string sqlCT = "DELETE FROM CHITIETHD WHERE MAHD = @MAHD";
                            using (SqlCommand cmd = new SqlCommand(sqlCT, db.Connect))
                            {
                                cmd.Parameters.AddWithValue("@MAHD", mahdDel);
                                cmd.ExecuteNonQuery();
                            }

                            string sqlHD = "DELETE FROM HOADON WHERE MAHD = @MAHD";
                            using (SqlCommand cmd = new SqlCommand(sqlHD, db.Connect))
                            {
                                cmd.Parameters.AddWithValue("@MAHD", mahdDel);
                                cmd.ExecuteNonQuery();
                            }

                            item.Remove();
                        }

                        lstv_ChiTietHoaDon.Items.Clear();
                        txt_tienkhtra.Clear();

                        MessageBox.Show("ĐÃ XÓA!", "THÔNG BÁO");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa hóa đơn: " + ex.Message);
                    }
                    finally
                    {
                        db.closeConnect();
                    }
                }
            }
            else
            {
                MessageBox.Show("KHÔNG CÓ GÌ ĐỂ XÓA!", "THÔNG BÁO");
            }
        }

        // Nút chọn sách -> thêm vào CHITIETHD và cập nhật HOADON.TONGTIEN (gốc)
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

                        // Tạo hoặc cập nhật HOADON (tổng gốc)
                        DateTime ngaylap = dateTimePicker_NgayLap.Value;
                        string query1 = "INSERT INTO HOADON (MAHD, NGAYBAN, MANV, TENKH, TONGTIEN) VALUES (@MAHD, @NGAYBAN, @MANV, @TENKH, @TONGTIEN)";

                        try
                        {
                            using (SqlCommand cmd = new SqlCommand(query1, db.Connect))
                            {
                                cmd.Parameters.AddWithValue("@MAHD", txt_MaHD.Text);
                                cmd.Parameters.AddWithValue("@NGAYBAN", ngaylap.ToString("yyyy-MM-dd"));
                                cmd.Parameters.AddWithValue("@MANV", txt_nhanvien.Text);
                                cmd.Parameters.AddWithValue("@TENKH", txt_TenKH.Text);
                                cmd.Parameters.AddWithValue("@TONGTIEN", 0); // will update below
                                cmd.ExecuteNonQuery();
                            }
                        }
                        catch
                        {
                            // ignore insert fail (already exists) - we'll update TONGTIEN below
                        }

                        // Kiểm tra nếu sách đã tồn tại trong chi tiết hóa đơn
                        string queryCheck = "SELECT SOLUONG FROM CHITIETHD WHERE MAHD = @MAHD AND MASACH = @MASACH";
                        object result;
                        using (SqlCommand cmd = new SqlCommand(queryCheck, db.Connect))
                        {
                            cmd.Parameters.AddWithValue("@MAHD", txt_MaHD.Text);
                            cmd.Parameters.AddWithValue("@MASACH", item.SubItems[0].Text);
                            result = cmd.ExecuteScalar();
                        }

                        if (result != null && result != DBNull.Value) // Nếu sách đã tồn tại
                        {
                            int soluongHienTai = Convert.ToInt32(result);
                            int soluongMoi = soluongHienTai + soluongBan;
                            decimal thanhTienMoi = dongia * soluongMoi;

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
                        else // Nếu sách chưa tồn tại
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

                        // Cập nhật tổng gốc HOADON dựa trên CHITIETHD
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

                        // Hiển thị tiền khách trả = tổng gốc (chưa giảm) — nếu có pendingMaKM thì hiển thị sau giảm (UI only)
                        tongTienGoc_HienTai = tongTien;
                        if (!string.IsNullOrEmpty(pendingMaKM))
                        {
                            // tính % pending
                            db.openConnect();
                            decimal pendingPtg = 0m;
                            string sqlGetPending = "SELECT PhanTramGiam FROM KhuyenMai WHERE MaKM=@MaKM";
                            using (SqlCommand c2 = new SqlCommand(sqlGetPending, db.Connect))
                            {
                                c2.Parameters.AddWithValue("@MaKM", pendingMaKM);
                                object r = c2.ExecuteScalar();
                                if (r != null && r != DBNull.Value) pendingPtg = Convert.ToDecimal(r);
                            }
                            db.closeConnect();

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

                // reload chi tiết bên phải
                lstv_ChiTietHoaDon_SelectedIndexChanged();

                // bật nút áp mã (dù áp hay chưa, cho phép test)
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
            // Nếu đang ở chế độ "LƯU HÓA ĐƠN" -> lưu các thay đổi thông tin của hóa đơn đang xem
            if (btn_ThemHD.Text != null && btn_ThemHD.Text.Trim().ToUpper() == "LƯU HÓA ĐƠN")
            {
                if (string.IsNullOrWhiteSpace(txt_MaHD.Text))
                {
                    MessageBox.Show("Không có hóa đơn nào để lưu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    db.openConnect();

                    // Cập nhật tên khách hàng (và MAKM nếu có pending) — KHÔNG cập nhật NGAYLAP
                    string sqlUpdate = "UPDATE HOADON SET TENKH = @TENKH" +
                                       (string.IsNullOrEmpty(pendingMaKM) ? "" : ", MAKM = @MAKM") +
                                       " WHERE MAHD = @MAHD";

                    using (SqlCommand cmd = new SqlCommand(sqlUpdate, db.Connect))
                    {
                        cmd.Parameters.AddWithValue("@TENKH", txt_TenKH.Text.Trim());
                        cmd.Parameters.AddWithValue("@MAHD", txt_MaHD.Text.Trim());
                        if (!string.IsNullOrEmpty(pendingMaKM))
                            cmd.Parameters.AddWithValue("@MAKM", pendingMaKM);

                        cmd.ExecuteNonQuery();
                    }

                    // nếu đã lưu pendingMaKM -> reset pending
                    pendingMaKM = null;

                    MessageBox.Show("Đã lưu thông tin hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                finally
                {
                    db.closeConnect();
                }

                // Reload giao diện và trở về chế độ "Thêm hóa đơn" (tạo mới)
                lstv_hoadon_SelectedIndexChanged();

                // Trở về trạng thái tạo mới
                btn_ThemHD.Text = "THÊM HÓA ĐƠN";
                bChonHD = 0;

                // Mở lại vùng chọn sách
                lstv_ChonSach.Enabled = true;
                btn_ChonSach.Enabled = true;
                nud_sl.Enabled = true;
                txt_timkiemmasach.Enabled = true;

                // Reset các control nhập liệu để sẵn sàng tạo hóa đơn mới
                txt_MaHD.ReadOnly = false;
                txt_TenKH.Text = "";
                txt_TenKH.ReadOnly = false;
                txt_TenKhachHang.Text = ""; // xóa hiển thị trên đầu (nếu bạn muốn)
                tongTienGoc_HienTai = 0;
                txt_tienkhtra.Text = "0";

                // Tạo mã mới cho hóa đơn tiếp theo
                GenerateNewMaHD();
                return;
            }

            // Ngược lại: nút đang là "THÊM HÓA ĐƠN" -> finalize hóa đơn đang tạo (hành vi cũ)
            // Kiểm tra hóa đơn đã có chi tiết chưa
            if (!db.checkExit("CHITIETHD", "MAHD", txt_MaHD.Text))
            {
                MessageBox.Show("Hóa đơn chưa có đơn hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Nếu có pendingMaKM (áp mã khi tạo), ghi MAKM vào HOADON
            if (!string.IsNullOrEmpty(pendingMaKM))
            {
                try
                {
                    db.openConnect();
                    string sqlUpdate = "UPDATE HOADON SET MAKM = @MAKM WHERE MAHD = @MAHD";
                    using (SqlCommand cmd = new SqlCommand(sqlUpdate, db.Connect))
                    {
                        cmd.Parameters.AddWithValue("@MAKM", pendingMaKM);
                        cmd.Parameters.AddWithValue("@MAHD", txt_MaHD.Text);
                        cmd.ExecuteNonQuery();
                    }
                    pendingMaKM = null; // xóa pending sau khi lưu
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu mã KM cho hóa đơn: " + ex.Message);
                }
                finally
                {
                    db.closeConnect();
                }
            }

            MessageBox.Show("HOÀN THÀNH HÓA ĐƠN!", "THÔNG BÁO");

            // Reload danh sách hóa đơn bên trái
            lstv_hoadon_SelectedIndexChanged();

            // Kéo chọn hóa đơn vừa tạo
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

            // Cho phép nốt thao tác khác
            btn_addmakm.Enabled = true;
            ExecuteUpdateTinhTrangKhuyenMai();
            lstv_ChonSach_SelectedIndexChanged();

            // Reset form cho hóa đơn mới
            GenerateNewMaHD(); // new id
            txt_TenKH.Text = "";
            dateTimePicker_NgayLap.Value = DateTime.Now;
            tongTienGoc_HienTai = 0;
            txt_TenKH.ReadOnly = false;
            txt_tienkhtra.Text = "0";
        }

        private void frmCTHoaDon_Load(object sender, EventArgs e)
        {
            if (role == "Staff") btn_XoaHD.Enabled = false;
            btn_addmakm.Enabled = false;
            lstv_hoadon.ItemCheck += lstv_hoadon_ItemCheck;

            ExecuteUpdateTinhTrangKhuyenMai();
            LoadCombobox_KM();

        }

        private void btn_xuathd_Click(object sender, EventArgs e)
        {
            frmXuatHD xuat = new frmXuatHD();
            rptHoaDon hd = new rptHoaDon();
            hd.SetDatabaseLogon("sa", "123", db.StrSeverName, db.StrDBName);
            string mahdExport = "";
            int count = 0;
            if (string.IsNullOrWhiteSpace(txt_tienkhtra.Text))
            {
                MessageBox.Show("Vui lòng nhập số tiền khách trả!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_tienkhtra.Focus();
                return;
            }

            // Note: txt_tienkhtra is formatted "N0" -> remove commas when parse
            string clean = txt_tienkhtra.Text.Replace(",", "").Replace(".", "");
            int sotienkhachtra = 0;
            int.TryParse(clean, out sotienkhachtra);

            foreach (ListViewItem item in this.lstv_hoadon.Items)
            {
                if (item.Checked)
                {
                    count++;
                    mahdExport = item.SubItems[0].Text;
                }
            }

            if (count == 1)
            {
                ParameterFieldDefinitions pfds = hd.DataDefinition.ParameterFields;
                ParameterFieldDefinition pfdMaHD = pfds["pMaHD"];
                ParameterDiscreteValue pfdv = new ParameterDiscreteValue();
                pfdv.Value = mahdExport.ToString();
                pfdMaHD.CurrentValues.Clear();
                pfdMaHD.CurrentValues.Add(pfdv);
                pfdMaHD.ApplyCurrentValues(pfdMaHD.CurrentValues);
                hd.SetParameterValue("p_sotienkhachdua", sotienkhachtra);
                // p_tientruockhigiam: truyền tổng gốc
                hd.SetParameterValue("p_tientruockhigiam", (int)tongTienGoc_HienTai);
                xuat.crv_hd.ReportSource = hd;
                xuat.crv_hd.Refresh();

                xuat.ShowDialog();
                db.openConnect();
                string strsql = $"UPDATE HOADON SET TINHTRANG = 1 WHERE MAHD = @MAHD";
                using (SqlCommand cmd = new SqlCommand(strsql, db.Connect))
                {
                    cmd.Parameters.AddWithValue("@MAHD", mahdExport);
                    cmd.ExecuteNonQuery();
                }
                db.closeConnect();
                lstv_hoadon_SelectedIndexChanged();
                txt_TenKhachHang.Clear();
                lstv_ChiTietHoaDon.Items.Clear();
                txt_tienkhtra.Clear();
                txt_tienkhtra.Enabled = false;
                btn_addmakm.Enabled = false;
            }
            else if (count == 0)
            {
                MessageBox.Show("CHƯA CHỌN HÓA ĐƠN NÀO!", "THÔNG BÁO");
            }
            else
            {
                MessageBox.Show("KHÔNG THỂ IN NHIỀU HÓA ĐƠN!", "THÔNG BÁO");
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
                string sql = "SELECT MaKM, TenKM FROM KhuyenMai WHERE TinhTrang = 1";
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
            // giữ rỗng hoặc thêm log nếu cần
        }

        // Nút "Áp mã giảm giá" (btn_addmakm)
        private void btn_addmakm_Click(object sender, EventArgs e)
        {
            if (cbo_makm.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn mã khuyến mãi!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txt_MaHD.Text))
            {
                MessageBox.Show("Bạn chưa chọn hoặc tạo hóa đơn để áp mã!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!db.checkExit("CHITIETHD", "MAHD", txt_MaHD.Text))
            {
                MessageBox.Show("Hóa đơn chưa có sản phẩm nào, không thể áp mã!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedMaKM = cbo_makm.SelectedValue.ToString();
            decimal phanTramGiam = 0m;

            try
            {
                db.openConnect();
                string sql = "SELECT PhanTramGiam FROM KhuyenMai WHERE MaKM = @MaKM AND TinhTrang = 1";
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

            // Nếu đang xem chi tiết hóa đơn cũ -> lưu vào DB ngay
            if (bChonHD == 1 && !string.IsNullOrWhiteSpace(txt_MaHD.Text))
            {
                try
                {
                    db.openConnect();
                    string sqlUpdate = "UPDATE HOADON SET MAKM=@MAKM WHERE MAHD=@MAHD";
                    using (SqlCommand cmd = new SqlCommand(sqlUpdate, db.Connect))
                    {
                        cmd.Parameters.AddWithValue("@MAKM", selectedMaKM);
                        cmd.Parameters.AddWithValue("@MAHD", txt_MaHD.Text);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu mã KM cho hóa đơn: " + ex.Message);
                    return;
                }
                finally
                {
                    db.closeConnect();
                }

                lstv_ChiTietHoaDon_SelectedIndexChanged();
                lstv_hoadon_SelectedIndexChanged();

                MessageBox.Show("Hóa đơn đã áp mã khuyến mãi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Nếu đang tạo hóa đơn mới -> chỉ áp dụng tạm
            decimal tongGoc = 0m;
            try
            {
                db.openConnect();
                string sqlTong = "SELECT TONGTIEN FROM HOADON WHERE MAHD=@MAHD";
                using (SqlCommand cmd = new SqlCommand(sqlTong, db.Connect))
                {
                    cmd.Parameters.AddWithValue("@MAHD", txt_MaHD.Text);
                    object r = cmd.ExecuteScalar();
                    if (r != null && r != DBNull.Value) tongGoc = Convert.ToDecimal(r);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy tổng tiền: " + ex.Message);
                return;
            }
            finally
            {
                db.closeConnect();
            }

            // Tính tổng sau KM
            decimal tongSau = tongGoc - (tongGoc * phanTramGiam / 100m);

            foreach (ListViewItem it in lstv_ChiTietHoaDon.Items)
            {
                if (!string.IsNullOrEmpty(it.SubItems[4].Text))
                {
                    string raw = it.SubItems[4].Text.Replace(",", "").Replace(".", "");
                    decimal tienGoc = 0m;
                    decimal.TryParse(raw, out tienGoc);

                    decimal tienSau = tienGoc - (tienGoc * phanTramGiam / 100m);
                    it.SubItems[5].Text = tienSau.ToString("N0");
                }
            }

            txt_tienkhtra.Text = tongSau.ToString("N0");

            // Lưu tạm để khi ấn Lưu hóa đơn mới ghi xuống DB
            pendingMaKM = selectedMaKM;

            MessageBox.Show("Áp dụng mã khuyến mãi (tạm) thành công! Giảm " + phanTramGiam + "%",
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

        private void btn_XoaSach_Click(object sender, EventArgs e)
        {
            if (lstv_ChiTietHoaDon.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (ListViewItem item in lstv_ChiTietHoaDon.SelectedItems)
            {
                string maSach = item.SubItems[1].Text;

                try
                {
                    db.openConnect();
                    string sql = "DELETE FROM CHITIETHD WHERE MAHD=@MAHD AND MASACH=@MASACH";
                    using (SqlCommand cmd = new SqlCommand(sql, db.Connect))
                    {
                        cmd.Parameters.AddWithValue("@MAHD", txt_MaHD.Text);
                        cmd.Parameters.AddWithValue("@MASACH", maSach);
                        cmd.ExecuteNonQuery();
                    }
                }
                finally
                {
                    db.closeConnect();
                }

                lstv_ChiTietHoaDon.Items.Remove(item);
            }

            MessageBox.Show("Đã xóa sách khỏi hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btn_SuaSL_Click(object sender, EventArgs e)
        {
            if (lstv_ChiTietHoaDon.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ListViewItem item = lstv_ChiTietHoaDon.SelectedItems[0];
            string maSach = item.SubItems[1].Text;

            // Nhập số lượng mới
            string input = Microsoft.VisualBasic.Interaction.InputBox("Nhập số lượng mới:", "Sửa số lượng", item.SubItems[3].Text);
            if (string.IsNullOrEmpty(input)) return;

            int newSL;
            if (!int.TryParse(input, out newSL) || newSL <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ!");
                return;
            }

            try
            {
                db.openConnect();
                string sql = "UPDATE CHITIETHD SET SOLUONG=@SL WHERE MAHD=@MAHD AND MASACH=@MASACH";
                using (SqlCommand cmd = new SqlCommand(sql, db.Connect))
                {
                    cmd.Parameters.AddWithValue("@SL", newSL);
                    cmd.Parameters.AddWithValue("@MAHD", txt_MaHD.Text);
                    cmd.Parameters.AddWithValue("@MASACH", maSach);
                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                db.closeConnect();
            }

            // Update lại trên listview
            item.SubItems[3].Text = newSL.ToString();
            decimal gia = Convert.ToDecimal(item.SubItems[4].Text);
            item.SubItems[5].Text = (gia * newSL).ToString("N0");

            MessageBox.Show("Cập nhật số lượng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
