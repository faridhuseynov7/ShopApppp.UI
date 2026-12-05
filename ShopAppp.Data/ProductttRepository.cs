using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ShopApppp.Data
{
    public class ProductttRepository : IProductttRepository
    {
        private readonly string _connectionString;

        public ProductttRepository()
        {
            ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings["ShopDbbbConnection"];
            if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
            {
                throw new InvalidOperationException("ShopDbConnection bağlantı sətri tapılmadı.");
            }
            _connectionString = setting.ConnectionString;
        }

        public List<Producttt> GetAll()
        {
            List<Producttt> products = new List<Producttt>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string sql = @"
                    SELECT p.ProductId, p.Name, p.Price, p.Stock, p.CategoryId, c.Name AS CategoryName
                    FROM Products p
                    INNER JOIN Categories c ON p.CategoryId = c.CategoryId
                    ORDER BY p.ProductId";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new Producttt
                        {
                            ProductId = reader.GetInt32(reader.GetOrdinal("ProductId")),
                            Name = reader.GetString(reader.GetOrdinal("Name")),
                            Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                            Stock = reader.GetInt32(reader.GetOrdinal("Stock")),
                            CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                            CategoryName = reader.GetString(reader.GetOrdinal("CategoryName"))
                        });
                    }
                }
            }

            return products;
        }

        public void Add(Producttt p)
        {
            if (p == null)
                throw new ArgumentNullException(nameof(p));

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string sql = @"
                    INSERT INTO Products (Name, Price, Stock, CategoryId)
                    VALUES (@name, @price, @stock, @categoryId)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = p.Name.Trim();
                    SqlParameter priceParam = cmd.Parameters.Add("@price", SqlDbType.Decimal);
                    priceParam.Precision = 10;
                    priceParam.Scale = 2;
                    priceParam.Value = p.Price;
                    cmd.Parameters.Add("@stock", SqlDbType.Int).Value = p.Stock;
                    cmd.Parameters.Add("@categoryId", SqlDbType.Int).Value = p.CategoryId;

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Producttt p)
        {
            if (p == null)
                throw new ArgumentNullException(nameof(p));

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string sql = @"
                    UPDATE Products
                    SET Name = @name,
                        Price = @price,
                        Stock = @stock,
                        CategoryId = @categoryId
                    WHERE ProductId = @productId";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = p.Name.Trim();
                    SqlParameter priceParam = cmd.Parameters.Add("@price", SqlDbType.Decimal);
                    priceParam.Precision = 10;
                    priceParam.Scale = 2;
                    priceParam.Value = p.Price;
                    cmd.Parameters.Add("@stock", SqlDbType.Int).Value = p.Stock;
                    cmd.Parameters.Add("@categoryId", SqlDbType.Int).Value = p.CategoryId;
                    cmd.Parameters.Add("@productId", SqlDbType.Int).Value = p.ProductId;

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string sql = "DELETE FROM Products WHERE ProductId = @productId";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@productId", SqlDbType.Int).Value = id;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Categoryyy> GetCategories()
        {
            List<Categoryyy> categories = new List<Categoryyy>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string sql = "SELECT CategoryId, Name FROM Categories ORDER BY CategoryId";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(new Categoryyy
                        {
                            CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                            Name = reader.GetString(reader.GetOrdinal("Name"))
                        });
                    }
                }
            }

            return categories;
        }
    }
}