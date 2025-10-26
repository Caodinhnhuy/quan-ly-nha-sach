namespace QL_NhaSach
{
    partial class frmKho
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
            this.label2 = new System.Windows.Forms.Label();
            this.btn_timkiem = new System.Windows.Forms.Button();
            this.btn_lammoi = new System.Windows.Forms.Button();
            this.txt_timtensach = new System.Windows.Forms.TextBox();
            this.cbo_theloai = new System.Windows.Forms.ComboBox();
            this.dtgv_kho = new System.Windows.Forms.DataGridView();
            this.btn_xuatbaocao = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_timmasach = new System.Windows.Forms.TextBox();
            this.MASACH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TENSACH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TENTL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_kho)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label2.ForeColor = System.Drawing.Color.Maroon;
            this.label2.Location = new System.Drawing.Point(332, 201);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(213, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tìm kiếm theo tên sách";
            // 
            // btn_timkiem
            // 
            this.btn_timkiem.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_timkiem.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold);
            this.btn_timkiem.Location = new System.Drawing.Point(787, 188);
            this.btn_timkiem.Name = "btn_timkiem";
            this.btn_timkiem.Size = new System.Drawing.Size(107, 45);
            this.btn_timkiem.TabIndex = 3;
            this.btn_timkiem.Text = "Tìm kiếm";
            this.btn_timkiem.UseVisualStyleBackColor = false;
            this.btn_timkiem.Click += new System.EventHandler(this.btn_timkiem_Click);
            // 
            // btn_lammoi
            // 
            this.btn_lammoi.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_lammoi.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold);
            this.btn_lammoi.Location = new System.Drawing.Point(942, 188);
            this.btn_lammoi.Name = "btn_lammoi";
            this.btn_lammoi.Size = new System.Drawing.Size(111, 45);
            this.btn_lammoi.TabIndex = 4;
            this.btn_lammoi.Text = "Làm mới";
            this.btn_lammoi.UseVisualStyleBackColor = false;
            this.btn_lammoi.Click += new System.EventHandler(this.btn_lammoi_Click);
            // 
            // txt_timtensach
            // 
            this.txt_timtensach.Location = new System.Drawing.Point(563, 201);
            this.txt_timtensach.Name = "txt_timtensach";
            this.txt_timtensach.Size = new System.Drawing.Size(178, 22);
            this.txt_timtensach.TabIndex = 6;
            this.txt_timtensach.TextChanged += new System.EventHandler(this.txt_timtensach_TextChanged);
            // 
            // cbo_theloai
            // 
            this.cbo_theloai.FormattingEnabled = true;
            this.cbo_theloai.Location = new System.Drawing.Point(942, 153);
            this.cbo_theloai.Name = "cbo_theloai";
            this.cbo_theloai.Size = new System.Drawing.Size(200, 24);
            this.cbo_theloai.TabIndex = 7;
            this.cbo_theloai.SelectedIndexChanged += new System.EventHandler(this.cbo_theloai_SelectedIndexChanged);
            // 
            // dtgv_kho
            // 
            this.dtgv_kho.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_kho.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MASACH,
            this.TENSACH,
            this.TENTL,
            this.SL});
            this.dtgv_kho.Location = new System.Drawing.Point(288, 246);
            this.dtgv_kho.Name = "dtgv_kho";
            this.dtgv_kho.RowHeadersWidth = 51;
            this.dtgv_kho.RowTemplate.Height = 24;
            this.dtgv_kho.Size = new System.Drawing.Size(931, 348);
            this.dtgv_kho.TabIndex = 8;
            this.dtgv_kho.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_kho_CellContentClick);
            // 
            // btn_xuatbaocao
            // 
            this.btn_xuatbaocao.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_xuatbaocao.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold);
            this.btn_xuatbaocao.Location = new System.Drawing.Point(1113, 188);
            this.btn_xuatbaocao.Name = "btn_xuatbaocao";
            this.btn_xuatbaocao.Size = new System.Drawing.Size(106, 52);
            this.btn_xuatbaocao.TabIndex = 11;
            this.btn_xuatbaocao.Text = "Xuất báo cáo";
            this.btn_xuatbaocao.UseVisualStyleBackColor = false;
            this.btn_xuatbaocao.Click += new System.EventHandler(this.btn_xuatbaocao_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.ForeColor = System.Drawing.Color.Maroon;
            this.label1.Location = new System.Drawing.Point(332, 152);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(213, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tìm kiếm theo mã sách";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label3.ForeColor = System.Drawing.Color.Maroon;
            this.label3.Location = new System.Drawing.Point(842, 153);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Thể loại";
            // 
            // txt_timmasach
            // 
            this.txt_timmasach.Location = new System.Drawing.Point(563, 156);
            this.txt_timmasach.Name = "txt_timmasach";
            this.txt_timmasach.Size = new System.Drawing.Size(178, 22);
            this.txt_timmasach.TabIndex = 5;
            this.txt_timmasach.TextChanged += new System.EventHandler(this.txt_timmasach_TextChanged);
            // 
            // MASACH
            // 
            this.MASACH.DataPropertyName = "MASACH";
            this.MASACH.HeaderText = "Mã sách";
            this.MASACH.MinimumWidth = 6;
            this.MASACH.Name = "MASACH";
            this.MASACH.Width = 125;
            // 
            // TENSACH
            // 
            this.TENSACH.DataPropertyName = "TENSACH";
            this.TENSACH.HeaderText = "Tên sách";
            this.TENSACH.MinimumWidth = 6;
            this.TENSACH.Name = "TENSACH";
            this.TENSACH.Width = 125;
            // 
            // TENTL
            // 
            this.TENTL.DataPropertyName = "TENTL";
            this.TENTL.HeaderText = "Thể loại";
            this.TENTL.MinimumWidth = 6;
            this.TENTL.Name = "TENTL";
            this.TENTL.Width = 125;
            // 
            // SL
            // 
            this.SL.DataPropertyName = "SL";
            this.SL.HeaderText = "Số lượng";
            this.SL.MinimumWidth = 6;
            this.SL.Name = "SL";
            this.SL.Width = 125;
            // 
            // frmKho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1583, 740);
            this.Controls.Add(this.btn_xuatbaocao);
            this.Controls.Add(this.dtgv_kho);
            this.Controls.Add(this.cbo_theloai);
            this.Controls.Add(this.txt_timtensach);
            this.Controls.Add(this.txt_timmasach);
            this.Controls.Add(this.btn_lammoi);
            this.Controls.Add(this.btn_timkiem);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmKho";
            this.Text = "frmKho";
            this.Load += new System.EventHandler(this.frmKho_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_kho)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_timkiem;
        private System.Windows.Forms.Button btn_lammoi;
        private System.Windows.Forms.TextBox txt_timtensach;
        private System.Windows.Forms.ComboBox cbo_theloai;
        private System.Windows.Forms.DataGridView dtgv_kho;
        private System.Windows.Forms.Button btn_xuatbaocao;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_timmasach;
        private System.Windows.Forms.DataGridViewTextBoxColumn MASACH;
        private System.Windows.Forms.DataGridViewTextBoxColumn TENSACH;
        private System.Windows.Forms.DataGridViewTextBoxColumn TENTL;
        private System.Windows.Forms.DataGridViewTextBoxColumn SL;
    }
}