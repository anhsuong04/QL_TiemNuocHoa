using Microsoft.Data.SqlClient;
using BaiTapLonWeb.Areas.admin.Models;
using BaiTapLonWeb.Database;

namespace BaiTapLonWeb.Areas.admin.DAL
{
    public class CategoryAdminDAL
    {
        DbConnect connect = new DbConnect();
        public List<CategoryAdmin> getAll()
        {
            connect.openConnection();
            List<CategoryAdmin> list = new List<CategoryAdmin>();
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"select * from category ";
                command.CommandText = query;
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    CategoryAdmin category = new CategoryAdmin()
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Title = reader["Title"].ToString() ?? "",
                        Content = reader["Content"].ToString() ?? "",
                        SeoTitle = reader["SeoTitle"]?.ToString(),
                        SeoDescription = reader["SeoDescription"]?.ToString() ,
                        SeoKeyWords = reader["SeoKeyWords"]?.ToString() ,
                        CreateAt = DateTime.Parse(reader["CreateAt"]?.ToString()),
                        CreateBy = reader["CreateBy"]?.ToString() ,
                        UpdateAt = DateTime.Parse(reader["UpdateAt"]?.ToString()),
                        UpdateBy = reader["UpdateBy"]?.ToString(),
                    };
                    list.Add(category);
                }
            }
            connect.closeConnection();
            return list;
        }
        public bool AddNew(CategoryAdmin categoryAdd)
        {
            connect.openConnection();
            int id = 0;
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"insert into category(title, content, seotitle, seodescription, seokeywords ,createat,createby, updateat,updateby)
                                values(@title, @content,@seotitle,@seodescription,@seokeywords, @createat,@createby, @updateat,@updateby); ";
                command.CommandText = query;
                command.Parameters.AddWithValue("@title", categoryAdd.Title);
                command.Parameters.AddWithValue("@content", categoryAdd.Content);
                command.Parameters.AddWithValue("@seotitle", categoryAdd.SeoTitle);
                command.Parameters.AddWithValue("@seodescription", categoryAdd.SeoDescription);
                command.Parameters.AddWithValue("@seokeywords", categoryAdd.SeoKeyWords);
                command.Parameters.AddWithValue("@createat", categoryAdd.CreateAt);
                command.Parameters.AddWithValue("@createby", categoryAdd.CreateBy);
                command.Parameters.AddWithValue("@updateat", categoryAdd.UpdateAt);
                command.Parameters.AddWithValue("@updateby", categoryAdd.UpdateBy);

                Console.WriteLine("command Insert Category: " +
               command.CommandText);
                id = command.ExecuteNonQuery();
            }
            connect.closeConnection();
            return id > 0;
        }

        public CategoryAdmin getCategoryById(int id)
        {
            connect.openConnection();
            CategoryAdmin category = new CategoryAdmin();
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"select * from category where Id = " + id;
                command.CommandText = query;
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    category.Id = id;
                    category.Title = reader["Title"].ToString() ?? "";
                    category.Content = reader["Content"].ToString() ?? "";
                    category.SeoTitle = reader["SeoTitle"]?.ToString();
                    category.SeoDescription = reader["SeoDescription"]?.ToString();
                    category.SeoKeyWords = reader["SeoKeyWords"]?.ToString();
                    category.CreateAt =DateTime.Parse(reader["CreateAt"]?.ToString());
                    category.CreateBy = reader["CreateBy"]?.ToString();
                    category.UpdateAt = DateTime.Parse(reader["UpdateAt"]?.ToString());
                    category.UpdateBy = reader["UpdateBy"]?.ToString();
                }
            }
            connect.closeConnection();
            return category;
        }
        public bool updateCategoryById(int id, CategoryAdmin categoryUpdate)
        {
            connect.openConnection();
            int isSuccess = 0;
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"update category set title = @title, content = @content,seotitle=@seotitle,
                                seodescription = @seodescription, seokeywords = @seokeywords, updateat = @updateat, 
                                updateby=@updateby where Id = @id";
                command.CommandText = query;
                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@title", categoryUpdate.Title);
                command.Parameters.AddWithValue("@content", categoryUpdate.Content);
                command.Parameters.AddWithValue("@seotitle", categoryUpdate.SeoTitle);
                command.Parameters.AddWithValue("@seodescription", categoryUpdate.SeoDescription);
                command.Parameters.AddWithValue("@seokeywords", categoryUpdate.SeoKeyWords);
                command.Parameters.AddWithValue("@updateat",categoryUpdate.UpdateAt);
                command.Parameters.AddWithValue("@updateby", categoryUpdate.UpdateBy);
                Console.WriteLine("command update Category: " +command.CommandText);
                isSuccess = command.ExecuteNonQuery();
            }
            connect.closeConnection();
            return isSuccess > 0;
        }
        public bool deleteCategoryById(int id)
        {
            connect.openConnection();
            int isSuccess = 0;
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connect.getConnecttion();
                command.CommandType = System.Data.CommandType.Text;
                string query = @"DELETE FROM category WHERE id = @id;";
                command.CommandText = query;
                command.Parameters.AddWithValue("@id", id);
                Console.WriteLine("command delete Category: " +
               command.CommandText);
                isSuccess = command.ExecuteNonQuery();
            }
            connect.closeConnection();
            return isSuccess > 0;
        }
    }
}
