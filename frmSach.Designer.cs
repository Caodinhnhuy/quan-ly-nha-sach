namespace QL_NhaSach
{
    partial class frmSach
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
            this.txt_masach = new System.Windows.Forms.TextBox();
            this.txt_tensach = new System.Windows.Forms.TextBox();
            this.cbo_tg = new System.Windows.Forms.ComboBox();
            this.cbo_tl = new System.Windows.Forms.ComboBox();
            this.txt_giasach = new System.Windows.Forms.TextBox();
            this.txt_sl = new System.Windows.Forms.TextBox();
            this.btn_them = new System.Windows.Forms.Button();
            this.btn_sua = new System.Windows.Forms.Button();
            this.btn_xoa = new System.Windows.Forms.Button();
            this.dtgv_sach = new System.Windows.Forms.DataGridView();
            this.masach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tensach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.matg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.matl = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.manxb = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Giasach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.soluong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cbo_nxb = new System.Windows.Forms.ComboBox();
            this.btn_luu = new System.Windows.Forms.Button();
            this.lbl_masach = new System.Windows.Forms.Label();
            this.lbl_matg = new System.Windows.Forms.Label();
            this.lbl_matl = new System.Windows.Forms.Label();
            this.lbl_giasach = new System.Windows.Forms.Label();
            this.lbl_nxb = new System.Windows.Forms.Label();
            this.lbl_tensach = new System.Windows.Forms.Label();
            this.lbl_sl = new System.Windows.Forms.Label();
            this.lbl_timkiemsach = new System.Windows.Forms.Label();
            this.txt_timkiemsach = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_sach)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_masach
            // 
            this.txt_masach.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.txt_masach.Location = new System.Drawing.Point(166, 31);
            this.txt_masach.Name = "txt_masach";
            this.txt_masach.Size = new System.Drawing.Size(285, 26);
            this.txt_masach.TabIndex = 6;
            // 
            // txt_tensach
            // 
            this.txt_tensach.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.txt_tensach.Location = new System.Drawing.Point(665, 34);
            this.txt_tensach.Name = "txt_tensach";
            this.txt_tensach.Size = new System.Drawing.Size(285, 26);
            this.txt_tensach.TabIndex = 7;
            // 
            // cbo_tg
            // 
            this.cbo_tg.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.cbo_tg.FormattingEnabled = true;
            this.cbo_tg.Location = new System.Drawing.Point(166, 63);
            this.cbo_tg.Name = "cbo_tg";
            this.cbo_tg.Size = new System.Drawing.Size(285, 28);
            this.cbo_tg.TabIndex = 8;
            // 
            // cbo_tl
            // 
            this.cbo_tl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.cbo_tl.FormattingEnabled = true;
            this.cbo_tl.Location = new System.Drawing.Point(166, 98);
            this.cbo_tl.Name = "cbo_tl";
            this.cbo_tl.Size = new System.Drawing.Size(285, 28);
            this.cbo_tl.TabIndex = 9;
            // 
            // txt_giasach
            // 
            this.txt_giasach.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.txt_giasach.Location = new System.Drawing.Point(166, 132);
            this.txt_giasach.Name = "txt_giasach";
            this.txt_giasach.Size = new System.Drawing.Size(285, 26);
            this.txt_giasach.TabIndex = 10;
            this.txt_giasach.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_giasach_KeyPress);
            // 
            // txt_sl
            // 
            this.txt_sl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.txt_sl.Location = new System.Drawing.Point(665, 98);
            this.txt_sl.Name = "txt_sl";
            this.txt_sl.Size = new System.Drawing.Size(285, 26);
            this.txt_sl.TabIndex = 11;
            this.txt_sl.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_sl_KeyPress);
            // 
            // btn_them
            // 
            this.btn_them.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_them.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_them.Image = global::QL_NhaSach.Properties.Resources.icons8_add_48;
            this.btn_them.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_them.Location = new System.Drawing.Point(119, 220);
            this.btn_them.Name = "btn_them";
            this.btn_them.Size = new System.Drawing.Size(137, 46);
            this.btn_them.TabIndex = 12;
            this.btn_them.Text = "Thêm";
            this.btn_them.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_them.UseVisualStyleBackColor = false;
            this.btn_them.Click += new System.EventHandler(this.btn_them_Click);
            // 
            // btn_sua
            // 
            this.btn_sua.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_sua.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_sua.Image = global::QL_NhaSach.Properties.Resources.icons8_update_48;
            this.btn_sua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_sua.Location = new System.Drawing.Point(605, 220);
            this.btn_sua.Name = "btn_sua";
            this.btn_sua.Size = new System.Drawing.Size(137, 46);
            this.btn_sua.TabIndex = 13;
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
            this.btn_xoa.Location = new System.Drawing.Point(314, 220);
            this.btn_xoa.Name = "btn_xoa";
            this.btn_xoa.Size = new System.Drawing.Size(137, 46);
            this.btn_xoa.TabIndex = 14;
            this.btn_xoa.Text = "Xoá";
            this.btn_xoa.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_xoa.UseVisualStyleBackColor = false;
            this.btn_xoa.Click += new System.EventHandler(this.btn_xoa_Click);
            // 
            // dtgv_sach
            // 
            this.dtgv_sach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_sach.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.masach,
            this.tensach,
            this.matg,
            this.matl,
            this.manxb,
            this.Giasach,
            this.soluong});
            this.dtgv_sach.Location = new System.Drawing.Point(70, 272);
            this.dtgv_sach.Name = "dtgv_sach";
            this.dtgv_sach.Size = new System.Drawing.Size(905, 304);
            this.dtgv_sach.TabIndex = 15;
            this.dtgv_sach.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_sach_CellClick);
            this.dtgv_sach.SelectionChanged += new System.EventHandler(this.dtgv_sach_SelectionChanged);
            // 
            // masach
            // 
            this.masach.DataPropertyName = "MASACH";
            this.masach.HeaderText = "Mã sách";
            this.masach.Name = "masach";
            this.masach.Width = 130;
            // 
            // tensach
            // 
            this.tensach.DataPropertyName = "TENSACH";
            this.tensach.HeaderText = "Tên sách";
            this.tensach.Name = "tensach";
            this.tensach.Width = 150;
            // 
            // matg
            // 
            this.matg.DataPropertyName = "MATG";
            this.matg.HeaderText = "Mã tác giả";
            this.matg.Name = "matg";
            this.matg.Width = 130;
            // 
            // matl
            // 
            this.matl.DataPropertyName = "MATL";
            this.matl.HeaderText = "Mã thể loại";
            this.matl.Name = "matl";
            // 
            // manxb
            // 
            this.manxb.DataPropertyName = "MANXB";
            this.manxb.HeaderText = "Mã nhà xuất bản";
            this.manxb.Name = "manxb";
            this.manxb.Width = 150;
            // 
            // Giasach
            // 
            this.Giasach.DataPropertyName = "GIASACH";
            this.Giasach.HeaderText = "Giá sách";
            this.Giasach.Name = "Giasach";
            // 
            // soluong
            // 
            this.soluong.DataPropertyName = "SL";
            this.soluong.HeaderText = "Số lượng";
            this.soluong.Name = "soluong";
            // 
            // cbo_nxb
            // 
            this.cbo_nxb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.cbo_nxb.FormattingEnabled = true;
            this.cbo_nxb.Location = new System.Drawing.Point(665, 63);
            this.cbo_nxb.Name = "cbo_nxb";
            this.cbo_nxb.Size = new System.Drawing.Size(285, 28);
            this.cbo_nxb.TabIndex = 17;
            // 
            // btn_luu
            // 
            this.btn_luu.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_luu.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_luu.Image = global::QL_NhaSach.Properties.Resources.icons8_save_48;
            this.btn_luu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_luu.Location = new System.Drawing.Point(786, 220);
            this.btn_luu.Name = "btn_luu";
            this.btn_luu.Size = new System.Drawing.Size(137, 46);
            this.btn_luu.TabIndex = 18;
            this.btn_luu.Text = "Lưu";
            this.btn_luu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_luu.UseVisualStyleBackColor = false;
            this.btn_luu.Click += new System.EventHandler(this.btn_luu_Click);
            // 
            // lbl_masach
            // 
            this.lbl_masach.AutoSize = true;
            this.lbl_masach.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.lbl_masach.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_masach.Location = new System.Drawing.Point(66, 37);
            this.lbl_masach.Name = "lbl_masach";
            this.lbl_masach.Size = new System.Drawing.Size(73, 20);
            this.lbl_masach.TabIndex = 59;
            this.lbl_masach.Text = "Mã sách";
            // 
            // lbl_matg
            // 
            this.lbl_matg.AutoSize = true;
            this.lbl_matg.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.lbl_matg.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_matg.Location = new System.Drawing.Point(66, 71);
            this.lbl_matg.Name = "lbl_matg";
            this.lbl_matg.Size = new System.Drawing.Size(64, 20);
            this.lbl_matg.TabIndex = 60;
            this.lbl_matg.Text = "Tác giả";
            // 
            // lbl_matl
            // 
            this.lbl_matl.AutoSize = true;
            this.lbl_matl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.lbl_matl.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_matl.Location = new System.Drawing.Point(66, 107);
            this.lbl_matl.Name = "lbl_matl";
            this.lbl_matl.Size = new System.Drawing.Size(96, 20);
            this.lbl_matl.TabIndex = 61;
            this.lbl_matl.Text = "Tên thể loại";
            // 
            // lbl_giasach
            // 
            this.lbl_giasach.AutoSize = true;
            this.lbl_giasach.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.lbl_giasach.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_giasach.Location = new System.Drawing.Point(66, 141);
            this.lbl_giasach.Name = "lbl_giasach";
            this.lbl_giasach.Size = new System.Drawing.Size(76, 20);
            this.lbl_giasach.TabIndex = 62;
            this.lbl_giasach.Text = "Giá sách";
            // 
            // lbl_nxb
            // 
            this.lbl_nxb.AutoSize = true;
            this.lbl_nxb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.lbl_nxb.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_nxb.Location = new System.Drawing.Point(524, 71);
            this.lbl_nxb.Name = "lbl_nxb";
            this.lbl_nxb.Size = new System.Drawing.Size(107, 20);
            this.lbl_nxb.TabIndex = 73;
            this.lbl_nxb.Text = "Nhà xuất bản";
            // 
            // lbl_tensach
            // 
            this.lbl_tensach.AutoSize = true;
            this.lbl_tensach.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.lbl_tensach.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_tensach.Location = new System.Drawing.Point(524, 38);
            this.lbl_tensach.Name = "lbl_tensach";
            this.lbl_tensach.Size = new System.Drawing.Size(78, 20);
            this.lbl_tensach.TabIndex = 71;
            this.lbl_tensach.Text = "Tên sách";
            // 
            // lbl_sl
            // 
            this.lbl_sl.AutoSize = true;
            this.lbl_sl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.lbl_sl.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_sl.Location = new System.Drawing.Point(524, 101);
            this.lbl_sl.Name = "lbl_sl";
            this.lbl_sl.Size = new System.Drawing.Size(74, 20);
            this.lbl_sl.TabIndex = 72;
            this.lbl_sl.Text = "Số lượng";
            // 
            // lbl_timkiemsach
            // 
            this.lbl_timkiemsach.AutoSize = true;
            this.lbl_timkiemsach.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.lbl_timkiemsach.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_timkiemsach.Location = new System.Drawing.Point(269, 175);
            this.lbl_timkiemsach.Name = "lbl_timkiemsach";
            this.lbl_timkiemsach.Size = new System.Drawing.Size(224, 20);
            this.lbl_timkiemsach.TabIndex = 74;
            this.lbl_timkiemsach.Text = "Tìm kiếm sách theo mã sách";
            // 
            // txt_timkiemsach
            // 
            this.txt_timkiemsach.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.txt_timkiemsach.Location = new System.Drawing.Point(499, 169);
            this.txt_timkiemsach.Name = "txt_timkiemsach";
            this.txt_timkiemsach.Size = new System.Drawing.Size(285, 26);
            this.txt_timkiemsach.TabIndex = 75;
            this.txt_timkiemsach.TextChanged += new System.EventHandler(this.txt_timkiemsach_TextChanged);
            // 
            // frmSach
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1016, 588);
            this.Controls.Add(this.txt_timkiemsach);
            this.Controls.Add(this.lbl_timkiemsach);
            this.Controls.Add(this.lbl_nxb);
            this.Controls.Add(this.lbl_tensach);
            this.Controls.Add(this.lbl_sl);
            this.Controls.Add(this.lbl_masach);
            this.Controls.Add(this.lbl_matg);
            this.Controls.Add(this.lbl_matl);
            this.Controls.Add(this.lbl_giasach);
            this.Controls.Add(this.btn_luu);
            this.Controls.Add(this.cbo_nxb);
            this.Controls.Add(this.dtgv_sach);
            this.Controls.Add(this.btn_xoa);
            this.Controls.Add(this.btn_sua);
            this.Controls.Add(this.btn_them);
            this.Controls.Add(this.txt_sl);
            this.Controls.Add(this.txt_giasach);
            this.Controls.Add(this.cbo_tl);
            this.Controls.Add(this.cbo_tg);
            this.Controls.Add(this.txt_tensach);
            this.Controls.Add(this.txt_masach);
            this.Name = "frmSach";
            this.Text = "frmSach";
            this.Load += new System.EventHandler(this.frmSach_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_sach)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txt_masach;
        private System.Windows.Forms.TextBox txt_tensach;
        private System.Windows.Forms.ComboBox cbo_tg;
        private System.Windows.Forms.ComboBox cbo_tl;
        private System.Windows.Forms.TextBox txt_giasach;
        private System.Windows.Forms.TextBox txt_sl;
        private System.Windows.Forms.Button btn_them;
        private System.Windows.Forms.Button btn_sua;
        private System.Windows.Forms.Button btn_xoa;
        private System.Windows.Forms.DataGridView dtgv_sach;
        private System.Windows.Forms.ComboBox cbo_nxb;
        private System.Windows.Forms.Button btn_luu;
        private System.Windows.Forms.DataGridViewTextBoxColumn masach;
        private System.Windows.Forms.DataGridViewTextBoxColumn tensach;
        private System.Windows.Forms.DataGridViewTextBoxColumn matg;
        private System.Windows.Forms.DataGridViewTextBoxColumn matl;
        private System.Windows.Forms.DataGridViewTextBoxColumn manxb;
        private System.Windows.Forms.DataGridViewTextBoxColumn Giasach;
        private System.Windows.Forms.DataGridViewTextBoxColumn soluong;
        private System.Windows.Forms.Label lbl_masach;
        private System.Windows.Forms.Label lbl_matg;
        private System.Windows.Forms.Label lbl_matl;
        private System.Windows.Forms.Label lbl_giasach;
        private System.Windows.Forms.Label lbl_nxb;
        private System.Windows.Forms.Label lbl_tensach;
        private System.Windows.Forms.Label lbl_sl;
        private System.Windows.Forms.Label lbl_timkiemsach;
        private System.Windows.Forms.TextBox txt_timkiemsach;
    }
}