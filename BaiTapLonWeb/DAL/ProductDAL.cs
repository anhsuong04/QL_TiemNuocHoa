using Microsoft.Data.SqlClient;
using BaiTapLonWeb.Areas.admin.Models;
using BaiTapLonWeb.Database;
using BaiTapLonWeb.Models;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BaiTapLonWeb.DAL
{
    public class ProductDAL
    {
        DbConnect connect = new DbConnect();
        public List<Product> GetListProduct(int? idCategory, int? idSupplier)
        {
            connect.openConnection();
            List<Product> list = new List<Product>();
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;

                // Câu truy vấn ban đầu
                string query = @"select a.id as ProductId, a.title as ProductTitle, a.content as ProductContent, a.img as ProductImg, a.price as ProductPrice,
                         a.pricesale as ProductPriceSale, a.quantity as ProductQuantity,
                         a.rate as ProductRate, a.createAt as ProductCreateAt,a.createby as ProductCreateBy, a.updateAt as ProductUpdateAt, 
                         a.updateBy as ProductUpdateBy, 
                         b.id as SupplierId, b.title as SupplierTitle,
                         c.id as CategoryId, c.title as CategoryTitle 
                         from product a 
                         join category c on a.categoryid = c.Id 
                         join supplier b on a.supplierid = b.Id";

                // Thêm điều kiện lọc nếu có
                bool hasWhereClause = false;

                if (idCategory.HasValue || idSupplier.HasValue)
                {
                    query += " WHERE";  // Bắt đầu phần WHERE

                    if (idCategory.HasValue)
                    {
                        query += " c.Id = @idCategory";
                        command.Parameters.AddWithValue("@idCategory", idCategory.Value);
                        hasWhereClause = true;
                    }

                    if (idSupplier.HasValue)
                    {
                        if (hasWhereClause)
                        {
                            query += " AND"; // Nếu đã có điều kiện WHERE, thêm "AND"
                        }
                        query += " b.Id = @idSupplier";
                        command.Parameters.AddWithValue("@idSupplier", idSupplier.Value);
                    }
                }

                command.CommandText = query;

                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Product product = new Product()
                    {
                        Id = Convert.ToInt32(reader["ProductId"]),
                        Title = reader["ProductTitle"].ToString() ?? "",
                        SupplierId = Convert.ToInt32(reader["SupplierId"]),
                        SupplierTitle = reader["SupplierTitle"].ToString() ?? "",
                        Content = reader["ProductContent"].ToString() ?? "",
                        Img = reader["ProductImg"].ToString() ?? "",
                        Price = Convert.ToDecimal(reader["ProductPrice"]),
                        PriceSale = Convert.ToDecimal(reader["ProductPriceSale"]),
                        Quantity = Convert.ToInt32(reader["ProductQuantity"]),
                        CategoryId = Convert.ToInt32(reader["CategoryId"]),
                        CategoryTitle = reader["CategoryTitle"].ToString(),
                        Rate = Convert.ToDouble(reader["ProductRate"].ToString()),
                        CreateAt = DateTime.Parse(reader["ProductCreateAt"]?.ToString()),
                        CreateBy = reader["ProductCreateBy"]?.ToString(),
                        UpdateAt = DateTime.Parse(reader["ProductUpdateAt"]?.ToString()),
                        UpdateBy = reader["ProductUpdateBy"]?.ToString(),
                    };
                    list.Add(product);
                }
            }
            connect.closeConnection();
            return list;
        }

        public Product GetProductById(int Id)
        {
            connect.openConnection();
            Product product = new Product();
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
                                        join supplier b on a.supplierid=b.Id where a.Id = @Id ";
                command.CommandText = query;
                command.Parameters.AddWithValue("@Id", Id);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    product = new Product()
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
        public List<Product> GetFeaturedProducts(int limitProduct)
        {
            // get from product table
            // top limitProduct
            // sort by product.rate desc
            connect.openConnection();
            List<Product> list = new List<Product>();
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"select top " + limitProduct + @" a.id as ProductId, a.title as ProductTitle, a.content as ProductContent,a.detail as ProductDetail, a.img as ProductImg, a.price as ProductPrice,
                        a.pricesale as ProductPriceSale, a.quantity as ProductQuantity,
                        a.rate as ProductRate, a.createAt as ProductCreateAt,a.createby as ProductCreateBy, a.updateAt as ProductUpdateAt, 
                        a.updateBy as ProductUpdateBy, 
                        b.id as SupplierId, b.title as SupplierTitle,
                        c.id as CategoryId, c.title as CategoryTitle 
                        from product a join category c on a.categoryid = c.Id 
                                        join supplier b on a.supplierid=b.Id
                    order by a.rate desc;";

                command.CommandText = query;
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    // ================== Cách 1 ===============
                    Product product = new Product()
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
        public List<Product> GetRelatedProducts(int categoryId, int currentProductId, int limitProduct)
        {
            connect.openConnection();
            List<Product> list = new List<Product>();

            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = CommandType.Text;

                string query = @"
            SELECT TOP (@Limit)
                a.id as ProductId, a.title as ProductTitle, a.content as ProductContent,a.detail as ProductDetail, a.img as ProductImg, a.price as ProductPrice,
                        a.pricesale as ProductPriceSale, a.quantity as ProductQuantity,
                        a.rate as ProductRate, a.createAt as ProductCreateAt,a.createby as ProductCreateBy, a.updateAt as ProductUpdateAt, 
                        a.updateBy as ProductUpdateBy, 
                        b.id as SupplierId, b.title as SupplierTitle,
                        c.id as CategoryId, c.title as CategoryTitle 
                        from product a join category c on a.categoryid = c.Id 
                                        join supplier b on a.supplierid=b.Id
            WHERE c.Id = @CategoryId AND a.id != @CurrentProductId
            ORDER BY a.rate DESC";

                command.CommandText = query;
                command.Parameters.AddWithValue("@CategoryId", categoryId);
                command.Parameters.AddWithValue("@CurrentProductId", currentProductId);
                command.Parameters.AddWithValue("@Limit", limitProduct);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Product product = new Product()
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
        public List<Product> GetProducts_Pagination(int? idCategory, int? idSupplier, int pageIndex, int pageSize, string sortOrder, string? searchString)
        {
            connect.openConnection();

            List<Product> list = new List<Product>();

            // Điều kiện Category và Supplier
            string conditions = "";
            if (searchString != "" && searchString != null)
            {
                conditions = @" Where a.title Like '%" + searchString + "%' or a.content like '%" + searchString + "%' ";
            }

            if (idCategory.HasValue)
            {
                conditions += " WHERE a.categoryId = @CategoryId";
            }

            if (idSupplier.HasValue)
            {
                if (string.IsNullOrEmpty(conditions))
                {
                    conditions += " WHERE a.supplierId = @SupplierId";
                }
                else
                {
                    conditions += " AND a.supplierId = @SupplierId";
                }
            }
           
            // Truy vấn Sắp xếp
            string sortQuery = " ORDER BY a.id ";
            if (!string.IsNullOrEmpty(sortOrder))
            {
                switch (sortOrder)
                {
                    case "pricesale_desc":
                        sortQuery = " ORDER BY a.pricesale DESC ";
                        break;
                    case "pricesale":
                        sortQuery = " ORDER BY a.pricesale  ";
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

                string query = $@"
            SELECT * FROM (
                SELECT ROW_NUMBER() OVER( {sortQuery} ) AS RowNumber,
                       a.id AS ProductId, a.title AS ProductTitle, a.content AS ProductContent,
                       a.detail AS ProductDetail, a.img AS ProductImg, a.price AS ProductPrice,
                       a.pricesale AS ProductPriceSale, a.quantity AS ProductQuantity,
                       a.rate AS ProductRate, a.createAt AS ProductCreateAt,
                       a.createby AS ProductCreateBy, a.updateAt AS ProductUpdateAt, 
                       a.updateBy AS ProductUpdateBy,
                       b.id AS SupplierId, b.title AS SupplierTitle,
                       c.id AS CategoryId, c.title AS CategoryTitle
                FROM product a
                     JOIN category c ON a.categoryId = c.Id 
                     JOIN supplier b ON a.supplierId = b.Id
                {conditions}
            ) AS TableResult
            WHERE TableResult.RowNumber BETWEEN (@PageIndex - 1) * @PageSize + 1 AND @PageIndex * @PageSize"; 

                command.CommandText = query;

                // Gán tham số cho câu truy vấn
                if (idCategory.HasValue)
                {
                    command.Parameters.AddWithValue("@CategoryId", idCategory.Value);
                }

                if (idSupplier.HasValue)
                {
                    command.Parameters.AddWithValue("@SupplierId", idSupplier.Value);
                }

                command.Parameters.AddWithValue("@PageIndex", pageIndex);
                command.Parameters.AddWithValue("@PageSize", pageSize);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Product product = new Product()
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
                        CreateAt = DateTime.Parse(reader["ProductCreateAt"]?.ToString()),
                        CreateBy = reader["ProductCreateBy"]?.ToString(),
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
