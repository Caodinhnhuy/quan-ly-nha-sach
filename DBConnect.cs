using System.Data;
using System.Data.SqlClient;

namespace QL_NhaSach
{
    public class DBConnect
    {
        private SqlConnection connect;
        private DataSet _dset;
        public DataSet Dset
        {
            get { return _dset; }
            set { _dset = value; }
        }
        public SqlConnection Connect
        {
            get { return connect; }
            set { connect = value; }
        }
        private string _strConnect, _strSeverName, _strDBName, _strUserID, _strPassWord;

        public string StrPassWord
        {
            get { return _strPassWord; }
            set { _strPassWord = value; }
        }

        public string StrUserID
        {
            get { return _strUserID; }
            set { _strUserID = value; }
        }

        public string StrDBName
        {
            get { return _strDBName; }
            set { _strDBName = value; }
        }

        public string StrSeverName
        {
            get { return _strSeverName; }
            set { _strSeverName = value; }
        }

        public string StrConnect
        {
            get { return _strConnect; }
            set { _strConnect = value; }
        }
        public DBConnect()
        {
            StrSeverName = @"LAPTOP-B5IMLAC3";
            StrDBName = "QL_NhaSachDo";
            StrConnect = @"Data Source=" + StrSeverName + ";Initial Catalog=" + StrDBName + ";Integrated Security=true";
            Connect = new SqlConnection(StrConnect);
            Dset = new DataSet();
        }
        public void openConnect()
        {
            if (connect.State == ConnectionState.Closed)
                connect.Open();
        }
        public void closeConnect()
        {
            if (connect.State == ConnectionState.Open)
                connect.Close();
        }
        public void disposeConnect()
        {
            if (connect.State == ConnectionState.Open)
                connect.Close();
            connect.Dispose();
        }

        public void updateDB(string strsql)
        {
            openConnect();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = connect;
            cmd.CommandText = strsql;
            cmd.ExecuteNonQuery();
            closeConnect();
        }

        public int getCount(string strsql)
        {
            openConnect();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = connect;
            cmd.CommandText = strsql;
            int count = (int)cmd.ExecuteScalar();
            closeConnect();
            return count;
        }

        // Thêm phương thức mới: getCount với parameters
        public int getCountWithParams(string strsql, SqlParameter[] parameters)
        {
            openConnect();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = connect;
            cmd.CommandText = strsql;
            cmd.Parameters.AddRange(parameters);
            int count = (int)cmd.ExecuteScalar();
            closeConnect();
            return count;
        }

        public bool checkExit(string tblname, string fielname, string fielvalue)
        {
            string strSQL = "SELECT COUNT(*) FROM " + tblname + " WHERE " + fielname + "='" + fielvalue + "'";
            return getCount(strSQL) > 0 ? true : false;
        }

        public bool checkExit2(string tblname, string fieldname1, string fieldvalue1, string fieldname2, string fieldvalue2)
        {
            string strSQL = "SELECT COUNT(*) FROM " + tblname + " WHERE " + fieldname1 + "='" + fieldvalue1 + "' AND " + fieldname2 + "='" + fieldvalue2 + "'";
            return getCount(strSQL) > 0;
        }

        public SqlDataReader getDataReader(string strSQL)
        {
            openConnect();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = connect;
            cmd.CommandText = strSQL;
            SqlDataReader dataReader = cmd.ExecuteReader();
            return dataReader;
        }

        public string getRole(string sql)
        {
            string role = string.Empty;
            openConnect();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = connect;
            cmd.CommandText = sql;
            role = cmd.ExecuteScalar().ToString();
            closeConnect();
            return role;
        }

        // Thêm phương thức mới: getRole với parameters
        public string getRoleWithParams(string sql, SqlParameter[] parameters)
        {
            string role = string.Empty;
            openConnect();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = connect;
            cmd.CommandText = sql;
            cmd.Parameters.AddRange(parameters);
            object result = cmd.ExecuteScalar();
            if (result != null)
            {
                role = result.ToString();
            }
            closeConnect();
            return role;
        }

        public SqlDataAdapter getDataAdapter(string strSQL, string tablename)
        {
            openConnect();

            // ✅ Nếu bảng đã tồn tại trong DataSet, thì clear trước khi fill lại
            if (Dset.Tables[tablename] != null)
                Dset.Tables[tablename].Clear();

            SqlDataAdapter ada = new SqlDataAdapter(strSQL, connect);
            ada.Fill(Dset, tablename);

            closeConnect();
            return ada;
        }

        public DataTable getDataTable(string strSQL, string tablename)
        {
            openConnect();
            SqlDataAdapter ada = new SqlDataAdapter(strSQL, connect);
            ada.Fill(Dset, tablename);
            closeConnect();
            return Dset.Tables[tablename];
        }

        public DataTable getDataTable(string strSQL, string tablename, params string[] keyNames)
        {
            openConnect();
            SqlDataAdapter ada = new SqlDataAdapter(strSQL, connect);
            ada.Fill(Dset, tablename);
            //Tạo khóa chính cho DataBase
            int n = keyNames.Length;
            DataColumn[] primarykey = new DataColumn[n];
            for (int i = 0; i < n; i++)
            {
                primarykey[i] = Dset.Tables[tablename].Columns[keyNames[i]];
            }
            Dset.Tables[tablename].PrimaryKey = primarykey;
            closeConnect();
            return Dset.Tables[tablename];
        }

        // Thêm phương thức update với parameters để tránh SQL Injection
        public void updateDBWithParams(string strsql, SqlParameter[] parameters)
        {
            openConnect();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = connect;
            cmd.CommandText = strsql;
            cmd.Parameters.AddRange(parameters);
            cmd.ExecuteNonQuery();
            closeConnect();
        }

        // Thêm phương thức getDataReader với parameters
        public SqlDataReader getDataReaderWithParams(string strSQL, SqlParameter[] parameters)
        {
            openConnect();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = connect;
            cmd.CommandText = strSQL;
            cmd.Parameters.AddRange(parameters);
            SqlDataReader dataReader = cmd.ExecuteReader();
            return dataReader;
        }
    }
}