using Microsoft.Data.SqlClient;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BaiTapLonWeb.Database
{
    public class DbConnect
    {
        //to create connection
        SqlConnection connect = new SqlConnection(" Data Source = MSI\\MSSQLSERVER11;Initial Catalog = QL_TiemNuocHoa; Integrated Security = True; Trust Server Certificate=True;Encrypt=false");
        //to get connection
       
        public SqlConnection getConnecttion()
        {
            return connect;
        }
        //create a function to Open connection
        public void openConnection()
        {
            if (connect.State == System.Data.ConnectionState.Closed)
            {
                connect.Open();
            }
        }
        //create a function to Close connection
        public void closeConnection()
        {
            if (connect.State == System.Data.ConnectionState.Open)
            {
                connect.Close();
            }
        }
    }
}
