using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QL_NhaSach
{
    public partial class frmPhieuNhap : Form
    {
        DBConnect db = new DBConnect();

        // Biến lưu Mã Nhân Viên (MANV)
        private string manv;

        // Biến cờ để kiểm soát việc tự động thay đổi giá trị
        private bool isChangingSelection = false;

        // Biến để theo dõi trạng thái hiện tại
        private bool isAddingNew = false;
        private bool isEditing = false;

        public frmPhieuNhap()
        {
            InitializeComponent();
        }

        public frmPhieuNhap(string maNV)
        {
            InitializeComponent();
            this.manv = maNV;
        }

        // Hàm tạo Mã Phiếu Nhập mới
        private void GenerateNewMaPN()
        {
            Random rd = new Random();
            string newMaPN;
            do
            {
                newMaPN = "PN" + rd.Next(0, 999999).ToString("D6");
            } while (db.checkExit("PHIEUNHAP", "MAPN", newMaPN));

            txt_maphieu.Text = newMaPN;
        }

        private void frmPhieuNhap_Load(object sender, EventArgs e)
        {
            LoadDataGridView_PN();
            LoadCombobox_Sach();
            ResetControl();

            txt_nhanvien.Text = manv;
            GenerateNewMaPN();
        }

        // LOAD DATAGRIDVIEW - TẠO MỚI HOÀN TOÀN MỖI LẦN
        private void LoadDataGridView_PN()
        {
            try
            {
                // Query lấy dữ liệu chi tiết phiếu nhập
                string strSQL = @"
            SELECT CTPN.MAPN,
                   PN.NGAYNHAP,
                   CTPN.MASACH,
                   S.TENSACH,
                   CTPN.SOLUONG,
                   CTPN.GIANHAP,
               CTPN.THANHTIEN
            FROM CHITIETPHIEUNHAP CTPN
            JOIN SACH S ON CTPN.MASACH = S.MASACH
            JOIN PHIEUNHAP PN ON CTPN.MAPN = PN.MAPN
            ORDER BY PN.NGAYNHAP DESC, CTPN.MAPN";

                // LẤY DATATABLE MỚI HOÀN TOÀN - KHÔNG DÙNG CACHE
                DataTable dt = db.getDataTable(strSQL, "CHITIETPHIEUNHAP_NEW");

                // GÁN DATASOURCE MỚI HOÀN TOÀN
                dtgv_ctpn.DataSource = null;
                dtgv_ctpn.DataSource = dt;
                dtgv_ctpn.AutoGenerateColumns = false;

                // Clear selection
                dtgv_ctpn.ClearSelection();

                // Xóa DataTable cũ khỏi Dataset để tránh trùng lặp
                if (db.Dset.Tables.Contains("CHITIETPHIEUNHAP_NEW"))
                {
                    db.Dset.Tables.Remove("CHITIETPHIEUNHAP_NEW");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        private void LoadCombobox_Sach()
        {
            string sql = "SELECT MASACH, TENSACH FROM SACH";
            DataTable dtb = db.getDataTable(sql, "SACH");

            cbo_masach.DataSource = dtb;
            cbo_masach.DisplayMember = "MASACH";
            cbo_masach.ValueMember = "MASACH";
            cbo_masach.SelectedIndex = -1;
        }

        private void ResetControl()
        {
            // Clear tất cả controls
            ClearAllDataBindings();
            ClearAllControls();

            // Set trạng thái controls
            txt_maphieu.Enabled = false;
            txt_nhanvien.Enabled = false;
            dtp_ngaynhap.Enabled = false;
            cbo_masach.Enabled = false;
            txt_soluong.Enabled = false;
            txt_gianhap.Enabled = false;
            txt_tensach.Enabled = false;

            // Set trạng thái buttons
            btn_them.Enabled = true;
            btn_luu.Enabled = false;
            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;

            isAddingNew = false;
            isEditing = false;
            dtgv_ctpn.Enabled = true;

            // Generate mã phiếu nhập mới cho lần thêm tiếp theo
            GenerateNewMaPN();
            txt_nhanvien.Text = manv;
        }

        private void ClearAllDataBindings()
        {
            // XÓA TẤT CẢ DATABINDINGS
            foreach (Control control in this.Controls)
            {
                control.DataBindings.Clear();
            }

            // Xóa riêng các control chính để chắc chắn
            txt_maphieu.DataBindings.Clear();
            dtp_ngaynhap.DataBindings.Clear();
            cbo_masach.DataBindings.Clear();
            txt_soluong.DataBindings.Clear();
            txt_gianhap.DataBindings.Clear();
            txt_tensach.DataBindings.Clear();
        }

        private void ClearAllControls()
        {
            // CHỈ CLEAR KHI KHÔNG Ở CHẾ ĐỘ THÊM/ SỬA
            if (!isAddingNew && !isEditing)
            {
                txt_soluong.Clear();
                txt_gianhap.Clear();
                txt_tensach.Clear();
                cbo_masach.SelectedIndex = -1;
                dtp_ngaynhap.Value = DateTime.Now;
            }
        }

        // --- SỰ KIỆN TƯƠNG TÁC SÁCH ---
        private void cbo_masach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isChangingSelection) return;

            if (cbo_masach.SelectedIndex >= 0)
            {
                isChangingSelection = true;
                DataRowView row = (DataRowView)cbo_masach.SelectedItem;
                txt_tensach.Text = row["TENSACH"].ToString();
                isChangingSelection = false;
            }
            else
            {
                txt_tensach.Clear();
            }
        }

        private void txt_tensach_TextChanged(object sender, EventArgs e)
        {
            if (isChangingSelection) return;

            string tenSachInput = txt_tensach.Text.Trim();
            if (string.IsNullOrEmpty(tenSachInput))
            {
                isChangingSelection = true;
                cbo_masach.SelectedIndex = -1;
                isChangingSelection = false;
                return;
            }

            isChangingSelection = true;
            bool found = false;
            string tenSachLower = tenSachInput.ToLower();

            foreach (DataRowView item in cbo_masach.Items)
            {
                string tenSachDB = item["TENSACH"].ToString().ToLower();
                if (tenSachDB.StartsWith(tenSachLower))
                {
                    cbo_masach.SelectedValue = item["MASACH"].ToString();
                    found = true;
                    break;
                }
            }

            if (!found) cbo_masach.SelectedIndex = -1;
            isChangingSelection = false;
        }

        private void txt_tensach_Leave(object sender, EventArgs e)
        {
            if (isChangingSelection) return;

            string tenSachInput = txt_tensach.Text.Trim();
            if (string.IsNullOrEmpty(tenSachInput))
            {
                isChangingSelection = true;
                cbo_masach.SelectedIndex = -1;
                isChangingSelection = false;
                return;
            }

            isChangingSelection = true;
            bool found = false;

            foreach (DataRowView item in cbo_masach.Items)
            {
                string tenSachDB = item["TENSACH"].ToString();
                if (string.Equals(tenSachDB, tenSachInput, StringComparison.OrdinalIgnoreCase))
                {
                    cbo_masach.SelectedValue = item["MASACH"].ToString();
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                MessageBox.Show("Tên sách không tồn tại!", "Thông báo");
                cbo_masach.SelectedIndex = -1;
                txt_tensach.Clear();
            }

            isChangingSelection = false;
        }

        // --- SỰ KIỆN NÚT ---
        private void btn_them_Click(object sender, EventArgs e)
        {
            ClearAllDataBindings();
            ClearAllControls();

            btn_luu.Enabled = true;
            btn_xoa.Enabled = false;
            btn_sua.Enabled = false;
            btn_them.Enabled = false;

            txt_maphieu.Enabled = false;
            txt_nhanvien.Enabled = false;
            dtp_ngaynhap.Enabled = true;
            cbo_masach.Enabled = true;
            txt_soluong.Enabled = true;
            txt_gianhap.Enabled = true;
            txt_tensach.Enabled = true;

            dtgv_ctpn.Enabled = false;

            GenerateNewMaPN();
            txt_nhanvien.Text = manv;
            dtp_ngaynhap.Value = DateTime.Now;

            cbo_masach.SelectedIndex = -1;
            txt_soluong.Clear();
            txt_gianhap.Clear();
            txt_tensach.Clear();

            isAddingNew = true;
            isEditing = false;
            txt_tensach.Focus();
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_maphieu.Text.Trim()) || cbo_masach.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập để sửa");
                return;
            }

            btn_luu.Enabled = true;
            btn_them.Enabled = false;
            dtp_ngaynhap.Enabled = false;
            cbo_masach.Enabled = false;
            txt_soluong.Enabled = true;
            txt_gianhap.Enabled = true;
            txt_tensach.Enabled = false;

            isAddingNew = false;
            isEditing = true;
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            string maPN = txt_maphieu.Text.Trim();
            string maSach = cbo_masach.SelectedValue?.ToString();

            if (string.IsNullOrEmpty(maPN) || string.IsNullOrEmpty(maSach))
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập để xóa");
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xoá?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                db.openConnect();

                // Lấy số lượng trước khi xóa để cập nhật lại tồn kho
                int soluong = 0;
                using (SqlCommand cmdGetQty = new SqlCommand("SELECT SOLUONG FROM CHITIETPHIEUNHAP WHERE MAPN=@MAPN AND MASACH=@MASACH", db.Connect))
                {
                    cmdGetQty.Parameters.AddWithValue("@MAPN", maPN);
                    cmdGetQty.Parameters.AddWithValue("@MASACH", maSach);
                    object result = cmdGetQty.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        soluong = Convert.ToInt32(result);
                    }
                }

                using (SqlTransaction tr = db.Connect.BeginTransaction())
                {
                    // Xóa chi tiết phiếu nhập
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM CHITIETPHIEUNHAP WHERE MAPN=@MAPN AND MASACH=@MASACH", db.Connect, tr))
                    {
                        cmd.Parameters.AddWithValue("@MAPN", maPN);
                        cmd.Parameters.AddWithValue("@MASACH", maSach);
                        int affected = cmd.ExecuteNonQuery();

                        if (affected > 0)
                        {
                            // Cập nhật lại tồn kho sách
                            using (SqlCommand cmdUpS = new SqlCommand("UPDATE SACH SET SL = SL - @SL WHERE MASACH=@MASACH", db.Connect, tr))
                            {
                                cmdUpS.Parameters.AddWithValue("@SL", soluong);
                                cmdUpS.Parameters.AddWithValue("@MASACH", maSach);
                                cmdUpS.ExecuteNonQuery();
                            }

                            // Kiểm tra xem phiếu nhập còn chi tiết nào không
                            using (SqlCommand cmdCheck = new SqlCommand("SELECT COUNT(*) FROM CHITIETPHIEUNHAP WHERE MAPN=@MAPN", db.Connect, tr))
                            {
                                cmdCheck.Parameters.AddWithValue("@MAPN", maPN);
                                int count = Convert.ToInt32(cmdCheck.ExecuteScalar());

                                if (count == 0)
                                {
                                    using (SqlCommand cmdDelPN = new SqlCommand("DELETE FROM PHIEUNHAP WHERE MAPN=@MAPN", db.Connect, tr))
                                    {
                                        cmdDelPN.Parameters.AddWithValue("@MAPN", maPN);
                                        cmdDelPN.ExecuteNonQuery();
                                    }
                                }
                            }

                            tr.Commit();
                            MessageBox.Show("Xóa thành công");

                            // LOAD LẠI DỮ LIỆU MỚI HOÀN TOÀN
                            LoadDataGridView_PN();
                            ResetControl();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy dòng để xóa");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xóa thất bại: " + ex.Message);
            }
            finally
            {
                db.closeConnect();
            }
        }

        private void btn_luu_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            btn_luu.Enabled = false;

            try
            {
                string maPN = txt_maphieu.Text.Trim();
                string maSach = cbo_masach.SelectedValue?.ToString();

                // VALIDATION
                if (string.IsNullOrEmpty(maSach))
                {
                    MessageBox.Show("Chưa chọn sách");
                    this.Cursor = Cursors.Default;
                    btn_luu.Enabled = true;
                    return;
                }

                if (!int.TryParse(txt_soluong.Text.Trim(), out int soluong) || soluong <= 0)
                {
                    MessageBox.Show("Số lượng không hợp lệ");
                    this.Cursor = Cursors.Default;
                    btn_luu.Enabled = true;
                    return;
                }

                if (!int.TryParse(txt_gianhap.Text.Trim(), out int gianhap) || gianhap < 0)
                {
                    MessageBox.Show("Giá không hợp lệ");
                    this.Cursor = Cursors.Default;
                    btn_luu.Enabled = true;
                    return;
                }

                DateTime ngay = dtp_ngaynhap.Value;

                db.openConnect();
                using (SqlTransaction tr = db.Connect.BeginTransaction())
                {
                    if (isAddingNew)
                    {
                        // THÊM MỚI HOÀN TOÀN
                        using (SqlCommand cmdInsPN = new SqlCommand("INSERT INTO PHIEUNHAP(MAPN, NGAYNHAP, MANV) VALUES(@MAPN, @NGAY, @MANV)", db.Connect, tr))
                        {
                            cmdInsPN.Parameters.AddWithValue("@MAPN", maPN);
                            cmdInsPN.Parameters.AddWithValue("@NGAY", ngay.Date);
                            cmdInsPN.Parameters.AddWithValue("@MANV", manv);
                            cmdInsPN.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdIns = new SqlCommand("INSERT INTO CHITIETPHIEUNHAP(MAPN, MASACH, SOLUONG, GIANHAP) VALUES(@MAPN, @MASACH, @SOLUONG, @GIANHAP)", db.Connect, tr))
                        {
                            cmdIns.Parameters.AddWithValue("@MAPN", maPN);
                            cmdIns.Parameters.AddWithValue("@MASACH", maSach);
                            cmdIns.Parameters.AddWithValue("@SOLUONG", soluong);
                            cmdIns.Parameters.AddWithValue("@GIANHAP", gianhap);
                            cmdIns.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdUpS = new SqlCommand("UPDATE SACH SET SL = SL + @SLNHAP WHERE MASACH=@MASACH", db.Connect, tr))
                        {
                            cmdUpS.Parameters.AddWithValue("@SLNHAP", soluong);
                            cmdUpS.Parameters.AddWithValue("@MASACH", maSach);
                            cmdUpS.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // SỬA - CẬP NHẬT HOÀN TOÀN
                        using (SqlCommand cmdUpdPN = new SqlCommand("UPDATE PHIEUNHAP SET NGAYNHAP=@NGAY WHERE MAPN=@MAPN", db.Connect, tr))
                        {
                            cmdUpdPN.Parameters.AddWithValue("@NGAY", ngay.Date);
                            cmdUpdPN.Parameters.AddWithValue("@MAPN", maPN);
                            cmdUpdPN.ExecuteNonQuery();
                        }

                        // Kiểm tra xem chi tiết đã tồn tại chưa
                        int oldQty = 0;
                        using (SqlCommand cmd = new SqlCommand("SELECT SOLUONG FROM CHITIETPHIEUNHAP WHERE MAPN=@MAPN AND MASACH=@MASACH", db.Connect, tr))
                        {
                            cmd.Parameters.AddWithValue("@MAPN", maPN);
                            cmd.Parameters.AddWithValue("@MASACH", maSach);
                            object o = cmd.ExecuteScalar();
                            if (o != null && o != DBNull.Value)
                                oldQty = Convert.ToInt32(o);
                        }

                        if (oldQty > 0)
                        {
                            // Cập nhật chi tiết
                            using (SqlCommand cmdUpd = new SqlCommand("UPDATE CHITIETPHIEUNHAP SET SOLUONG=@SOLUONG, GIANHAP=@GIANHAP WHERE MAPN=@MAPN AND MASACH=@MASACH", db.Connect, tr))
                            {
                                cmdUpd.Parameters.AddWithValue("@SOLUONG", soluong);
                                cmdUpd.Parameters.AddWithValue("@GIANHAP", gianhap);
                                cmdUpd.Parameters.AddWithValue("@MAPN", maPN);
                                cmdUpd.Parameters.AddWithValue("@MASACH", maSach);
                                cmdUpd.ExecuteNonQuery();
                            }

                            // Cập nhật tồn kho
                            int delta = soluong - oldQty;
                            if (delta != 0)
                            {
                                using (SqlCommand cmdUpS = new SqlCommand("UPDATE SACH SET SL = SL + @delta WHERE MASACH=@MASACH", db.Connect, tr))
                                {
                                    cmdUpS.Parameters.AddWithValue("@delta", delta);
                                    cmdUpS.Parameters.AddWithValue("@MASACH", maSach);
                                    cmdUpS.ExecuteNonQuery();
                                }
                            }
                        }
                        else
                        {
                            // Thêm mới chi tiết
                            using (SqlCommand cmdIns = new SqlCommand("INSERT INTO CHITIETPHIEUNHAP(MAPN, MASACH, SOLUONG, GIANHAP) VALUES(@MAPN, @MASACH, @SOLUONG, @GIANHAP)", db.Connect, tr))
                            {
                                cmdIns.Parameters.AddWithValue("@MAPN", maPN);
                                cmdIns.Parameters.AddWithValue("@MASACH", maSach);
                                cmdIns.Parameters.AddWithValue("@SOLUONG", soluong);
                                cmdIns.Parameters.AddWithValue("@GIANHAP", gianhap);
                                cmdIns.ExecuteNonQuery();
                            }

                            using (SqlCommand cmdUpS = new SqlCommand("UPDATE SACH SET SL = SL + @SLNHAP WHERE MASACH=@MASACH", db.Connect, tr))
                            {
                                cmdUpS.Parameters.AddWithValue("@SLNHAP", soluong);
                                cmdUpS.Parameters.AddWithValue("@MASACH", maSach);
                                cmdUpS.ExecuteNonQuery();
                            }
                        }
                    }

                    tr.Commit();
                }

                MessageBox.Show("Lưu thành công");

                // LOAD LẠI DỮ LIỆU MỚI HOÀN TOÀN - QUAN TRỌNG
                LoadDataGridView_PN();
                ResetControl();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lưu thất bại: " + ex.Message);
                btn_luu.Enabled = true;
            }
            finally
            {
                db.closeConnect();
                this.Cursor = Cursors.Default;
            }
        }

        // --- SỰ KIỆN DATAGRIDVIEW ---
        private void dtgv_ctpn_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                ClearAllDataBindings();

                DataGridViewRow row = dtgv_ctpn.Rows[e.RowIndex];

                // GÁN TRỰC TIẾP GIÁ TRỊ - KHÔNG DÙNG BINDING
                txt_maphieu.Text = row.Cells["MAPN"].Value?.ToString() ?? "";

                if (row.Cells["NGAYNHAP"].Value != null && row.Cells["NGAYNHAP"].Value != DBNull.Value)
                {
                    dtp_ngaynhap.Value = Convert.ToDateTime(row.Cells["NGAYNHAP"].Value);
                }
                else
                {
                    dtp_ngaynhap.Value = DateTime.Now;
                }

                cbo_masach.SelectedValue = row.Cells["MASACH"].Value?.ToString() ?? "";
                txt_soluong.Text = row.Cells["SOLUONG"].Value?.ToString() ?? "";
                txt_gianhap.Text = row.Cells["GIANHAP"].Value?.ToString() ?? "";

                // Cập nhật tên sách
                if (cbo_masach.SelectedIndex != -1)
                {
                    cbo_masach_SelectedIndexChanged(cbo_masach, EventArgs.Empty);
                }

                btn_xoa.Enabled = true;
                btn_sua.Enabled = true;
                btn_luu.Enabled = false;
                btn_them.Enabled = true;

                isAddingNew = false;
                isEditing = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn dòng: " + ex.Message);
            }
        }

        private void label5_Click(object sender, EventArgs e) { }
        private void txt_maphieu_TextChanged(object sender, EventArgs e) { }
        private void txt_nhanvien_TextChanged(object sender, EventArgs e) { }
    }
}