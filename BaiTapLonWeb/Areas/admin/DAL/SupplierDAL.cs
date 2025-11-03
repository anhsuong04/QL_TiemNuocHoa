using Microsoft.Data.SqlClient;
using BaiTapLonWeb.Areas.admin.Models;
using BaiTapLonWeb.Database;

namespace BaiTapLonWeb.Areas.admin.DAL
{
    public class SupplierDAL
    {
        DbConnect connect = new DbConnect();
        public List<Supplier> getAll()
        {
            connect.openConnection();
            List<Supplier> list = new List<Supplier>();
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"select * from supplier ";
                command.CommandText = query;
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Supplier supplier = new Supplier()
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Title = reader["Title"].ToString() ?? "",
                        Img = reader["Img"]?.ToString(),
                        Phone = reader["Phone"]?.ToString(),
                        Email = reader["Email"]?.ToString(),
                        CreateAt = DateTime.Parse(reader["CreateAt"]?.ToString()),
                        CreateBy = reader["CreateBy"]?.ToString(),
                    };
                    list.Add(supplier);
                }
            }
            connect.closeConnection();
            return list;
        }
        public bool AddNew(Supplier supplierAdd)
        {
            connect.openConnection();
            int id = 0;
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"insert into supplier(title, img,phone,email, createat, createby)
                values(@title, @img,@phone,@email, @createat, @createby); ";
                command.CommandText = query;
                command.Parameters.AddWithValue("@title", supplierAdd.Title);
                command.Parameters.AddWithValue("@img", supplierAdd.Img);
                command.Parameters.AddWithValue("@phone", supplierAdd.Phone);
                command.Parameters.AddWithValue("@email", supplierAdd.Email);
                command.Parameters.AddWithValue("@createat", supplierAdd.CreateAt);
                command.Parameters.AddWithValue("@createby", supplierAdd.CreateBy);
                Console.WriteLine("command Insert Category: " +
               command.CommandText);
                id = command.ExecuteNonQuery();
            }
            connect.closeConnection();
            return id > 0;
        }
        public Supplier getSupplierById(int id)
        {
            connect.openConnection();
            Supplier supplier = new Supplier();
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"select * from supplier where Id = " + id;
                command.CommandText = query;
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    supplier.Id = id;
                    supplier.Title = reader["Title"].ToString() ?? "";
                    supplier.Img = reader["Img"].ToString() ?? "";
                    supplier.Phone = reader["Phone"].ToString() ?? "";
                    supplier.Email = reader["Email"].ToString() ?? "";
                    supplier.CreateAt =DateTime.Parse(reader["CreateAt"]?.ToString());
                    supplier.CreateBy =reader["CreateBy"]?.ToString()??"";
                }
            }
            connect.closeConnection();
            return supplier;
        }
        public bool updateSupplierById(int id, Supplier SupplierUpdate)
        {
            connect.openConnection();
            int isSuccess = 0;
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"update supplier set title = @title, img = @img,phone = @phone,email = @email where Id = @id";
                command.CommandText = query;
                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@title", SupplierUpdate.Title);
                command.Parameters.AddWithValue("@img", SupplierUpdate.Img);
                command.Parameters.AddWithValue("@phone", SupplierUpdate.Phone);
                command.Parameters.AddWithValue("@email", SupplierUpdate.Email);
                Console.WriteLine("command update Category: " + command.CommandText);
                isSuccess = command.ExecuteNonQuery();
            }
            connect.closeConnection();
            return isSuccess > 0;
        }
        public bool deleteSupplierById(int id)
        {
            connect.openConnection();
            int isSuccess = 0;
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"DELETE FROM supplier WHERE id = @id;";
                command.CommandText = query;
                command.Parameters.AddWithValue("@id", id);
                Console.WriteLine("command delete Supplier: " +
               command.CommandText);
                isSuccess = command.ExecuteNonQuery();
            }
            connect.closeConnection();
            return isSuccess > 0;
        }
    }
}
