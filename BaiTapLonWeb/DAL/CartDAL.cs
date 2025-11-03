using Microsoft.Data.SqlClient;
using BaiTapLonWeb.Database;
using BaiTapLonWeb.Models;

namespace   BaiTapLonWeb.DAL
{
    public class CartDAL
    {
        DbConnect connect = new DbConnect();
        public bool CheckOut(Customer customer, List<CartItem> cart)
        {
            connect.openConnection();
            bool insertPaymentSuccess = false;
            bool CheckOutSuccess = true;
            int? SCOPE_IDENTITY = null;
            decimal TOTAL_CART = cart.Sum(p => p.Total);
            // Insert vào bảng Payment và lấy Id được tạo tự động sau khi insert
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"
                 insert into orders(customerId, firstName, lastName, phone,
                email, createAt, total)
                 values (@customerId, @firstName, @lastName, @phone, @email,
                GETDATE(), @total);
                 SELECT SCOPE_IDENTITY() AS SCOPE_IDENTITY;
                 ";
                command.CommandText = query;
                command.Parameters.AddWithValue("@customerId", customer.Id);
                command.Parameters.AddWithValue("@firstName", customer.FirstName);
                command.Parameters.AddWithValue("@lastName", customer.LastName);
                command.Parameters.AddWithValue("@phone", customer.Phone);
                command.Parameters.AddWithValue("@email", customer.Email);
                command.Parameters.AddWithValue("@total", TOTAL_CART);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    insertPaymentSuccess = true;
                    SCOPE_IDENTITY = reader["SCOPE_IDENTITY"] == DBNull.Value ? null
                    : Convert.ToInt32(reader["SCOPE_IDENTITY"]);
                }
            }
            connect.closeConnection();
            //Nếu InSert vào bảng Payment không thành công thì trả về false và dừng lại
            if (!insertPaymentSuccess || SCOPE_IDENTITY == null)
            {
                return false;
            }
            // Insert vào bảng Payment Detail với Id tự động vừa lấy được (SCOPE_IDENTITY)
             foreach (var itemCart in cart)
            {
                bool success = InsertToPaymentDetail(SCOPE_IDENTITY ?? 0, itemCart);
                if (!success)
                {
                    CheckOutSuccess = false;
                }
            }

            return CheckOutSuccess;
        }
        // Insert vào bảng Payment Detail
        public bool InsertToPaymentDetail(int SCOPE_IDENTITY, CartItem itemCart)
        {
            connect.openConnection();
            int numberOfRows = 0;
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"
                 insert into orderdetails (orderId, productId, price,pricesale,
                quantity, total, createAt)
                 values (@orderId, @productId, @price, @pricesale, @quantity,
                @total, GETDATE()) ";
                command.CommandText = query;
                command.Parameters.AddWithValue("@orderId", SCOPE_IDENTITY);
                command.Parameters.AddWithValue("@productId", itemCart.IdProduct);
                command.Parameters.AddWithValue("@price", itemCart.Price);
                command.Parameters.AddWithValue("@pricesale", itemCart.PriceSale);
                command.Parameters.AddWithValue("@quantity", itemCart.Quantity);
                command.Parameters.AddWithValue("@total", itemCart.Total);
                numberOfRows = command.ExecuteNonQuery();
            }
            connect.closeConnection();
            return numberOfRows > 0;
        }

    }
}
