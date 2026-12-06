using System.Data;
using System.Data.SqlClient;
using ShopEase.Models;

namespace ShopEase.Data
{
    /// <summary>
    /// All SQL about products. The form contains NO SQL.
    /// Every query is parameterized, and every owner query is filtered by ShopId
    /// (data isolation: owner A can never see or change owner B's products).
    /// </summary>
    public class ProductRepository
    {
        // Fills the Category ComboBox
        public DataTable GetCategories()
        {
            return DbHelper.GetDataTable(
                "SELECT CategoryId, CategoryName FROM Categories ORDER BY CategoryName");
        }

        // READ - this shop's products, with an optional search keyword
        public DataTable GetByShop(int shopId, string keyword)
        {
            string sql = @"SELECT p.ProductId, p.ProductName, p.Brand, c.CategoryName, p.CategoryId,
                                  p.Price, p.Stock, p.MinStock, p.AddedOn
                           FROM Products p
                           JOIN Categories c ON c.CategoryId = p.CategoryId
                           WHERE p.ShopId = @shopId
                             AND (p.ProductName LIKE @kw OR p.Brand LIKE @kw)
                           ORDER BY p.ProductId";
            return DbHelper.GetDataTable(sql,
                new SqlParameter("@shopId", shopId),
                new SqlParameter("@kw", "%" + keyword + "%"));
        }

        // CREATE
        public int Add(Product p)
        {
            string sql = @"INSERT INTO Products (ShopId, CategoryId, ProductName, Brand, Price, Stock, MinStock)
                           VALUES (@shopId, @catId, @name, @brand, @price, @stock, @minStock)";
            return DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@shopId", p.ShopId),
                new SqlParameter("@catId", p.CategoryId),
                new SqlParameter("@name", p.Name),
                new SqlParameter("@brand", (object)p.Brand ?? System.DBNull.Value),
                new SqlParameter("@price", p.Price),
                new SqlParameter("@stock", p.Stock),
                new SqlParameter("@minStock", p.MinStock));
        }

        // UPDATE - ShopId in the WHERE clause: an owner can never edit another shop's product
        public int Update(Product p)
        {
            string sql = @"UPDATE Products
                           SET CategoryId = @catId, ProductName = @name, Brand = @brand,
                               Price = @price, Stock = @stock, MinStock = @minStock
                           WHERE ProductId = @id AND ShopId = @shopId";
            return DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@catId", p.CategoryId),
                new SqlParameter("@name", p.Name),
                new SqlParameter("@brand", (object)p.Brand ?? System.DBNull.Value),
                new SqlParameter("@price", p.Price),
                new SqlParameter("@stock", p.Stock),
                new SqlParameter("@minStock", p.MinStock),
                new SqlParameter("@id", p.ProductId),
                new SqlParameter("@shopId", p.ShopId));
        }

        // DELETE - again filtered by ShopId
        public int Delete(int productId, int shopId)
        {
            return DbHelper.ExecuteNonQuery(
                "DELETE FROM Products WHERE ProductId = @id AND ShopId = @shopId",
                new SqlParameter("@id", productId),
                new SqlParameter("@shopId", shopId));
        }
    }
}
