namespace QL_NhaSach
{
    partial class frmNhanVien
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
            this.txt_manv = new System.Windows.Forms.TextBox();
            this.txt_tennv = new System.Windows.Forms.TextBox();
            this.cbo_gt = new System.Windows.Forms.ComboBox();
            this.msk_sdt = new System.Windows.Forms.MaskedTextBox();
            this.dtgv_nhanvien = new System.Windows.Forms.DataGridView();
            this.manv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Tennv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Gioitinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sdt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lbl_sdt = new System.Windows.Forms.Label();
            this.lbl_gioitinh = new System.Windows.Forms.Label();
            this.lbl_tennv = new System.Windows.Forms.Label();
            this.lbl_manv = new System.Windows.Forms.Label();
            this.btn_luu = new System.Windows.Forms.Button();
            this.btn_sua = new System.Windows.Forms.Button();
            this.btn_xoa = new System.Windows.Forms.Button();
            this.btn_them = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_nhanvien)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_manv
            // 
            this.txt_manv.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.txt_manv.Location = new System.Drawing.Point(540, 39);
            this.txt_manv.Margin = new System.Windows.Forms.Padding(4);
            this.txt_manv.Name = "txt_manv";
            this.txt_manv.Size = new System.Drawing.Size(415, 32);
            this.txt_manv.TabIndex = 4;
            // 
            // txt_tennv
            // 
            this.txt_tennv.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.txt_tennv.Location = new System.Drawing.Point(540, 101);
            this.txt_tennv.Margin = new System.Windows.Forms.Padding(4);
            this.txt_tennv.Name = "txt_tennv";
            this.txt_tennv.Size = new System.Drawing.Size(415, 32);
            this.txt_tennv.TabIndex = 5;
            // 
            // cbo_gt
            // 
            this.cbo_gt.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.cbo_gt.FormattingEnabled = true;
            this.cbo_gt.Location = new System.Drawing.Point(540, 167);
            this.cbo_gt.Margin = new System.Windows.Forms.Padding(4);
            this.cbo_gt.Name = "cbo_gt";
            this.cbo_gt.Size = new System.Drawing.Size(415, 32);
            this.cbo_gt.TabIndex = 6;
            // 
            // msk_sdt
            // 
            this.msk_sdt.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.msk_sdt.Location = new System.Drawing.Point(540, 223);
            this.msk_sdt.Margin = new System.Windows.Forms.Padding(4);
            this.msk_sdt.Mask = "0000000000";
            this.msk_sdt.Name = "msk_sdt";
            this.msk_sdt.Size = new System.Drawing.Size(415, 32);
            this.msk_sdt.TabIndex = 7;
            this.msk_sdt.Click += new System.EventHandler(this.msk_sdt_Click);
            this.msk_sdt.Enter += new System.EventHandler(this.msk_sdt_Enter);
            // 
            // dtgv_nhanvien
            // 
            this.dtgv_nhanvien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_nhanvien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.manv,
            this.Tennv,
            this.Gioitinh,
            this.sdt});
            this.dtgv_nhanvien.Location = new System.Drawing.Point(264, 367);
            this.dtgv_nhanvien.Margin = new System.Windows.Forms.Padding(4);
            this.dtgv_nhanvien.Name = "dtgv_nhanvien";
            this.dtgv_nhanvien.RowHeadersWidth = 51;
            this.dtgv_nhanvien.Size = new System.Drawing.Size(829, 257);
            this.dtgv_nhanvien.TabIndex = 11;
            this.dtgv_nhanvien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_nhanvien_CellClick);
            this.dtgv_nhanvien.SelectionChanged += new System.EventHandler(this.dtgv_nhanvien_SelectionChanged);
            // 
            // manv
            // 
            this.manv.DataPropertyName = "MANV";
            this.manv.HeaderText = "Mã nhân viên";
            this.manv.MinimumWidth = 6;
            this.manv.Name = "manv";
            this.manv.Width = 150;
            // 
            // Tennv
            // 
            this.Tennv.DataPropertyName = "HOTENNV";
            this.Tennv.HeaderText = "Họ tên";
            this.Tennv.MinimumWidth = 6;
            this.Tennv.Name = "Tennv";
            this.Tennv.Width = 200;
            // 
            // Gioitinh
            // 
            this.Gioitinh.DataPropertyName = "GIOITINH";
            this.Gioitinh.HeaderText = "Giới tính";
            this.Gioitinh.MinimumWidth = 6;
            this.Gioitinh.Name = "Gioitinh";
            this.Gioitinh.Width = 125;
            // 
            // sdt
            // 
            this.sdt.DataPropertyName = "SDT";
            this.sdt.HeaderText = "Số điện thoại";
            this.sdt.MinimumWidth = 6;
            this.sdt.Name = "sdt";
            this.sdt.Width = 130;
            // 
            // lbl_sdt
            // 
            this.lbl_sdt.AutoSize = true;
            this.lbl_sdt.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sdt.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_sdt.Location = new System.Drawing.Point(313, 225);
            this.lbl_sdt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_sdt.Name = "lbl_sdt";
            this.lbl_sdt.Size = new System.Drawing.Size(135, 25);
            this.lbl_sdt.TabIndex = 16;
            this.lbl_sdt.Text = "Số điện thoại";
            // 
            // lbl_gioitinh
            // 
            this.lbl_gioitinh.AutoSize = true;
            this.lbl_gioitinh.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_gioitinh.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_gioitinh.Location = new System.Drawing.Point(313, 167);
            this.lbl_gioitinh.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_gioitinh.Name = "lbl_gioitinh";
            this.lbl_gioitinh.Size = new System.Drawing.Size(91, 25);
            this.lbl_gioitinh.TabIndex = 15;
            this.lbl_gioitinh.Text = "Giới tính";
            // 
            // lbl_tennv
            // 
            this.lbl_tennv.AutoSize = true;
            this.lbl_tennv.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tennv.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_tennv.Location = new System.Drawing.Point(313, 101);
            this.lbl_tennv.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_tennv.Name = "lbl_tennv";
            this.lbl_tennv.Size = new System.Drawing.Size(146, 25);
            this.lbl_tennv.TabIndex = 14;
            this.lbl_tennv.Text = "Tên nhân viên";
            // 
            // lbl_manv
            // 
            this.lbl_manv.AutoSize = true;
            this.lbl_manv.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.lbl_manv.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_manv.Location = new System.Drawing.Point(313, 39);
            this.lbl_manv.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_manv.Name = "lbl_manv";
            this.lbl_manv.Size = new System.Drawing.Size(138, 25);
            this.lbl_manv.TabIndex = 13;
            this.lbl_manv.Text = "Mã nhân viên";
            // 
            // btn_luu
            // 
            this.btn_luu.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_luu.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_luu.Image = global::QL_NhaSach.Properties.Resources.icons8_save_48;
            this.btn_luu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_luu.Location = new System.Drawing.Point(910, 302);
            this.btn_luu.Margin = new System.Windows.Forms.Padding(4);
            this.btn_luu.Name = "btn_luu";
            this.btn_luu.Size = new System.Drawing.Size(183, 57);
            this.btn_luu.TabIndex = 12;
            this.btn_luu.Text = "Lưu";
            this.btn_luu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_luu.UseVisualStyleBackColor = false;
            this.btn_luu.Click += new System.EventHandler(this.btn_luu_Click);
            // 
            // btn_sua
            // 
            this.btn_sua.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_sua.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_sua.Image = global::QL_NhaSach.Properties.Resources.icons8_update_48;
            this.btn_sua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_sua.Location = new System.Drawing.Point(687, 302);
            this.btn_sua.Margin = new System.Windows.Forms.Padding(4);
            this.btn_sua.Name = "btn_sua";
            this.btn_sua.Size = new System.Drawing.Size(183, 57);
            this.btn_sua.TabIndex = 10;
            this.btn_sua.Text = "Sửa";
            this.btn_sua.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_sua.UseVisualStyleBackColor = false;
            this.btn_sua.Click += new System.EventHandler(this.btn_sua_Click);
            // 
            // btn_xoa
            // 
            this.btn_xoa.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_xoa.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_xoa.Image = global::QL_NhaSach.Properties.Resources.icons8_delete_48;
            this.btn_xoa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_xoa.Location = new System.Drawing.Point(472, 302);
            this.btn_xoa.Margin = new System.Windows.Forms.Padding(4);
            this.btn_xoa.Name = "btn_xoa";
            this.btn_xoa.Size = new System.Drawing.Size(183, 57);
            this.btn_xoa.TabIndex = 9;
            this.btn_xoa.Text = "Xoá";
            this.btn_xoa.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_xoa.UseVisualStyleBackColor = false;
            this.btn_xoa.Click += new System.EventHandler(this.btn_xoa_Click);
            // 
            // btn_them
            // 
            this.btn_them.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_them.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_them.Image = global::QL_NhaSach.Properties.Resources.icons8_add_48;
            this.btn_them.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_them.Location = new System.Drawing.Point(263, 302);
            this.btn_them.Margin = new System.Windows.Forms.Padding(4);
            this.btn_them.Name = "btn_them";
            this.btn_them.Size = new System.Drawing.Size(183, 57);
            this.btn_them.TabIndex = 8;
            this.btn_them.Text = "Thêm";
            this.btn_them.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_them.UseVisualStyleBackColor = false;
            this.btn_them.Click += new System.EventHandler(this.btn_them_Click);
            // 
            // frmNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1355, 724);
            this.Controls.Add(this.lbl_sdt);
            this.Controls.Add(this.lbl_gioitinh);
            this.Controls.Add(this.lbl_tennv);
            this.Controls.Add(this.lbl_manv);
            this.Controls.Add(this.btn_luu);
            this.Controls.Add(this.dtgv_nhanvien);
            this.Controls.Add(this.btn_sua);
            this.Controls.Add(this.btn_xoa);
            this.Controls.Add(this.btn_them);
            this.Controls.Add(this.msk_sdt);
            this.Controls.Add(this.cbo_gt);
            this.Controls.Add(this.txt_tennv);
            this.Controls.Add(this.txt_manv);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmNhanVien";
            this.Text = "frmNhanVien";
            this.Load += new System.EventHandler(this.frmNhanVien_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_nhanvien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txt_manv;
        private System.Windows.Forms.TextBox txt_tennv;
        private System.Windows.Forms.ComboBox cbo_gt;
        private System.Windows.Forms.MaskedTextBox msk_sdt;
        private System.Windows.Forms.Button btn_them;
        private System.Windows.Forms.Button btn_xoa;
        private System.Windows.Forms.Button btn_sua;
        private System.Windows.Forms.DataGridView dtgv_nhanvien;
        private System.Windows.Forms.Button btn_luu;
        private System.Windows.Forms.Label lbl_sdt;
        private System.Windows.Forms.Label lbl_gioitinh;
        private System.Windows.Forms.Label lbl_tennv;
        private System.Windows.Forms.Label lbl_manv;
        private System.Windows.Forms.DataGridViewTextBoxColumn manv;
        private System.Windows.Forms.DataGridViewTextBoxColumn Tennv;
        private System.Windows.Forms.DataGridViewTextBoxColumn Gioitinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn sdt;
    }
}