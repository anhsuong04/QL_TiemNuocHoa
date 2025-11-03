using BaiTapLonWeb.Database;
using Microsoft.Data.SqlClient;

namespace BaiTapLonWeb.Areas.admin.DAL
{
    public class DashboardDAL
    {
        DbConnect connect = new DbConnect();
        public int GetCategoryCount()
        {
            connect.openConnection();
            int count = 0;
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"select count(*) as Total from category ";
                command.CommandText = query;
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    count =Convert.ToInt32(reader["Total"]);
                }
            }
            connect.closeConnection();
            return count;
        }
        public int GetSupplierCount()
        {
            connect.openConnection();
            int count = 0;
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"select count(*) as Total from supplier ";
                command.CommandText = query;
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    count =Convert.ToInt32(reader["Total"]);
                }
            }
            connect.closeConnection();
            return count;
        }
        public int GetProductCount()
        {
            connect.openConnection();
            int count = 0;
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"select count(*) as Total from product ";
                command.CommandText = query;
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    count =Convert.ToInt32(reader["Total"]);
                }
            }
            connect.closeConnection();
            return count;
        }
        public int GetCustomerCount()
        {
            connect.openConnection();
            int count = 0;
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"select count(*) as Total from customer ";
                command.CommandText = query;
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    count =Convert.ToInt32(reader["Total"]);
                }
            }
            connect.closeConnection();
            return count;
        }
        public decimal GetTotalRevenue()
        {
            connect.openConnection();
            decimal revenue = 0;
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"select isnull(sum(total),0) as Total from orders ";
                command.CommandText = query;
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    revenue =Convert.ToInt32(reader["Total"]);
                }
            }
            connect.closeConnection();
            return revenue;
        }
        public int GetTotalOrder()
        {
            connect.openConnection();
            int totalorder = 0;
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"select count(*) as Total from orders";
                command.CommandText = query;
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    totalorder =Convert.ToInt32(reader["Total"]);
                }
            }
            connect.closeConnection();
            return totalorder;
        }
        public List<decimal> GetMonthlyRevenue()
        {
            connect.openConnection();
            List<decimal> monthlyRevenue = new List<decimal>();
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"
                SELECT MONTH(createAt) AS Month, SUM(total) AS Revenue 
                FROM orders 
                WHERE YEAR(createAt) = YEAR(GETDATE()) 
                GROUP BY MONTH(createAt)";
                command.CommandText = query;
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    int month = Convert.ToInt32(reader["Month"]);
                    decimal revenue = Convert.ToDecimal(reader["Revenue"]);
                    monthlyRevenue.Add(revenue);
                }
            }
            connect.closeConnection();
            return monthlyRevenue;
        }

        public List<int> GetMonthlyPayments()
        {
            connect.openConnection();
            List<int> monthlyPayments = new List<int>();
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"
                SELECT MONTH(createAt) AS Month, COUNT(*) AS Payments 
                FROM orders 
                WHERE YEAR(createAt) = YEAR(GETDATE()) 
                GROUP BY MONTH(createAt)";
                command.CommandText = query;
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    int month = Convert.ToInt32(reader["Month"]);
                    int payments = Convert.ToInt32(reader["Payments"]);
                    monthlyPayments.Add(payments);
                }
            }
            connect.closeConnection();
            return monthlyPayments;
        }
    }
}
