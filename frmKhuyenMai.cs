using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QL_NhaSach
{
    public partial class frmKhuyenMai : Form
    {
        // Giả định lớp DBConnect đã được định nghĩa và có các phương thức cần thiết
        DBConnect db = new DBConnect();
        SqlDataAdapter ada_KhuyenMai = new SqlDataAdapter();

        public frmKhuyenMai()
        {
            InitializeComponent();
        }

        // Phương thức kiểm tra và trả về Tình trạng của khuyến mãi
        public string GetTinhTrang(DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            DateTime now = DateTime.Now;
            if (ngayBatDau > now)
            {
                return "Chưa bắt đầu";
            }
            else if (ngayKetThuc < now)
            {
                return "Đã kết thúc";
            }
            else
            {
                return "Còn hiệu lực";
            }
        }

        public void LoadDataGridView_KhuyenMai()
        {
            // Thêm trường TINHTRANG vào câu truy vấn hoặc xử lý sau khi load
            // Nếu TINHTRANG không được lưu trong DB mà được tính toán, bạn cần chỉnh sửa DataAdapter để load tất cả các cột trừ TINHTRANG, sau đó tính toán cột TINHTRANG bằng code C#
            // Tuy nhiên, dựa trên code gốc, tôi giả định bạn cần thêm nó vào select để hiển thị
            // Để đơn giản và khắc phục lỗi, tôi sẽ chỉ lấy các cột cần thiết để đảm bảo tính toán TÌNH TRẠNG sau khi load Data.
            string strSQL = "select MaKM, TenKM, PhanTramGiam, NgayBatDau, NgayKetThuc, TINHTRANG from KhuyenMai";

            // Xóa dữ liệu cũ trong DataSet để tránh trùng lặp
            if (db.Dset.Tables.Contains("KhuyenMai"))
            {
                db.Dset.Tables.Remove("KhuyenMai");
            }

            ada_KhuyenMai = db.getDataAdapter(strSQL, "KhuyenMai");

            // Lặp qua DataTable để tính toán và cập nhật cột TINHTRANG (quan trọng nếu DB không tự động cập nhật)
            foreach (DataRow row in db.Dset.Tables["KhuyenMai"].Rows)
            {
                DateTime ngayBD = (DateTime)row["NgayBatDau"];
                DateTime ngayKT = (DateTime)row["NgayKetThuc"];
                row["TINHTRANG"] = GetTinhTrang(ngayBD, ngayKT);
            }

            dtgv_km.DataSource = db.Dset.Tables["KhuyenMai"];
            DataColumn[] primaryKey = new DataColumn[1];
            primaryKey[0] = db.Dset.Tables["KhuyenMai"].Columns["MaKM"];
            db.Dset.Tables["KhuyenMai"].PrimaryKey = primaryKey;
        }

        public void SelectRowDefault(string ptext)
        {
            if (ptext.Trim() != "")
            {
                for (int i = 0; i < dtgv_km.Rows.Count; i++)
                {
                    if (dtgv_km.Rows[i].Cells["MAKM"].Value != null && dtgv_km.Rows[i].Cells["MAKM"].Value.ToString().Trim().Equals(ptext))
                    {
                        dtgv_km.Rows[i].Selected = true;
                        dtgv_km.CurrentCell = dtgv_km.Rows[i].Cells[0]; // Set CurrentCell để kích hoạt SelectionChanged
                        return;
                    }
                    else
                    {
                        dtgv_km.Rows[i].Selected = false;
                    }
                }
            }
        }

        // Phương thức ngắt Data Binding
        public void clearDataBindings()
        {
            txt_makm.DataBindings.Clear();
            txt_tenkm.DataBindings.Clear();
            txt_mucgiamgia.DataBindings.Clear();
            dateTimePicker_ngaykt.DataBindings.Clear();
            dateTimePicker_ngaybd.DataBindings.Clear();
        }

        public void databinding(DataTable ptable)
        {
            clearDataBindings(); // Xóa binding cũ trước khi tạo binding mới

            txt_makm.DataBindings.Add(new Binding("Text", ptable, "MAKM", true, DataSourceUpdateMode.Never));
            txt_tenkm.DataBindings.Add(new Binding("Text", ptable, "TENKM", true, DataSourceUpdateMode.Never));
            txt_mucgiamgia.DataBindings.Add(new Binding("Text", ptable, "PhanTramGiam", true, DataSourceUpdateMode.Never));
            dateTimePicker_ngaybd.DataBindings.Add(new Binding("Value", ptable, "NgayBatDau", true, DataSourceUpdateMode.Never));
            dateTimePicker_ngaykt.DataBindings.Add(new Binding("Value", ptable, "NgayKetThuc", true, DataSourceUpdateMode.Never));
        }

        private void dtgv_km_SelectionChanged(object sender, EventArgs e)
        {
            if (dtgv_km.CurrentRow != null && dtgv_km.CurrentRow.DataBoundItem != null)
            {
                // Chỉ thực hiện Data Binding nếu đang không ở chế độ thêm mới (txt_makm.Enabled == false)
                if (txt_makm.Enabled == false)
                {
                    databinding(db.Dset.Tables["KhuyenMai"]);
                    btn_sua.Enabled = true;
                    btn_xoa.Enabled = true;
                }
            }
        }

        private void frmKhuyenMai_Load(object sender, EventArgs e)
        {
            LoadDataGridView_KhuyenMai();

            // Cập nhật trạng thái nút và textbox theo Load
            txt_makm.Enabled = false;
            txt_tenkm.Enabled = false;
            txt_mucgiamgia.Enabled = false;
            dateTimePicker_ngaykt.Enabled = false;
            dateTimePicker_ngaybd.Enabled = false;
            btn_luu.Enabled = false;

            // Chỉ bật sửa/xóa nếu có dữ liệu để chọn
            if (dtgv_km.Rows.Count > 0)
            {
                btn_sua.Enabled = true;
                btn_xoa.Enabled = true;
            }
            else
            {
                btn_sua.Enabled = false;
                btn_xoa.Enabled = false;
            }

            btn_them.Enabled = true;
            databinding(db.Dset.Tables["KhuyenMai"]); // Binding mặc định khi load
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            // *** QUAN TRỌNG: Ngắt Data Binding khi THÊM MỚI ***
            clearDataBindings();

            txt_makm.Clear();
            txt_tenkm.Clear();
            txt_mucgiamgia.Clear();

            // Đặt ngày mặc định là ngày hiện tại cho ngày bắt đầu và ngày kết thúc
            dateTimePicker_ngaybd.Value = DateTime.Now;
            dateTimePicker_ngaykt.Value = DateTime.Now.AddDays(7); // Ví dụ: 7 ngày sau

            txt_makm.Enabled = true;
            txt_tenkm.Enabled = true;
            txt_mucgiamgia.Enabled = true;
            dateTimePicker_ngaykt.Enabled = true;
            dateTimePicker_ngaybd.Enabled = true;
            btn_luu.Enabled = true;
            btn_xoa.Enabled = btn_sua.Enabled = false;
            btn_them.Enabled = false; // Tắt nút Thêm khi đang thêm
            dtgv_km.Enabled = false;
            txt_makm.Focus();
        }

        private void dtgv_km_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Chỉ bật sửa/xóa nếu không ở chế độ thêm/sửa
            if (txt_makm.Enabled == false)
            {
                btn_xoa.Enabled = btn_sua.Enabled = true;
            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            string strMAKM = txt_makm.Text.Trim();

            if (string.IsNullOrEmpty(strMAKM))
            {
                MessageBox.Show("Vui lòng nhập mã km");
                txt_makm.Focus();
                return;
            }

            try
            {
                DataRow dr = db.Dset.Tables["KhuyenMai"].Rows.Find(strMAKM);
                if (dr == null)
                {
                    MessageBox.Show("Không tìm thấy KM này");
                    return;
                }
                if (db.checkExit("HOADON", "MAKM", strMAKM))
                {
                    MessageBox.Show("Mã khuyến mãi này tồn tại trong hoá đơn!!!");
                    return;
                }
                DialogResult confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xoá mã khuyễn mãi này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmResult == DialogResult.Yes)
                {
                    dr.Delete();
                    SqlCommandBuilder cmdBuilder = new SqlCommandBuilder(ada_KhuyenMai);
                    ada_KhuyenMai.Update(db.Dset, "KhuyenMai");

                    // Reset UI
                    btn_xoa.Enabled = false;
                    btn_sua.Enabled = false;
                    txt_makm.Enabled = false;
                    txt_tenkm.Enabled = false;
                    txt_mucgiamgia.Enabled = false;
                    dateTimePicker_ngaykt.Enabled = false;
                    dateTimePicker_ngaybd.Enabled = false;
                    dtgv_km.Enabled = true;
                    btn_them.Enabled = true;

                    // Cập nhật lại DataGridView và Binding
                    LoadDataGridView_KhuyenMai();
                    if (db.Dset.Tables["KhuyenMai"].Rows.Count > 0)
                        databinding(db.Dset.Tables["KhuyenMai"]);
                    else
                        clearDataBindings();

                    MessageBox.Show("Xoá thành công");
                }
            }
            catch (Exception ex)
            {
                db.Dset.Tables["KhuyenMai"].RejectChanges();
                MessageBox.Show("Xoá thất bại.\nLỗi chi tiết: " + ex.Message);
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            txt_makm.Enabled = false; // Giữ mã KM không đổi khi sửa
            txt_tenkm.Enabled = true;
            txt_mucgiamgia.Enabled = true;
            dateTimePicker_ngaykt.Enabled = true;
            dateTimePicker_ngaybd.Enabled = true;
            btn_luu.Enabled = true;
            btn_sua.Enabled = false; // Tắt nút sửa khi đang sửa
            btn_xoa.Enabled = false;
            btn_them.Enabled = false;
            dtgv_km.Enabled = false;

            txt_tenkm.Focus();
        }

        private void btn_luu_Click(object sender, EventArgs e)
        {
            string strmakm = txt_makm.Text.Trim();
            if (string.IsNullOrEmpty(strmakm))
            {
                MessageBox.Show("Vui lòng nhập mã khuyến mãi");
                txt_makm.Focus();
                return;
            }

            string strTenKM = txt_tenkm.Text.Trim();
            if (string.IsNullOrEmpty(strTenKM))
            {
                MessageBox.Show("Vui lòng nhập tên khuyến mãi");
                txt_tenkm.Focus();
                return;
            }

            if (string.IsNullOrEmpty(txt_mucgiamgia.Text.Trim()))
            {
                MessageBox.Show("Mức giảm giá không được để trống");
                txt_mucgiamgia.Focus();
                return;
            }

            if (!float.TryParse(txt_mucgiamgia.Text, out float phanTramGiam))
            {
                MessageBox.Show("Mức giảm giá phải là số");
                txt_mucgiamgia.Focus();
                return;
            }

            if (phanTramGiam <= 0 || phanTramGiam >= 100)
            {
                MessageBox.Show("Mức giảm giá chỉ được phép từ 1 đến 99");
                txt_mucgiamgia.Focus();
                return;
            }

            DateTime ngayBatDau = dateTimePicker_ngaybd.Value;
            DateTime ngayKetThuc = dateTimePicker_ngaykt.Value;
            if (ngayKetThuc < ngayBatDau)
            {
                MessageBox.Show("Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu");
                return;
            }

            // Tính toán Tình Trạng
            string tinhTrang = GetTinhTrang(ngayBatDau, ngayKetThuc);

            try
            {
                if (txt_makm.Enabled == true) // Thêm mới
                {
                    DataRow dr = db.Dset.Tables["KhuyenMai"].Rows.Find(strmakm);
                    if (dr != null)
                    {
                        MessageBox.Show("Mã khuyến mãi đã tồn tại");
                        return;
                    }

                    DataRow newRow = db.Dset.Tables["KhuyenMai"].NewRow();
                    newRow["MAKM"] = strmakm;
                    newRow["TENKM"] = strTenKM;
                    newRow["PHANTRAMGIAM"] = phanTramGiam;
                    newRow["NGAYBATDAU"] = ngayBatDau;
                    newRow["NGAYKETTHUC"] = ngayKetThuc;
                    newRow["TINHTRANG"] = tinhTrang; // *** ĐÃ THÊM: Gán giá trị cho cột TINHTRANG ***

                    db.Dset.Tables["KhuyenMai"].Rows.Add(newRow);
                }
                else // Sửa
                {
                    DataRow dr = db.Dset.Tables["KhuyenMai"].Rows.Find(strmakm);
                    if (dr == null)
                    {
                        MessageBox.Show("Không tìm thấy mã khuyến mãi này");
                        return;
                    }

                    dr["TENKM"] = strTenKM;
                    dr["PHANTRAMGIAM"] = phanTramGiam;
                    dr["NGAYBATDAU"] = ngayBatDau;
                    dr["NGAYKETTHUC"] = ngayKetThuc;
                    dr["TINHTRANG"] = tinhTrang; // Cập nhật Tình Trạng khi sửa
                }

                SqlCommandBuilder cmdBuilder = new SqlCommandBuilder(ada_KhuyenMai);
                ada_KhuyenMai.Update(db.Dset, "KhuyenMai");

                // Reset lại UI
                btn_luu.Enabled = false;
                btn_xoa.Enabled = false;
                btn_sua.Enabled = false;
                txt_makm.Enabled = false;
                txt_tenkm.Enabled = false;
                txt_mucgiamgia.Enabled = false;
                dateTimePicker_ngaykt.Enabled = false;
                dateTimePicker_ngaybd.Enabled = false;
                dtgv_km.Enabled = true;
                btn_them.Enabled = true;

                LoadDataGridView_KhuyenMai();
                MessageBox.Show("Lưu thành công");
            }
            catch (Exception ex)
            {
                db.Dset.Tables["KhuyenMai"].RejectChanges();
                // Hiển thị lỗi chi tiết để dễ debug hơn
                MessageBox.Show("Lưu thất bại.\nLỗi chi tiết: " + ex.Message);
            }

            SelectRowDefault(strmakm);
            databinding(db.Dset.Tables["KhuyenMai"]); // Quan trọng: Re-bind lại dữ liệu sau khi thêm/sửa thành công
        }


        private void txt_mucgiamgia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txt_mucgiamgia_TextChanged(object sender, EventArgs e)
        {
            // Kiểm tra ràng buộc mức giảm giá khi người dùng nhập
            if (float.TryParse(txt_mucgiamgia.Text, out float mucgiamgia))
            {
                if (mucgiamgia <= 0 || mucgiamgia >= 100)
                {
                    // Không cần xóa Text liền trong TextChanged vì nó sẽ gây loop.
                    // Việc kiểm tra này đã được xử lý trong btn_luu_Click là đủ.
                    // Nếu muốn kiểm tra chặt chẽ hơn, bạn có thể kiểm tra tại sự kiện Leave.
                }
            }
        }

        private void dateTimePicker_ngaykt_ValueChanged(object sender, EventArgs e)
        {
            // Có thể thêm logic kiểm tra ngay ở đây nếu muốn
        }
    }
}