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
    public partial class frmDangNhap : Form
    {
        DBConnect db = new DBConnect();
        private bool isPasswordVisible = false;

        public frmDangNhap()
        {
            InitializeComponent();
            txt_matkhau.PasswordChar = '*';
            SetupPasswordToggle();
        }

        private void SetupPasswordToggle()
        {
            // Tạo nút toggle password
            Button btnTogglePassword = new Button();
            btnTogglePassword.Size = new Size(25, txt_matkhau.Height - 2);
            btnTogglePassword.Location = new Point(txt_matkhau.Width - btnTogglePassword.Width, 1);
            btnTogglePassword.Cursor = Cursors.Default;
            btnTogglePassword.Text = "👁️";
            btnTogglePassword.FlatStyle = FlatStyle.Flat;
            btnTogglePassword.FlatAppearance.BorderSize = 0;
            btnTogglePassword.BackColor = Color.White;
            btnTogglePassword.Click += BtnTogglePassword_Click;

            txt_matkhau.Controls.Add(btnTogglePassword);
            txt_matkhau.Padding = new Padding(0, 0, btnTogglePassword.Width + 5, 0);
        }

        private void BtnTogglePassword_Click(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;
            if (isPasswordVisible)
            {
                txt_matkhau.PasswordChar = '\0';
                ((Button)sender).Text = "🔒";
            }
            else
            {
                txt_matkhau.PasswordChar = '*';
                ((Button)sender).Text = "👁️";
            }
        }

        private void frmDangNhap_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult r;
            r = MessageBox.Show("Bạn có muốn thoát?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (r == DialogResult.No)
                e.Cancel = true;
        }

        private void btn_thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_dangnhap_Click(object sender, EventArgs e)
        {
            string strtendn = txt_tendangnhap.Text.Trim();
            string strmk = txt_matkhau.Text.Trim();

            if (string.IsNullOrEmpty(strtendn))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_tendangnhap.Focus();
                return;
            }

            if (string.IsNullOrEmpty(strmk))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_matkhau.Focus();
                return;
            }

            try
            {
                // Sử dụng parameter để tránh SQL Injection - TẠO PARAMETER MỚI CHO MỖI CÂU LỆNH
                string sql = "SELECT COUNT(*) FROM TaiKhoan WHERE TENTAIKHOAN = @Username AND MATKHAU = @Password";
                SqlParameter[] parameters = {
            new SqlParameter("@Username", strtendn),
            new SqlParameter("@Password", strmk)
        };

                int taikhoan = db.getCountWithParams(sql, parameters);

                if (taikhoan > 0)
                {
                    string sqlvaitro = "SELECT vaitro FROM TaiKhoan WHERE TENTAIKHOAN = @Username";
                    string sqlmanv = "SELECT MANV FROM TaiKhoan WHERE TENTAIKHOAN = @Username";

                    // TẠO PARAMETER MỚI CHO MỖI CÂU LỆNH, KHÔNG DÙNG LẠI
                    SqlParameter[] param1 = { new SqlParameter("@Username", strtendn) };
                    SqlParameter[] param2 = { new SqlParameter("@Username", strtendn) };

                    string manv = db.getRoleWithParams(sqlmanv, param1);
                    string role = db.getRoleWithParams(sqlvaitro, param2);

                    // Kiểm tra role và manv có hợp lệ không
                    if (string.IsNullOrEmpty(role) || string.IsNullOrEmpty(manv))
                    {
                        MessageBox.Show("Thông tin tài khoản không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    frmTrangChu tc = new frmTrangChu(strtendn, role, manv);
                    this.Hide();
                    tc.ShowDialog();
                    this.Show();
                    txt_tendangnhap.Clear();
                    txt_matkhau.Clear();
                    txt_matkhau.PasswordChar = '*';
                    isPasswordVisible = false;
                }
                else
                {
                    MessageBox.Show("Tài khoản hoặc mật khẩu sai!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Lỗi SQL: {sqlEx.Message}\nMã lỗi: {sqlEx.Number}", "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đăng nhập thất bại: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức kiểm tra kết nối database
        private bool TestDatabaseConnection()
        {
            try
            {
                db.openConnect();
                db.closeConnect();
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void txt_matkhau_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btn_dangnhap.PerformClick();
            }
        }

        private void txt_tendangnhap_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                txt_matkhau.Focus();
            }
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            // Đặt focus vào ô tên đăng nhập khi form load
            txt_tendangnhap.Focus();

            // Test connection khi form load (có thể comment lại sau khi fix xong)
            if (!TestDatabaseConnection())
            {
                MessageBox.Show("Cảnh báo: Không thể kết nối đến cơ sở dữ liệu!", "Cảnh báo kết nối",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Thêm nút debug để kiểm tra
        private void btn_debug_Click(object sender, EventArgs e)
        {
            DebugDatabaseInfo();
        }

        private void DebugDatabaseInfo()
        {
            try
            {
                string info = $"Server: {db.StrSeverName}\nDatabase: {db.StrDBName}\n";
                info += $"Connection String: {db.StrConnect}\n";
                info += $"Connection State: {db.Connect.State}";

                MessageBox.Show(info, "Thông tin Database", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi debug: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}