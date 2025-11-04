using BaiTapLonWeb.Areas.admin.Models;
using BaiTapLonWeb.Database;
using Microsoft.Data.SqlClient;

namespace BaiTapLonWeb.Areas.admin.DAL
{
    public class PaymentAdminDAL
    {
        DbConnect connect = new DbConnect();

        public List<Payment> getAll()
        {
            connect.openConnection();
            List<Payment> Payments = new List<Payment>();

            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;

                // Truy vấn lấy thông tin đơn hàng và chi tiết đơn hàng
                string query = @"
                SELECT o.Id AS PaymentId, o.CustomerId, c.Img AS CustomerImg, c.FirstName, c.LastName, c.Phone, c.Email, 
                       o.CreateAt, o.Total AS PaymentTotal,
                       od.ProductId, od.Price, od.PriceSale, od.Quantity, od.Total AS DetailTotal, od.CreateAt AS DetailCreateAt,
                       p.Title AS ProductTitle, p.Img AS ProductImg
                FROM orders o
                LEFT JOIN customer c ON o.CustomerId = c.Id
                LEFT JOIN orderdetails od ON o.Id = od.OrderId
                LEFT JOIN product p ON od.ProductId = p.Id";
                command.CommandText = query;

                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    // Tìm hoặc tạo đối tượng Payment
                    int paymentId = Convert.ToInt32(reader["PaymentId"]);
                    Payment payment = Payments.FirstOrDefault(p => p.Id == paymentId) ?? new Payment
                    {
                        Id = Convert.ToInt32(reader["PaymentId"]),
                        CustomerId = Convert.ToInt32(reader["CustomerId"]),
                        CustomerImg = reader["CustomerImg"]?.ToString() ?? "", // Gán đường dẫn ảnh khách hàng
                        FirstName = reader["FirstName"].ToString() ?? "",
                        LastName = reader["LastName"].ToString() ?? "",
                        Phone = reader["Phone"].ToString() ?? "",
                        Email = reader["Email"].ToString() ?? "",
                        CreateAt = DateTime.Parse(reader["CreateAt"]?.ToString()),
                        Total = Convert.ToDecimal(reader["PaymentTotal"]),
                    };

                    if (!Payments.Contains(payment))
                    {
                        Payments.Add(payment);
                    }

                    // Thêm chi tiết đơn hàng vào Payment
                    if (!reader.IsDBNull(reader.GetOrdinal("ProductId")))
                    {
                        payment.PaymentDetail ??= new List<PaymentDetail>();

                        PaymentDetail detail = new PaymentDetail
                        {
                            PaymentId = paymentId,
                            ProductId = Convert.ToInt32(reader["ProductId"]),
                            ProductTitle = reader["ProductTitle"].ToString() ?? "",
                            ProductImg = reader["ProductImg"].ToString() ?? "",
                            Price = !reader.IsDBNull(reader.GetOrdinal("Price")) ? Convert.ToDecimal(reader["Price"]) : 0,
                            PriceSale = !reader.IsDBNull(reader.GetOrdinal("PriceSale")) ? Convert.ToDecimal(reader["PriceSale"]) : 0,
                            Quantity = !reader.IsDBNull(reader.GetOrdinal("Quantity")) ? Convert.ToInt32(reader["Quantity"]) : 0,
                            Total = !reader.IsDBNull(reader.GetOrdinal("DetailTotal")) ? Convert.ToDecimal(reader["DetailTotal"]) : 0,
                            CreateAt = !reader.IsDBNull(reader.GetOrdinal("DetailCreateAt")) ? DateTime.Parse(reader["DetailCreateAt"].ToString()) : DateTime.MinValue,
                        };

                        payment.PaymentDetail.Add(detail);
                    }
                }
            }

            connect.closeConnection();
            return Payments;
        }
        public List<Payment> getPayment_Pagination(int pageIndex, int pageSize, string? searchString)
        {
            connect.openConnection();

            List<Payment> list = new List<Payment>();
            //Nếu chuỗi tìm kiếm có dữ liệu thì thêm câu lệnh SQL WHERE
            string condition = "";
            if (searchString != "" && searchString != null)
            {
                condition = @" Where o.firstName Like '%" + searchString + "%' or o.lastName like '%" + searchString + "%' or o.phone like '%" + searchString + "%' ";
            }
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;

                string query = @"
            SELECT * FROM (
                SELECT ROW_NUMBER() OVER(ORDER BY o.id ASC) AS RowNumber,
                       o.id AS Id, o.customerId AS CustomerId, 
                       o.firstName AS FirstName, o.lastName AS LastName, 
                       o.phone AS Phone, o.email AS Email, 
                       o.createAt AS CreateAt, o.total AS Total, 
                       c.img AS CustomerImg
                FROM orders o
                LEFT JOIN customer c ON o.customerId = c.id    "  + condition +  @" 
            ) AS TableResult
            WHERE TableResult.RowNumber BETWEEN (@PageIndex - 1) * @PageSize + 1 
                AND @PageIndex * @PageSize";

                command.CommandText = query;
                command.Parameters.AddWithValue("@PageIndex", pageIndex);
                command.Parameters.AddWithValue("@PageSize", pageSize);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Payment payment = new Payment()
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        CustomerId = Convert.ToInt32(reader["CustomerId"]),
                        FirstName = reader["FirstName"].ToString() ?? "",
                        LastName = reader["LastName"].ToString() ?? "",
                        CustomerImg = reader["CustomerImg"].ToString() ?? "",
                        Phone = reader["Phone"].ToString() ?? "",
                        Email = reader["Email"].ToString() ?? "",
                        CreateAt = DateTime.Parse(reader["CreateAt"].ToString() ?? DateTime.MinValue.ToString()),
                        Total = Convert.ToDecimal(reader["Total"]),
                    };

                    list.Add(payment);
                }
            }
            connect.closeConnection();

            return list;
        }
        public int getCountRow_Pagination(int pageIndex, int pageSize, string? searchString)
        {
            connect.openConnection();

            // khai báo biến lưu số lượng Row truy vấn được
            int count = 0;

            //Nếu chuỗi tìm kiếm có dữ liệu thì thêm câu lệnh SQL WHERE
            string condition = "";
            if (searchString != "" && searchString != null)
            {
                condition = @" Where a.firstName Like '%" + searchString + "%' or a.lastName like '%" + searchString + "%' or a.phone like '%" + searchString + "%' ";
            }

            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;

                //Câu truy vấn
                string query = @" 
             SELECT Count(*) as CountRow
             FROM orders a join customer  b on a.customerId = b.Id 
                ";
                 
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
