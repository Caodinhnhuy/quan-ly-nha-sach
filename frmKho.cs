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
    public partial class frmKho : Form
    {
        DBConnect db = new DBConnect();
        SqlDataAdapter ada_K = new SqlDataAdapter();
        public frmKho()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtTimKiemMaSach_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmKho_Load(object sender, EventArgs e)
        {

        }
    }
}
