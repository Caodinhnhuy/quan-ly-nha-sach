namespace QL_NhaSach
{
    partial class frmTaiKhoan
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txt_tentk = new System.Windows.Forms.TextBox();
            this.txt_matkhau = new System.Windows.Forms.TextBox();
            this.btn_luu = new System.Windows.Forms.Button();
            this.cbo_vaitro = new System.Windows.Forms.ComboBox();
            this.dtgv_taikhoan = new System.Windows.Forms.DataGridView();
            this.TENTAIKHOAN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.matkhau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vaitro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaNV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_xoa = new System.Windows.Forms.Button();
            this.lbl_vaitro = new System.Windows.Forms.Label();
            this.lbl_matkhau = new System.Windows.Forms.Label();
            this.lbl_taikhoan = new System.Windows.Forms.Label();
            this.btn_sua = new System.Windows.Forms.Button();
            this.lbl_manv = new System.Windows.Forms.Label();
            this.cbo_nhanvien = new System.Windows.Forms.ComboBox();
            this.btn_them = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_taikhoan)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_tentk
            // 
            this.txt_tentk.Enabled = false;
            this.txt_tentk.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.txt_tentk.Location = new System.Drawing.Point(475, 31);
            this.txt_tentk.Margin = new System.Windows.Forms.Padding(4);
            this.txt_tentk.Name = "txt_tentk";
            this.txt_tentk.Size = new System.Drawing.Size(337, 32);
            this.txt_tentk.TabIndex = 1;
            // 
            // txt_matkhau
            // 
            this.txt_matkhau.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.txt_matkhau.Location = new System.Drawing.Point(475, 101);
            this.txt_matkhau.Margin = new System.Windows.Forms.Padding(4);
            this.txt_matkhau.Name = "txt_matkhau";
            this.txt_matkhau.Size = new System.Drawing.Size(337, 32);
            this.txt_matkhau.TabIndex = 3;
            // 
            // btn_luu
            // 
            this.btn_luu.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_luu.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_luu.Image = global::QL_NhaSach.Properties.Resources.icons8_save_48;
            this.btn_luu.Location = new System.Drawing.Point(820, 291);
            this.btn_luu.Margin = new System.Windows.Forms.Padding(4);
            this.btn_luu.Name = "btn_luu";
            this.btn_luu.Size = new System.Drawing.Size(193, 57);
            this.btn_luu.TabIndex = 4;
            this.btn_luu.Text = "Lưu";
            this.btn_luu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_luu.UseVisualStyleBackColor = false;
            this.btn_luu.Click += new System.EventHandler(this.btn_luu_Click);
            // 
            // cbo_vaitro
            // 
            this.cbo_vaitro.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.cbo_vaitro.FormattingEnabled = true;
            this.cbo_vaitro.Location = new System.Drawing.Point(475, 170);
            this.cbo_vaitro.Margin = new System.Windows.Forms.Padding(4);
            this.cbo_vaitro.Name = "cbo_vaitro";
            this.cbo_vaitro.Size = new System.Drawing.Size(337, 32);
            this.cbo_vaitro.TabIndex = 7;
            this.cbo_vaitro.SelectedIndexChanged += new System.EventHandler(this.cbo_vaitro_SelectedIndexChanged);
            // 
            // dtgv_taikhoan
            // 
            this.dtgv_taikhoan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_taikhoan.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TENTAIKHOAN,
            this.matkhau,
            this.vaitro,
            this.MaNV});
            this.dtgv_taikhoan.Location = new System.Drawing.Point(228, 376);
            this.dtgv_taikhoan.Margin = new System.Windows.Forms.Padding(4);
            this.dtgv_taikhoan.Name = "dtgv_taikhoan";
            this.dtgv_taikhoan.RowHeadersWidth = 51;
            this.dtgv_taikhoan.Size = new System.Drawing.Size(795, 290);
            this.dtgv_taikhoan.TabIndex = 8;
            this.dtgv_taikhoan.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_taikhoan_CellClick);
            this.dtgv_taikhoan.SelectionChanged += new System.EventHandler(this.dtgv_taikhoan_SelectionChanged);
            // 
            // TENTAIKHOAN
            // 
            this.TENTAIKHOAN.DataPropertyName = "TENTAIKHOAN";
            this.TENTAIKHOAN.HeaderText = "Tài khoản";
            this.TENTAIKHOAN.MinimumWidth = 6;
            this.TENTAIKHOAN.Name = "TENTAIKHOAN";
            this.TENTAIKHOAN.Width = 150;
            // 
            // matkhau
            // 
            this.matkhau.DataPropertyName = "MATKHAU";
            this.matkhau.HeaderText = "Mật khẩu";
            this.matkhau.MinimumWidth = 6;
            this.matkhau.Name = "matkhau";
            this.matkhau.Width = 150;
            // 
            // vaitro
            // 
            this.vaitro.DataPropertyName = "VAITRO";
            this.vaitro.HeaderText = "Vai trò";
            this.vaitro.MinimumWidth = 6;
            this.vaitro.Name = "vaitro";
            this.vaitro.Width = 150;
            // 
            // MaNV
            // 
            this.MaNV.DataPropertyName = "manv";
            this.MaNV.HeaderText = "Mã nhân viên";
            this.MaNV.MinimumWidth = 6;
            this.MaNV.Name = "MaNV";
            this.MaNV.Width = 125;
            // 
            // btn_xoa
            // 
            this.btn_xoa.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_xoa.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_xoa.Image = global::QL_NhaSach.Properties.Resources.icons8_delete_48;
            this.btn_xoa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_xoa.Location = new System.Drawing.Point(418, 291);
            this.btn_xoa.Margin = new System.Windows.Forms.Padding(4);
            this.btn_xoa.Name = "btn_xoa";
            this.btn_xoa.Size = new System.Drawing.Size(193, 57);
            this.btn_xoa.TabIndex = 9;
            this.btn_xoa.Text = "Xoá";
            this.btn_xoa.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_xoa.UseVisualStyleBackColor = false;
            this.btn_xoa.Click += new System.EventHandler(this.btn_xoa_Click);
            // 
            // lbl_vaitro
            // 
            this.lbl_vaitro.AutoSize = true;
            this.lbl_vaitro.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_vaitro.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_vaitro.Location = new System.Drawing.Point(303, 170);
            this.lbl_vaitro.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_vaitro.Name = "lbl_vaitro";
            this.lbl_vaitro.Size = new System.Drawing.Size(74, 25);
            this.lbl_vaitro.TabIndex = 12;
            this.lbl_vaitro.Text = "Vai trò";
            // 
            // lbl_matkhau
            // 
            this.lbl_matkhau.AutoSize = true;
            this.lbl_matkhau.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_matkhau.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_matkhau.Location = new System.Drawing.Point(303, 101);
            this.lbl_matkhau.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_matkhau.Name = "lbl_matkhau";
            this.lbl_matkhau.Size = new System.Drawing.Size(98, 25);
            this.lbl_matkhau.TabIndex = 11;
            this.lbl_matkhau.Text = "Mật khẩu";
            // 
            // lbl_taikhoan
            // 
            this.lbl_taikhoan.AutoSize = true;
            this.lbl_taikhoan.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_taikhoan.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_taikhoan.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_taikhoan.Location = new System.Drawing.Point(303, 31);
            this.lbl_taikhoan.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_taikhoan.Name = "lbl_taikhoan";
            this.lbl_taikhoan.Size = new System.Drawing.Size(140, 25);
            this.lbl_taikhoan.TabIndex = 10;
            this.lbl_taikhoan.Text = "Tên tài khoản";
            // 
            // btn_sua
            // 
            this.btn_sua.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_sua.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_sua.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_sua.Image = global::QL_NhaSach.Properties.Resources.icons8_update_48;
            this.btn_sua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_sua.Location = new System.Drawing.Point(619, 291);
            this.btn_sua.Margin = new System.Windows.Forms.Padding(4);
            this.btn_sua.Name = "btn_sua";
            this.btn_sua.Size = new System.Drawing.Size(193, 57);
            this.btn_sua.TabIndex = 5;
            this.btn_sua.Text = "Sửa";
            this.btn_sua.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_sua.UseVisualStyleBackColor = false;
            this.btn_sua.Click += new System.EventHandler(this.btn_sua_Click);
            // 
            // lbl_manv
            // 
            this.lbl_manv.AutoSize = true;
            this.lbl_manv.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_manv.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_manv.Location = new System.Drawing.Point(303, 239);
            this.lbl_manv.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_manv.Name = "lbl_manv";
            this.lbl_manv.Size = new System.Drawing.Size(138, 25);
            this.lbl_manv.TabIndex = 13;
            this.lbl_manv.Text = "Mã nhân viên";
            // 
            // cbo_nhanvien
            // 
            this.cbo_nhanvien.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.cbo_nhanvien.FormattingEnabled = true;
            this.cbo_nhanvien.Location = new System.Drawing.Point(475, 231);
            this.cbo_nhanvien.Margin = new System.Windows.Forms.Padding(4);
            this.cbo_nhanvien.Name = "cbo_nhanvien";
            this.cbo_nhanvien.Size = new System.Drawing.Size(337, 32);
            this.cbo_nhanvien.TabIndex = 14;
            // 
            // btn_them
            // 
            this.btn_them.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_them.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_them.Image = global::QL_NhaSach.Properties.Resources.icons8_add_48;
            this.btn_them.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_them.Location = new System.Drawing.Point(228, 291);
            this.btn_them.Margin = new System.Windows.Forms.Padding(4);
            this.btn_them.Name = "btn_them";
            this.btn_them.Size = new System.Drawing.Size(181, 57);
            this.btn_them.TabIndex = 15;
            this.btn_them.Text = "Thêm";
            this.btn_them.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_them.UseVisualStyleBackColor = false;
            this.btn_them.Click += new System.EventHandler(this.btn_them_Click);
            // 
            // frmTaiKhoan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1355, 724);
            this.Controls.Add(this.btn_them);
            this.Controls.Add(this.cbo_nhanvien);
            this.Controls.Add(this.lbl_manv);
            this.Controls.Add(this.lbl_vaitro);
            this.Controls.Add(this.lbl_matkhau);
            this.Controls.Add(this.lbl_taikhoan);
            this.Controls.Add(this.btn_xoa);
            this.Controls.Add(this.dtgv_taikhoan);
            this.Controls.Add(this.cbo_vaitro);
            this.Controls.Add(this.btn_sua);
            this.Controls.Add(this.btn_luu);
            this.Controls.Add(this.txt_matkhau);
            this.Controls.Add(this.txt_tentk);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmTaiKhoan";
            this.Text = "frmTaiKhoan";
            this.Load += new System.EventHandler(this.frmTaiKhoan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_taikhoan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txt_tentk;
        private System.Windows.Forms.TextBox txt_matkhau;
        private System.Windows.Forms.Button btn_luu;
        private System.Windows.Forms.Button btn_sua;
        private System.Windows.Forms.ComboBox cbo_vaitro;
        private System.Windows.Forms.DataGridView dtgv_taikhoan;
        private System.Windows.Forms.Button btn_xoa;
        private System.Windows.Forms.Label lbl_vaitro;
        private System.Windows.Forms.Label lbl_matkhau;
        private System.Windows.Forms.Label lbl_taikhoan;
        private System.Windows.Forms.DataGridViewTextBoxColumn TENTAIKHOAN;
        private System.Windows.Forms.DataGridViewTextBoxColumn matkhau;
        private System.Windows.Forms.DataGridViewTextBoxColumn vaitro;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaNV;
        private System.Windows.Forms.Label lbl_manv;
        private System.Windows.Forms.ComboBox cbo_nhanvien;
        private System.Windows.Forms.Button btn_them;
    }
}