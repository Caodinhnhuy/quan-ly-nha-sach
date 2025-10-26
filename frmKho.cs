using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using System.IO;

namespace QL_NhaSach
{
    public partial class frmKho : Form
    {
        DBConnect db = new DBConnect();

        public frmKho()
        {
            InitializeComponent();
        }

        private void frmKho_Load(object sender, EventArgs e)
        {
            try
            {
                dtgv_kho.AutoGenerateColumns = false;
                if (dtgv_kho.Columns.Count == 0)
                {
                    CreateDataGridViewColumns();
                }

                // Gắn event highlight sau khi binding dữ liệu xong
                dtgv_kho.DataBindingComplete += (s, ev) => HighlightSoLuongThap();

                // Load dữ liệu ban đầu
                LoadDataKho();
                LoadTheLoai();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải form: " + ex.Message);
            }
        }
        private void HighlightSoLuongThap()
        {
            foreach (DataGridViewRow row in dtgv_kho.Rows)
            {
                if (row.Cells["SL"].Value != null) // dùng tên cột của DataGridView
                {
                    int sl;
                    if (int.TryParse(row.Cells["SL"].Value.ToString(), out sl))
                    {
                        if (sl < 20)
                        {
                            row.DefaultCellStyle.BackColor = Color.Red;
                            row.DefaultCellStyle.ForeColor = Color.White;
                        }
                        else if (sl < 50)
                        {
                            row.DefaultCellStyle.BackColor = Color.Yellow;
                            row.DefaultCellStyle.ForeColor = Color.Black;
                        }
                        else
                        {
                            // reset lại màu bình thường
                            row.DefaultCellStyle.BackColor = Color.White;
                            row.DefaultCellStyle.ForeColor = Color.Black;
                        }
                    }
                }
            }
        }


        private void CreateDataGridViewColumns()
        {
            // Xóa các columns cũ nếu có
            dtgv_kho.Columns.Clear();

            // Thêm các columns
            dtgv_kho.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colMaSach",
                HeaderText = "Mã sách",
                DataPropertyName = "MASACH",
                Width = 100
            });

            dtgv_kho.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colTenSach",
                HeaderText = "Tên sách",
                DataPropertyName = "TENSACH",
                Width = 200
            });

            dtgv_kho.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colTheLoai",
                HeaderText = "Thể loại",
                DataPropertyName = "TENTL",
                Width = 150
            });

            dtgv_kho.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colSoLuong",
                HeaderText = "Số lượng",
                DataPropertyName = "SL",
                Width = 80
            });
        }

        private void LoadDataKho()
        {
            try
            {
                // XÓA DataTable cũ trong DataSet trước khi load mới
                if (db.Dset.Tables.Contains("SACH"))
                {
                    db.Dset.Tables.Remove("SACH");
                }

                string sql = @"SELECT SACH.MASACH, SACH.TENSACH, THELOAI.TENTL, SACH.SL
                              FROM SACH
                              JOIN THELOAI ON SACH.MATL = THELOAI.MATL";

                DataTable dt = db.getDataTable(sql, "SACH");

                if (dt != null && dt.Rows.Count > 0)
                {
                    dtgv_kho.DataSource = dt;
                }
                else
                {
                    dtgv_kho.DataSource = null;
                    MessageBox.Show("Không có dữ liệu sách trong kho.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu kho: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTheLoai()
        {
            try
            {
                // XÓA DataTable cũ trong DataSet trước khi load mới
                if (db.Dset.Tables.Contains("THELOAI"))
                {
                    db.Dset.Tables.Remove("THELOAI");
                }

                string sql = "SELECT MATL, TENTL FROM THELOAI";
                DataTable dt = db.getDataTable(sql, "THELOAI");

                if (dt != null && dt.Rows.Count > 0)
                {
                    cbo_theloai.DataSource = dt;
                    cbo_theloai.DisplayMember = "TENTL";
                    cbo_theloai.ValueMember = "MATL";
                    cbo_theloai.SelectedIndex = -1;
                }
                else
                {
                    MessageBox.Show("Không có dữ liệu thể loại.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thể loại: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🔎 Tìm kiếm theo mã sách khi gõ
        private void txt_timmasach_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string masach = txt_timmasach.Text.Trim();

                if (string.IsNullOrEmpty(masach))
                {
                    LoadDataKho(); // Nếu xóa hết text thì load lại toàn bộ
                    return;
                }

                // XÓA DataTable cũ trong DataSet trước khi tìm kiếm
                if (db.Dset.Tables.Contains("SACH_TimMa"))
                {
                    db.Dset.Tables.Remove("SACH_TimMa");
                }

                string sql = @"SELECT SACH.MASACH, SACH.TENSACH, THELOAI.TENTL, SACH.SL
                              FROM SACH
                              JOIN THELOAI ON SACH.MATL = THELOAI.MATL 
                              WHERE SACH.MASACH LIKE '%" + masach + "%'";

                DataTable dt = db.getDataTable(sql, "SACH_TimMa");
                dtgv_kho.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm mã sách: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🔎 Tìm kiếm theo tên sách khi gõ
        private void txt_timtensach_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string tensach = txt_timtensach.Text.Trim();

                if (string.IsNullOrEmpty(tensach))
                {
                    LoadDataKho(); // Nếu xóa hết text thì load lại toàn bộ
                    return;
                }

                // XÓA DataTable cũ trong DataSet trước khi tìm kiếm
                if (db.Dset.Tables.Contains("SACH_TimTen"))
                {
                    db.Dset.Tables.Remove("SACH_TimTen");
                }

                string sql = @"SELECT SACH.MASACH, SACH.TENSACH, THELOAI.TENTL, SACH.SL
                              FROM SACH
                              JOIN THELOAI ON SACH.MATL = THELOAI.MATL 
                              WHERE SACH.TENSACH LIKE N'%" + tensach + "%'";

                DataTable dt = db.getDataTable(sql, "SACH_TimTen");
                dtgv_kho.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm tên sách: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🔎 Lọc theo thể loại khi chọn combobox
        private void cbo_theloai_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cbo_theloai.SelectedIndex == -1)
                {
                    LoadDataKho(); // Load lại toàn bộ dữ liệu
                    return;
                }

                // XÓA DataTable cũ trong DataSet trước khi lọc
                if (db.Dset.Tables.Contains("SACH_TimTL"))
                {
                    db.Dset.Tables.Remove("SACH_TimTL");
                }

                string matl = cbo_theloai.SelectedValue.ToString();
                string sql = @"SELECT SACH.MASACH, SACH.TENSACH, THELOAI.TENTL, SACH.SL
                              FROM SACH
                              JOIN THELOAI ON SACH.MATL = THELOAI.MATL 
                              WHERE THELOAI.MATL = '" + matl + "'";

                DataTable dt = db.getDataTable(sql, "SACH_TimTL");
                dtgv_kho.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lọc thể loại: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🔎 Nút tìm kiếm tổng hợp
        private void btn_timkiem_Click(object sender, EventArgs e)
        {
            try
            {
                string masach = txt_timmasach.Text.Trim();
                string tensach = txt_timtensach.Text.Trim();
                string matl = (cbo_theloai.SelectedIndex != -1) ? cbo_theloai.SelectedValue.ToString() : "";

                // XÓA DataTable cũ trong DataSet trước khi tìm kiếm
                if (db.Dset.Tables.Contains("SACH_TimKiem"))
                {
                    db.Dset.Tables.Remove("SACH_TimKiem");
                }

                string sql = @"SELECT SACH.MASACH, SACH.TENSACH, THELOAI.TENTL, SACH.SL
                              FROM SACH
                              JOIN THELOAI ON SACH.MATL = THELOAI.MATL 
                              WHERE 1=1";

                if (!string.IsNullOrEmpty(masach))
                    sql += " AND SACH.MASACH LIKE '%" + masach + "%'";
                if (!string.IsNullOrEmpty(tensach))
                    sql += " AND SACH.TENSACH LIKE N'%" + tensach + "%'";
                if (!string.IsNullOrEmpty(matl))
                    sql += " AND THELOAI.MATL = '" + matl + "'";

                DataTable dt = db.getDataTable(sql, "SACH_TimKiem");
                dtgv_kho.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🔄 Nút làm mới - SỬA LẠI PHƯƠNG THỨC NÀY
        private void btn_lammoi_Click(object sender, EventArgs e)
        {
            try
            {
                // Xóa dữ liệu tìm kiếm
                txt_timmasach.Clear();
                txt_timtensach.Clear();
                cbo_theloai.SelectedIndex = -1;

                // XÓA TẤT CẢ CÁC DATATABLE LIÊN QUAN TRONG DATASET
                string[] tablesToRemove = { "SACH", "SACH_TimMa", "SACH_TimTen", "SACH_TimTL", "SACH_TimKiem" };

                foreach (string tableName in tablesToRemove)
                {
                    if (db.Dset.Tables.Contains(tableName))
                    {
                        db.Dset.Tables.Remove(tableName);
                    }
                }

                // Load lại dữ liệu gốc
                LoadDataKho();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi làm mới: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 📊 Xuất báo cáo Excel
        private void ExportToExcel(DataGridView dgv, string sheetName)
        {
            try
            {
                if (dgv.Rows.Count == 0 || dgv.DataSource == null)
                {
                    MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*";
                saveDialog.FilterIndex = 1;
                saveDialog.FileName = sheetName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    using (ExcelPackage excelPackage = new ExcelPackage())
                    {
                        ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add(sheetName);

                        // Xuất header
                        for (int i = 0; i < dgv.Columns.Count; i++)
                        {
                            worksheet.Cells[1, i + 1].Value = dgv.Columns[i].HeaderText;
                            worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                            worksheet.Cells[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                            worksheet.Cells[1, i + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }

                        // Xuất nội dung
                        for (int i = 0; i < dgv.Rows.Count; i++)
                        {
                            for (int j = 0; j < dgv.Columns.Count; j++)
                            {
                                object cellValue = dgv.Rows[i].Cells[j].Value;
                                if (cellValue != null)
                                {
                                    if (dgv.Columns[j].HeaderText.Contains("Số lượng") ||
                                        dgv.Columns[j].ValueType == typeof(int) ||
                                        dgv.Columns[j].ValueType == typeof(decimal))
                                    {
                                        if (decimal.TryParse(cellValue.ToString(), out decimal numValue))
                                        {
                                            worksheet.Cells[i + 2, j + 1].Value = numValue;
                                            worksheet.Cells[i + 2, j + 1].Style.Numberformat.Format = "#,##0";
                                        }
                                        else
                                        {
                                            worksheet.Cells[i + 2, j + 1].Value = cellValue.ToString();
                                        }
                                    }
                                    else
                                    {
                                        worksheet.Cells[i + 2, j + 1].Value = cellValue.ToString();
                                    }
                                }
                            }
                        }

                        // Autofit + border
                        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                        using (ExcelRange range = worksheet.Cells[1, 1, dgv.Rows.Count + 1, dgv.Columns.Count])
                        {
                            range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                            range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                            range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                            range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        }

                        // Lưu file
                        FileInfo excelFile = new FileInfo(saveDialog.FileName);
                        excelPackage.SaveAs(excelFile);

                        MessageBox.Show("Xuất file thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi khi xuất file: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btn_xuatbaocao_Click(object sender, EventArgs e)
        {
            ExportToExcel(dtgv_kho, "BaoCaoKho");
        }

        private void dtgv_kho_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Có thể để trống, chỉ cần hiển thị dữ liệu
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Nếu label không cần xử lý gì thì để trống
        }
    }
}