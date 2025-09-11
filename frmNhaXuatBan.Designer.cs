namespace QL_NhaSach
{
    partial class frmNhaXuatBan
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
            this.dtgv_nhaxuatban = new System.Windows.Forms.DataGridView();
            this.MANXB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TENNXB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_sua = new System.Windows.Forms.Button();
            this.btn_xoa = new System.Windows.Forms.Button();
            this.btn_them = new System.Windows.Forms.Button();
            this.txt_tennxb = new System.Windows.Forms.TextBox();
            this.txt_manxb = new System.Windows.Forms.TextBox();
            this.btn_luu = new System.Windows.Forms.Button();
            this.lbl_tennxb = new System.Windows.Forms.Label();
            this.lbl_manxb = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_timnhaxuatban = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_nhaxuatban)).BeginInit();
            this.SuspendLayout();
            // 
            // dtgv_nhaxuatban
            // 
            this.dtgv_nhaxuatban.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_nhaxuatban.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MANXB,
            this.TENNXB});
            this.dtgv_nhaxuatban.Location = new System.Drawing.Point(185, 311);
            this.dtgv_nhaxuatban.Margin = new System.Windows.Forms.Padding(4);
            this.dtgv_nhaxuatban.Name = "dtgv_nhaxuatban";
            this.dtgv_nhaxuatban.RowHeadersWidth = 51;
            this.dtgv_nhaxuatban.Size = new System.Drawing.Size(976, 281);
            this.dtgv_nhaxuatban.TabIndex = 17;
            this.dtgv_nhaxuatban.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_nhaxuatban_CellClick);
            this.dtgv_nhaxuatban.SelectionChanged += new System.EventHandler(this.dtgv_nhaxuatban_SelectionChanged);
            // 
            // MANXB
            // 
            this.MANXB.DataPropertyName = "MANXB";
            this.MANXB.HeaderText = "Mã nhà xuất bản";
            this.MANXB.MinimumWidth = 6;
            this.MANXB.Name = "MANXB";
            this.MANXB.Width = 150;
            // 
            // TENNXB
            // 
            this.TENNXB.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.TENNXB.DataPropertyName = "TENNXB";
            this.TENNXB.HeaderText = "Tên nhà xuất bản";
            this.TENNXB.MinimumWidth = 6;
            this.TENNXB.Name = "TENNXB";
            // 
            // btn_sua
            // 
            this.btn_sua.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_sua.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_sua.Image = global::QL_NhaSach.Properties.Resources.icons8_update_48;
            this.btn_sua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_sua.Location = new System.Drawing.Point(724, 228);
            this.btn_sua.Margin = new System.Windows.Forms.Padding(4);
            this.btn_sua.Name = "btn_sua";
            this.btn_sua.Size = new System.Drawing.Size(183, 57);
            this.btn_sua.TabIndex = 16;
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
            this.btn_xoa.Location = new System.Drawing.Point(473, 228);
            this.btn_xoa.Margin = new System.Windows.Forms.Padding(4);
            this.btn_xoa.Name = "btn_xoa";
            this.btn_xoa.Size = new System.Drawing.Size(183, 57);
            this.btn_xoa.TabIndex = 15;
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
            this.btn_them.Location = new System.Drawing.Point(185, 228);
            this.btn_them.Margin = new System.Windows.Forms.Padding(4);
            this.btn_them.Name = "btn_them";
            this.btn_them.Size = new System.Drawing.Size(183, 57);
            this.btn_them.TabIndex = 14;
            this.btn_them.Text = "Thêm";
            this.btn_them.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_them.UseVisualStyleBackColor = false;
            this.btn_them.Click += new System.EventHandler(this.btn_them_Click);
            // 
            // txt_tennxb
            // 
            this.txt_tennxb.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.txt_tennxb.Location = new System.Drawing.Point(575, 117);
            this.txt_tennxb.Margin = new System.Windows.Forms.Padding(4);
            this.txt_tennxb.Name = "txt_tennxb";
            this.txt_tennxb.Size = new System.Drawing.Size(379, 32);
            this.txt_tennxb.TabIndex = 12;
            // 
            // txt_manxb
            // 
            this.txt_manxb.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.txt_manxb.Location = new System.Drawing.Point(575, 60);
            this.txt_manxb.Margin = new System.Windows.Forms.Padding(4);
            this.txt_manxb.Name = "txt_manxb";
            this.txt_manxb.Size = new System.Drawing.Size(379, 32);
            this.txt_manxb.TabIndex = 10;
            // 
            // btn_luu
            // 
            this.btn_luu.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_luu.Font = new System.Drawing.Font("Tahoma", 12.25F, System.Drawing.FontStyle.Bold);
            this.btn_luu.Image = global::QL_NhaSach.Properties.Resources.icons8_save_48;
            this.btn_luu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_luu.Location = new System.Drawing.Point(979, 228);
            this.btn_luu.Margin = new System.Windows.Forms.Padding(4);
            this.btn_luu.Name = "btn_luu";
            this.btn_luu.Size = new System.Drawing.Size(183, 57);
            this.btn_luu.TabIndex = 18;
            this.btn_luu.Text = "Lưu";
            this.btn_luu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_luu.UseVisualStyleBackColor = false;
            this.btn_luu.Click += new System.EventHandler(this.btn_luu_Click);
            // 
            // lbl_tennxb
            // 
            this.lbl_tennxb.AutoSize = true;
            this.lbl_tennxb.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.lbl_tennxb.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_tennxb.Location = new System.Drawing.Point(369, 120);
            this.lbl_tennxb.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_tennxb.Name = "lbl_tennxb";
            this.lbl_tennxb.Size = new System.Drawing.Size(178, 25);
            this.lbl_tennxb.TabIndex = 20;
            this.lbl_tennxb.Text = "Tên nhà xuất bản";
            // 
            // lbl_manxb
            // 
            this.lbl_manxb.AutoSize = true;
            this.lbl_manxb.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.lbl_manxb.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_manxb.Location = new System.Drawing.Point(369, 60);
            this.lbl_manxb.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_manxb.Name = "lbl_manxb";
            this.lbl_manxb.Size = new System.Drawing.Size(170, 25);
            this.lbl_manxb.TabIndex = 19;
            this.lbl_manxb.Text = "Mã nhà xuất bản";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.label1.ForeColor = System.Drawing.Color.Maroon;
            this.label1.Location = new System.Drawing.Point(369, 173);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(192, 25);
            this.label1.TabIndex = 22;
            this.label1.Text = "Tìm nhà xuất bản :";
            // 
            // txt_timnhaxuatban
            // 
            this.txt_timnhaxuatban.Location = new System.Drawing.Point(575, 177);
            this.txt_timnhaxuatban.Name = "txt_timnhaxuatban";
            this.txt_timnhaxuatban.Size = new System.Drawing.Size(379, 22);
            this.txt_timnhaxuatban.TabIndex = 23;
            this.txt_timnhaxuatban.TextChanged += new System.EventHandler(this.txt_timnhaxuatban_TextChanged);
            // 
            // frmNhaXuatBan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1355, 724);
            this.Controls.Add(this.txt_timnhaxuatban);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbl_tennxb);
            this.Controls.Add(this.lbl_manxb);
            this.Controls.Add(this.btn_luu);
            this.Controls.Add(this.dtgv_nhaxuatban);
            this.Controls.Add(this.btn_sua);
            this.Controls.Add(this.btn_xoa);
            this.Controls.Add(this.btn_them);
            this.Controls.Add(this.txt_tennxb);
            this.Controls.Add(this.txt_manxb);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmNhaXuatBan";
            this.Text = "frmNhaXuatBan";
            this.Load += new System.EventHandler(this.frmNhaXuatBan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_nhaxuatban)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dtgv_nhaxuatban;
        private System.Windows.Forms.Button btn_sua;
        private System.Windows.Forms.Button btn_xoa;
        private System.Windows.Forms.Button btn_them;
        private System.Windows.Forms.TextBox txt_tennxb;
        private System.Windows.Forms.TextBox txt_manxb;
        private System.Windows.Forms.DataGridViewTextBoxColumn MANXB;
        private System.Windows.Forms.DataGridViewTextBoxColumn TENNXB;
        private System.Windows.Forms.Button btn_luu;
        private System.Windows.Forms.Label lbl_tennxb;
        private System.Windows.Forms.Label lbl_manxb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_timnhaxuatban;
    }
}