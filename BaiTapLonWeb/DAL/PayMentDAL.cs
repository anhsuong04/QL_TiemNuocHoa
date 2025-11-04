using System.Data;
using BaiTapLonWeb.Models;
using BaiTapLonWeb.Database;
using Microsoft.Data.SqlClient;

public class PaymentDAL
{
    DbConnect connect = new DbConnect();

    // Lấy danh sách đơn hàng của khách hàng
    public List<Payment> GetPaymentsByCustomerId(int customerId)
    {
        List<Payment> payments = new List<Payment>();

        try
        {
            connect.openConnection();

            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = CommandType.Text;

                string query = @"
                SELECT id, customerId, firstName, lastName, phone, email, createAt, total
                FROM orders
                WHERE customerId = @customerId
                ORDER BY createAt DESC";

                command.CommandText = query;
                command.Parameters.AddWithValue("@customerId", customerId);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Payment payment = new Payment()
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        CustomerId = Convert.ToInt32(reader["customerId"]),
                        FirstName = reader["firstName"].ToString(),
                        LastName = reader["lastName"].ToString(),
                        Phone = reader["phone"].ToString(),
                        Email = reader["email"].ToString(),
                        CreateAt = Convert.ToDateTime(reader["createAt"]),
                        Total = Convert.ToDouble(reader["total"])
                    };

                    payments.Add(payment);
                }

                reader.Close();
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi lấy danh sách đơn hàng: " + ex.Message);
        }
        finally
        {
            connect.closeConnection();
        }

        return payments;
    }


    // Lấy chi tiết 1 đơn hàng
    public PaymentDetailViewModel? GetPaymentDetailById(int orderId)
    {
        try
        {
            connect.openConnection();
            var model = new PaymentDetailViewModel();

            // 1. Lấy thông tin đơn hàng
            string orderQuery = "SELECT * FROM orders WHERE id = @id";
            using (SqlCommand cmd = new SqlCommand(orderQuery, connect.getConnecttion()))
            {
                cmd.Parameters.AddWithValue("@id", orderId);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        Console.WriteLine("Không tìm thấy đơn hàng với id: " + orderId);
                        return null;
                    }

                    model.Payment = new Payment()
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        CustomerId = Convert.ToInt32(reader["customerId"]),
                        FirstName = reader["firstName"].ToString(),
                        LastName = reader["lastName"].ToString(),
                        Phone = reader["phone"].ToString(),
                        Email = reader["email"].ToString(),
                        CreateAt = Convert.ToDateTime(reader["createAt"]),
                        Total = Convert.ToDouble(reader["total"])
                    };
                }
            }

            // 2. Lấy chi tiết sản phẩm trong đơn hàng
            string detailQuery = @"
            SELECT p.title AS ProductName, d.quantity, d.price, d.total
            FROM orderdetails d
            JOIN product p ON d.productId = p.id
            WHERE d.orderId = @orderId";

            using (SqlCommand cmd = new SqlCommand(detailQuery, connect.getConnecttion()))
            {
                cmd.Parameters.AddWithValue("@orderId", orderId);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        model.Items.Add(new PaymentDetailItem()
                        {
                            ProductName = reader["ProductName"].ToString(),
                            Quantity = Convert.ToInt32(reader["quantity"]),
                            Price = Convert.ToInt32(reader["price"]),
                            Total = Convert.ToSingle(reader["total"])
                        });
                    }
                }
            }

            return model;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Lỗi khi lấy chi tiết đơn hàng: " + ex.Message);
            return null;
        }
        finally
        {
            connect.closeConnection();
        }
    }

}
