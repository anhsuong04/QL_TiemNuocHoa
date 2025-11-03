using Microsoft.Data.SqlClient;
using  BaiTapLonWeb.Areas.admin.Models;
using BaiTapLonWeb.Database;


namespace BaiTapLonWeb.Areas.admin.DAL
{
    public class CustomerDAL
    {
        DbConnect connect = new DbConnect();

        public List<Customer> getAll()
        {
            connect.openConnection();
            List<Customer> list = new List<Customer>();
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"select * from customer ";
                command.CommandText = query;
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    

                    Customer customer = new Customer()
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        FirstName = reader["FirstName"].ToString() ?? "",
                        LastName = reader["LastName"].ToString() ?? "",
                        Address = reader["Address"].ToString() ?? "",
                        Phone = reader["Phone"].ToString() ?? "",
                        Email = reader["Email"].ToString() ?? "",
                        Img = reader["Img"].ToString() ?? "",
                        RegisterAt = DateTime.Parse(reader["RegisteredAt"]?.ToString()),
                        UpdateAt = DateTime.Parse(reader["UpdateAt"]?.ToString()),
                        DateOfBirth = reader["DateOfBirth"]== DBNull.Value? null: (DateTime?)reader["DateOfBirth"],
                        Password = reader["Password"].ToString() ?? "",
                        RandomKey = reader["RandomKey"].ToString() ?? "",
                        IsActive = Convert.ToBoolean(reader["IsActive"]),
                        Role = Convert.ToInt32(reader["Role"]),
                    };
                    list.Add(customer);
                }
            }
            connect.closeConnection();
            return list;
        }
        public bool AddNew(Customer customerNew)
        {
            connect.openConnection();
            try
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connect.getConnecttion();
                    command.CommandType = System.Data.CommandType.Text;

                    // Câu truy vấn INSERT với đầy đủ cột
                    string query = @"INSERT INTO customer (firstName, lastName, address, phone, email, img, dateOfBirth, 
                                isActive, role, registeredAt, updateAt, password, randomKey)
                             VALUES (@firstName, @lastName, @address, @phone, @email, @img, @dateOfBirth, 
                                @isActive, @role, @registeredAt, @updateAt, @password, @randomKey)";
                    command.CommandText = query;

                    // Thêm các tham số
                    command.Parameters.AddWithValue("@firstName", customerNew.FirstName);
                    command.Parameters.AddWithValue("@lastName", customerNew.LastName);
                    command.Parameters.AddWithValue("@address", customerNew.Address);
                    command.Parameters.AddWithValue("@phone", customerNew.Phone);
                    command.Parameters.AddWithValue("@email", customerNew.Email);
                    command.Parameters.AddWithValue("@img", customerNew.Img ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@dateOfBirth", customerNew.DateOfBirth ?? (object)DBNull.Value); 
                    command.Parameters.AddWithValue("@isActive", customerNew.IsActive);
                    command.Parameters.AddWithValue("@role", customerNew.Role);
                    command.Parameters.AddWithValue("@registeredAt", customerNew.RegisterAt);
                    command.Parameters.AddWithValue("@updateAt", customerNew.UpdateAt);
                    command.Parameters.AddWithValue("@password", customerNew.Password);
                    command.Parameters.AddWithValue("@randomKey", customerNew.RandomKey ?? (object)DBNull.Value); 
                    // Thực thi câu truy vấn
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0; // Nếu có ít nhất một dòng bị ảnh hưởng thì trả về true
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while inserting customer: " + ex.ToString());
                return false;
            }
            finally
            {
                connect.closeConnection();
            }
        }
        public Customer GetCustomerById(int Id)
        {
            connect.openConnection();
            Customer customer = new Customer();
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                            string query = @"SELECT 
                id AS CustomerId, 
                firstName AS FirstName, 
                lastName AS LastName, 
                address AS Address, 
                phone AS Phone, 
                email AS Email, 
                img AS Img, 
                registeredAt AS RegisteredAt, 
                updateAt AS UpdateAt, 
                dateOfBirth AS DateOfBirth, 
                password AS Password, 
                randomKey AS RandomKey, 
                isActive AS IsActive, 
                role AS Role FROM customer 
                WHERE id = @Id";

                command.CommandText = query;
                command.Parameters.AddWithValue("@Id", Id);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                     customer = new Customer()
                    {
                        Id = Convert.ToInt32(reader["CustomerId"]),
                        FirstName = reader["FirstName"].ToString() ?? "",
                        LastName = reader["LastName"].ToString() ?? "",
                        Address = reader["Address"].ToString() ?? "",
                        Phone = reader["Phone"].ToString() ?? "",
                        Email = reader["Email"].ToString() ?? "",
                        Img = reader["Img"].ToString() ?? "",
                        RegisterAt = DateTime.Parse(reader["RegisteredAt"].ToString()),
                        UpdateAt = DateTime.Parse(reader["UpdateAt"].ToString()),
                        DateOfBirth = reader["DateOfBirth"] != DBNull.Value ? DateTime.Parse(reader["DateOfBirth"].ToString()) : (DateTime?)null,
                        Password = reader["Password"].ToString() ?? "",
                        RandomKey = reader["RandomKey"].ToString(),
                        IsActive = Convert.ToBoolean(reader["IsActive"]),
                        Role = Convert.ToInt32(reader["Role"])

                    };
                }
            }
            connect.closeConnection();
            return customer;
        }
        public bool UpdateCustomer(Customer customerNew, int Id)
        {
            connect.openConnection();
            int isSuccess = 0;
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;

                // Update query for the customer
                string query = @"
                UPDATE customer
                SET 
                firstName = @firstName, 
                lastName = @lastName, 
                address = @address, 
                phone = @phone, 
                email = @email, 
                img = @img, 
                dateOfBirth = @dateOfBirth,  
                randomKey = @randomKey, 
            
               
                isActive = @isActive, 
                role = @role
            WHERE id = @id
        ";

                command.CommandText = query;

                // Add parameters from the customerNew object
                command.Parameters.AddWithValue("@id", Id);
                command.Parameters.AddWithValue("@firstName", customerNew.FirstName);
                command.Parameters.AddWithValue("@lastName", customerNew.LastName);
                command.Parameters.AddWithValue("@address", customerNew.Address);
                command.Parameters.AddWithValue("@phone", customerNew.Phone);
                command.Parameters.AddWithValue("@email", customerNew.Email);
                command.Parameters.AddWithValue("@img", customerNew.Img);
                command.Parameters.AddWithValue("@dateOfBirth", customerNew.DateOfBirth);
                command.Parameters.AddWithValue("@randomKey", customerNew.RandomKey);
                command.Parameters.AddWithValue("@isActive", customerNew.IsActive);
                command.Parameters.AddWithValue("@role", customerNew.Role);

                // Execute the query
                isSuccess = command.ExecuteNonQuery();
            }
            connect.closeConnection();
            return isSuccess > 0;
        }
        public bool DeleteCustomer(int Id)
        {
            connect.openConnection();
            int isSuccess = 0;
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"DELETE FROM customer
                    WHERE id = @id ";
                command.CommandText = query;
                command.Parameters.AddWithValue("@id", Id);
                isSuccess = command.ExecuteNonQuery();
            }
            connect.closeConnection();
            return isSuccess > 0;
        }
        // Lấy danh sách sản phầm theo phân trang (số trang hiện tại, số hàng trong 1 trang)
        public List<Customer> getCustomer_Pagination(int pageIndex, int pageSize, string? searchString)
        {
            connect.openConnection();

            List<Customer> list = new List<Customer>();
            string condition = "";
            if (searchString != "" && searchString != null)
            {
                condition = @" Where firstName  Like '%" + searchString + "%' or lastName like '%" + searchString + "%'or phone like '%"+ searchString + "%' ";
            }
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @" 
                        SELECT * FROM (
                         SELECT ROW_NUMBER() OVER(ORDER BY  id asc) AS RowNumber,
                             id AS CustomerId, 
                            firstName AS FirstName, 
                            lastName AS LastName, 
                            address AS Address, 
                            phone AS Phone, 
                            email AS Email, 
                            img AS Img, 
                            registeredAt AS RegisteredAt, 
                            updateAt AS UpdateAt, 
                            dateOfBirth AS DateOfBirth, 
                            password AS Password, 
                            randomKey AS RandomKey, 
                            isActive AS IsActive, 
                            role AS Role FROM customer 
               	         " + condition +  @"
     	                    ) TableResult
                        WHERE TableResult.RowNumber BETWEEN( @PageIndex -1) * @PageSize + 1 
                         AND @PageIndex * @PageSize ";


                command.CommandText = query;
                command.Parameters.AddWithValue("@PageIndex", pageIndex);
                command.Parameters.AddWithValue("@PageSize", pageSize);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Customer customer = new Customer()
                    {
                        Id = Convert.ToInt32(reader["CustomerId"]),
                        FirstName = reader["FirstName"].ToString() ?? "",
                        LastName = reader["LastName"].ToString() ?? "",
                        Address = reader["Address"].ToString() ?? "",
                        Phone = reader["Phone"].ToString() ?? "",
                        Email = reader["Email"].ToString() ?? "",
                        Img = reader["Img"].ToString() ?? "",
                        RegisterAt = DateTime.Parse(reader["RegisteredAt"].ToString()),
                        UpdateAt = DateTime.Parse(reader["UpdateAt"].ToString()),
                        DateOfBirth = reader["DateOfBirth"] != DBNull.Value ? DateTime.Parse(reader["DateOfBirth"].ToString()) : (DateTime?)null,
                        Password = reader["Password"].ToString() ?? "",
                        RandomKey = reader["RandomKey"].ToString(),
                        IsActive = Convert.ToBoolean(reader["IsActive"]),
                        Role = Convert.ToInt32(reader["Role"])
                    };

                    list.Add(customer);
                }
            }
            connect.closeConnection();

            return list;
        }

        // Lấy số lượng kết quả sau khi truy vấn có thêm điều kiện (Search)
        public int getCountRow_Pagination(int pageIndex, int pageSize, string? searchString)
        {
            connect.openConnection();

            // khai báo biến lưu số lượng Row truy vấn được
            int count = 0;

            //Nếu chuỗi tìm kiếm có dữ liệu thì thêm câu lệnh SQL WHERE
            string condition = "";
            if (searchString != "" && searchString != null)
            {
                condition = @" Where firstName  Like '%" + searchString + "%' or lastName like '%" + searchString + "%'or phone like '%"+ searchString + "%' ";
            }

            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;

                //Câu truy vấn
                string query = @" 
             SELECT Count(*) as CountRow
             FROM  customer";

                // nối thêm điều kiện, Nếu điều kiện không có thì condition=""
                // query = query + ""; thì vẫn là query -> không ảnh hưởng
                query = query + condition;

                command.CommandText = query;

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    count = Convert.ToInt32(reader["CountRow"]);
                }
            }
            connect.closeConnection();

            return count;
        }
    }
}
