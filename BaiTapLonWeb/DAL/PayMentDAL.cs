using System.Data;
using BaiTapLonWeb.Models;
using BaiTapLonWeb.Database;
using Microsoft.Data.SqlClient;

public class PaymentDAL
{
    DbConnect connect = new DbConnect();

    public List<Payment> GetPaymentsByCustomerId(int customerId)
    {
        List<Payment> payments = new List<Payment>();

        try
        {
            connect.closeConnection();

            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = CommandType.Text;

                string query = @"
                    SELECT id, customerId, firstName, lastName, phone, email, createAt, total
                    FROM payment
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
            // Log lỗi ra file, hoặc gỡ lỗi tạm thời
            throw new Exception("Lỗi khi lấy danh sách đơn hàng: " + ex.Message);
        }
        finally
        {
            connect.closeConnection();
        }

        return payments;
    }
    public PaymentDetailViewModel? GetPaymentDetailById(int paymentId)
    {
        try
        {
            connect.openConnection();
            var model = new PaymentDetailViewModel();

            // 1. Lấy thông tin payment
            string paymentQuery = "SELECT * FROM payment WHERE id = @id";
            using (SqlCommand cmd = new SqlCommand(paymentQuery, connect.getConnecttion()))
            {
                cmd.Parameters.AddWithValue("@id", paymentId);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        Console.WriteLine("Không tìm thấy payment với id: " + paymentId);
                        return null;
                    }

                    model.Payment = new Payment()
                    {
                        Id = reader.GetInt32("id"),
                        CustomerId = reader.GetInt32("customerId"),
                        FirstName = reader["firstName"].ToString(),
                        LastName = reader["lastName"].ToString(),
                        Phone = reader["phone"].ToString(),
                        Email = reader["email"].ToString(),
                        CreateAt = reader.GetDateTime("createAt"),
                        Total = Convert.ToDouble(reader["total"])
                    };
                }
            }

            // 2. Lấy chi tiết sản phẩm (ĐÃ SỬA TỪ name -> title)
            string detailQuery = @"
            SELECT p.title AS ProductName, d.quantity, d.price, d.total
            FROM paymentDetail d
            JOIN product p ON d.productId = p.id
            WHERE d.paymentId = @paymentId";

            using (SqlCommand cmd = new SqlCommand(detailQuery, connect.getConnecttion()))
            {
                cmd.Parameters.AddWithValue("@paymentId", paymentId);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        model.Items.Add(new PaymentDetailItem()
                        {
                            ProductName = reader["ProductName"].ToString(),
                            Quantity = reader.GetInt32("quantity"),
                            Price = reader.GetInt32("price"),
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
