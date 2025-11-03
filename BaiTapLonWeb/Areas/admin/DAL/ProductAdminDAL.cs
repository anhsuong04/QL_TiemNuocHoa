using Microsoft.Data.SqlClient;
using BaiTapLonWeb.Areas.admin.Models;
using BaiTapLonWeb.Database;

namespace BaiTapLonWeb.Areas.admin.DAL
{
    public class ProductAdminDAL
    {
        DbConnect connect = new DbConnect();
        public List<ProductAdmin> getAll()
        {
            connect.openConnection();
            List<ProductAdmin> list = new List<ProductAdmin>();
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"select a.id as ProductId, a.title as ProductTitle, a.content as ProductContent,a.detail as ProductDetail, a.img as ProductImg, a.price as ProductPrice,
                        a.pricesale as ProductPriceSale, a.quantity as ProductQuantity,
                        a.rate as ProductRate, a.createAt as ProductCreateAt,a.createby as ProductCreateBy, a.updateAt as ProductUpdateAt, 
                        a.updateBy as ProductUpdateBy, 
                        b.id as SupplierId, b.title as SupplierTitle,
                        c.id as CategoryId, c.title as CategoryTitle 
                        from product a join category c on a.categoryid = c.Id 
                                        join supplier b on a.supplierid=b.Id";
                command.CommandText = query;
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    // ================== Cách 1 ===============
                    ProductAdmin product = new ProductAdmin()
                    {
                        Id = Convert.ToInt32(reader["ProductId"]),
                        Title = reader["ProductTitle"].ToString() ?? "",
                        SupplierId = Convert.ToInt32(reader["SupplierId"]),
                        SupplierTitle = reader["SupplierTitle"].ToString() ?? "",
                        Content = reader["ProductContent"].ToString() ?? "",
                        Detail = reader["ProductDetaIl"].ToString() ?? "",
                        Img =reader["ProductImg"].ToString() ?? "",
                        Price = Convert.ToInt32(reader["ProductPrice"]),
                        PriceSale = Convert.ToInt32(reader["ProductPriceSale"]),
                        Quantity = Convert.ToInt32(reader["ProductQuantity"]),
                        CategoryId = Convert.ToInt32(reader["CategoryId"]),
                        CategoryTitle = reader["CategoryTitle"].ToString(),
                        Rate = Convert.ToDouble(reader["ProductRate"].ToString()),
                        CreateAt =DateTime.Parse(reader["ProductCreateAt"]?.ToString()),
                        CreateBy =reader["ProductCreateBy"]?.ToString(),
                        UpdateAt = DateTime.Parse(reader["ProductUpdateAt"]?.ToString()),
                        UpdateBy = reader["ProductUpdateBy"]?.ToString(),
                    };
                   
                    list.Add(product);
                }
            }
            connect.closeConnection();
            return list;
        }
        public bool AddNew(ProductFormAdmin productNew)
        {
            connect.openConnection();
            try
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connect.getConnecttion();
                    command.CommandType = System.Data.CommandType.Text;
                    string query = @"insert into product (title, supplierid, content, detail,img, price, pricesale,
                             categoryid, quantity, rate, createat, createby, updateat, updateby)
                             values (@title, @supplierid, @content,@detail, @img, @price, @pricesale,
                             @categoryid, @quantity, @rate, @createat, @createby, @updateat, @updateby)";
                    command.CommandText = query;

                    command.Parameters.AddWithValue("@title", productNew.Title);
                    command.Parameters.AddWithValue("@supplierid", productNew.SupplierId);
                    command.Parameters.AddWithValue("@content", productNew.Content);
                    command.Parameters.AddWithValue("@Detail", productNew.Detail);
                    command.Parameters.AddWithValue("@img", productNew.Img);
                    command.Parameters.AddWithValue("@price", productNew.Price);
                    command.Parameters.AddWithValue("@pricesale", productNew.PriceSale);
                    command.Parameters.AddWithValue("@categoryid", productNew.CategoryId);
                    command.Parameters.AddWithValue("@quantity", productNew.Quantity);
                    command.Parameters.AddWithValue("@rate", productNew.Rate);
                    command.Parameters.AddWithValue("@createat", productNew.CreateAt);
                    command.Parameters.AddWithValue("@createby", productNew.CreateBy ?? "system");
                    command.Parameters.AddWithValue("@updateat", productNew.UpdateAt);
                    command.Parameters.AddWithValue("@updateby", productNew.UpdateBy ?? "system");

                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while inserting product: " + ex.ToString());
                return false;
            }
            finally
            {
                connect.closeConnection();
            }
        }
        public ProductAdmin GetProductById(int Id)
        {
            connect.openConnection();
            ProductAdmin product = new ProductAdmin();
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"select a.id as ProductId, a.title as ProductTitle, a.content as ProductContent, a.detail as ProductDetail,
                        a.img as ProductImg, a.price as ProductPrice,
                        a.pricesale as ProductPriceSale, a.quantity as ProductQuantity,
                        a.rate as ProductRate, a.createAt as ProductCreateAt,a.createby as ProductCreateBy, a.updateAt as ProductUpdateAt, 
                        a.updateBy as ProductUpdateBy, 
                        b.id as SupplierId, b.title as SupplierTitle,
                        c.id as CategoryId, c.title as CategoryTitle 
                        from product a join category c on a.categoryid = c.Id 
                                        join supplier b on a.supplierid=b.Id
                        where a.Id = @Id ";
                command.CommandText = query;
                command.Parameters.AddWithValue("@Id", Id);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    product = new ProductAdmin()
                    {
                        Id = Convert.ToInt32(reader["ProductId"]),
                        Title = reader["ProductTitle"].ToString() ?? "",
                        SupplierId = Convert.ToInt32(reader["SupplierId"]),
                        SupplierTitle = reader["SupplierTitle"].ToString() ?? "",
                        Content = reader["ProductContent"].ToString() ?? "",
                        Detail = reader["ProductDetail"].ToString() ?? "",
                        Img = reader["ProductImg"].ToString() ?? "",
                        Price = Convert.ToInt32(reader["ProductPrice"]),
                        PriceSale = Convert.ToInt32(reader["ProductPriceSale"]),
                        Quantity = Convert.ToInt32(reader["ProductQuantity"]),
                        CategoryId = Convert.ToInt32(reader["CategoryId"]),
                        CategoryTitle = reader["CategoryTitle"].ToString(),
                        Rate = Convert.ToDouble(reader["ProductRate"].ToString()),
                        CreateAt =DateTime.Parse(reader["ProductCreateAt"]?.ToString()),
                        CreateBy =reader["ProductCreateBy"]?.ToString(),
                        UpdateAt = DateTime.Parse(reader["ProductUpdateAt"]?.ToString()),
                        UpdateBy = reader["ProductUpdateBy"]?.ToString(),
                    };
                }
            }
            connect.closeConnection();
            return product;
        }
        public bool UpdateProduct(ProductFormAdmin productNew, int Id)
        {
            connect.openConnection();
            int isSuccess = 0;
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"update product
                set title = @title,supplierid=@supplierid, content = @content,detail=@detail, img = @img, price = @price,
                pricesale=@pricesale,categoryid = @categoryid, quantity=@quantity, 
                rate = @rate, updateat = @updateat, updateby = @updateby where id = @id";
                command.CommandText = query;
                command.Parameters.AddWithValue("@id", Id);
                command.Parameters.AddWithValue("@title", productNew.Title);
                command.Parameters.AddWithValue("@supplierid", productNew.SupplierId);
                command.Parameters.AddWithValue("@content", productNew.Content);
                command.Parameters.AddWithValue("@detail", productNew.Detail);
                command.Parameters.AddWithValue("@img", productNew.Img);
                command.Parameters.AddWithValue("@price", productNew.Price);
                command.Parameters.AddWithValue("@pricesale", productNew.PriceSale);
                command.Parameters.AddWithValue("@quantity", productNew.Quantity);
                command.Parameters.AddWithValue("@categoryid",productNew.CategoryId);
                command.Parameters.AddWithValue("@rate", productNew.Rate);
                command.Parameters.AddWithValue("@updateat", productNew.UpdateAt);
                command.Parameters.AddWithValue("@updateby", productNew.UpdateBy);
                isSuccess = command.ExecuteNonQuery();
            }
            connect.closeConnection();
            return isSuccess > 0;
        }
        public bool DeleteProduct(int Id)
        {
            connect.openConnection();
            int isSuccess = 0;
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"DELETE FROM product WHERE id = @id ";
                command.CommandText = query;
                command.Parameters.AddWithValue("@id", Id);
                isSuccess = command.ExecuteNonQuery();
            }
            connect.closeConnection();
            return isSuccess > 0;
        }
        // Lấy danh sách sản phầm theo phân trang (số trang hiện tại, số hàng trong 1 trang)
        public List<ProductAdmin> getProduct_Pagination(int pageIndex, int pageSize, string? searchString, string sortOrder)
        {
            connect.openConnection();

            List<ProductAdmin> list = new List<ProductAdmin>();
            //Nếu chuỗi tìm kiếm có dữ liệu thì thêm câu lệnh SQL WHERE
            string condition = "";
            if (searchString != "" && searchString != null)
            {
                condition = @" Where a.title Like '%" + searchString + "%' or a.content like '%" + searchString + "%'   or a.detail like '%" + searchString + "%' ";
            }

            //Truy vấn Sắp xếp
            string sortQuery = " ORDER BY a.id ";
            if (!string.IsNullOrEmpty(sortOrder))
            {
                switch (sortOrder)
                {
                    case "id_desc":
                        sortQuery = " ORDER BY a.id DESC ";
                        break;
                    case "title":
                        sortQuery = " ORDER BY a.title ";
                        break;
                    case "title_desc":
                        sortQuery = " ORDER BY a.title DESC ";
                        break;
                    case "price":
                        sortQuery = " ORDER BY a.price ";
                        break;
                    case "price_desc":
                        sortQuery = " ORDER BY a.price DESC ";
                        break;
                    case "pricesale":
                        sortQuery = " ORDER BY a.pricesale ";
                        break;
                    case "pricesale_desc":
                        sortQuery = " ORDER BY a.pricesale DESC ";
                        break;
                    case "quantity":
                        sortQuery = " ORDER BY a.quantity ";
                        break;
                    case "quantity_desc":
                        sortQuery = " ORDER BY a.quantity DESC ";
                        break;
                    case "rate":
                        sortQuery = " ORDER BY a.rate ";
                        break;
                    case "rate_desc":
                        sortQuery = " ORDER BY a.rate DESC ";
                        break;

                    default:
                        sortQuery = " ORDER BY a.id ";
                        break;
                }
            }
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;

                //Truy vấn lồng nhau
                // ROW_NUMBER() OVER(ORDER BY a.id asc) AS RowNumber tạo thêm 1 cột để lưu index (tương tự số thứ tự)
                // sau đó sử dụng câu lệnh BETWEEN(start, end) để lấy dữ liệu có RowNumber (index ở trên): 
                //      start <= RowNumber <= end
                string query = @" 
                        SELECT * FROM (
                         SELECT ROW_NUMBER() OVER( "+ sortQuery + @") AS RowNumber,
                            a.id as ProductId, a.title as ProductTitle, a.content as ProductContent, a.detail as ProductDetail,
                        a.img as ProductImg, a.price as ProductPrice,
                        a.pricesale as ProductPriceSale, a.quantity as ProductQuantity,
                        a.rate as ProductRate, a.createat as ProductCreateAt,a.createby as ProductCreateBy, a.updateat as ProductUpdateAt, 
                        a.updateby as ProductUpdateBy, 
                        b.id as SupplierId, b.title as SupplierTitle,
                        c.id as CategoryId, c.title as CategoryTitle 
                        from product a join category c on a.categoryid = c.Id 
                                        join supplier b on a.supplierid = b.Id
                             "  + condition +  @"
     	                    ) TableResult
                        WHERE TableResult.RowNumber BETWEEN( @PageIndex -1) * @PageSize + 1 
                         AND @PageIndex * @PageSize ";


                command.CommandText = query;
                command.Parameters.AddWithValue("@PageIndex", pageIndex);
                command.Parameters.AddWithValue("@PageSize", pageSize);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    ProductAdmin product = new ProductAdmin()
                    {
                        Id = Convert.ToInt32(reader["ProductId"]),
                        Title = reader["ProductTitle"].ToString() ?? "",
                        SupplierId = Convert.ToInt32(reader["SupplierId"]),
                        SupplierTitle = reader["SupplierTitle"].ToString() ?? "",
                        Content = reader["ProductContent"].ToString() ?? "",
                        Detail = reader["ProductDetail"].ToString() ?? "",
                        Img = reader["ProductImg"].ToString() ?? "",
                        Price = Convert.ToInt32(reader["ProductPrice"]),
                        PriceSale = Convert.ToInt32(reader["ProductPriceSale"]),
                        Quantity = Convert.ToInt32(reader["ProductQuantity"]),
                        CategoryId = Convert.ToInt32(reader["CategoryId"]),
                        CategoryTitle = reader["CategoryTitle"].ToString(),
                        Rate = Convert.ToDouble(reader["ProductRate"].ToString()),
                        CreateAt =DateTime.Parse(reader["ProductCreateAt"]?.ToString()),
                        CreateBy =reader["ProductCreateBy"]?.ToString(),
                        UpdateAt = DateTime.Parse(reader["ProductUpdateAt"]?.ToString()),
                        UpdateBy = reader["ProductUpdateBy"]?.ToString(),
                    };

                    list.Add(product);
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
                condition = @" Where a.title Like '%" + searchString + "%' or a.content like '%" + searchString + "%' ";
            }

            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;

                //Câu truy vấn
                string query = @" 
             SELECT Count(*) as CountRow
             from product a join category c on a.categoryid = c.Id 
                          join supplier b on a.supplierid = b.Id";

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
