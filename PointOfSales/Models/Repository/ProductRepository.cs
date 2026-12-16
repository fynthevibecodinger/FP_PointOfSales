using System;
using System.Collections.Generic;
using System.Data.SQLite;
using PointOfSales.Models.Context;
using PointOfSales.Models.Entity;

namespace PointOfSales.Models.Repository
{
    public class ProductRepository
    {
        public List<Product> GetAll(string keyword = "", int categoryId = 0, bool activeOnly = false)
        {
            List<Product> list = new List<Product>();
            string kw = (keyword ?? string.Empty).Trim();

            using (DbContext ctx = new DbContext())
            {
                const string sql = @"
                    SELECT p.id, p.sku, p.category_id, c.name AS category_name, p.name,
                           p.buy_price, p.sell_price, p.stock, p.min_stock, p.image_path, p.is_active
                    FROM products p
                    INNER JOIN categories c ON c.id = p.category_id
                    WHERE (@kw = '' OR LOWER(p.sku) LIKE '%' || LOWER(@kw) || '%' OR LOWER(p.name) LIKE '%' || LOWER(@kw) || '%')
                      AND (@catId = 0 OR p.category_id = @catId)
                      AND (@activeOnly = 0 OR p.is_active = 1)
                    ORDER BY p.name ASC;";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@kw", kw);
                    cmd.Parameters.AddWithValue("@catId", categoryId);
                    cmd.Parameters.AddWithValue("@activeOnly", activeOnly ? 1 : 0);

                    using (SQLiteDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(MapProduct(r));
                        }
                    }
                }
            }

            return list;
        }

        public Product GetById(int id)
        {
            using (DbContext ctx = new DbContext())
            {
                const string sql = @"
                    SELECT p.id, p.sku, p.category_id, c.name AS category_name, p.name,
                           p.buy_price, p.sell_price, p.stock, p.min_stock, p.image_path, p.is_active
                    FROM products p
                    INNER JOIN categories c ON c.id = p.category_id
                    WHERE p.id = @id
                    LIMIT 1;";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (SQLiteDataReader r = cmd.ExecuteReader())
                    {
                        return r.Read() ? MapProduct(r) : null;
                    }
                }
            }
        }

        public Product GetBySku(string sku)
        {
            using (DbContext ctx = new DbContext())
            {
                const string sql = @"
                    SELECT p.id, p.sku, p.category_id, c.name AS category_name, p.name,
                           p.buy_price, p.sell_price, p.stock, p.min_stock, p.image_path, p.is_active
                    FROM products p
                    INNER JOIN categories c ON c.id = p.category_id
                    WHERE LOWER(p.sku) = LOWER(@sku) AND p.is_active = 1
                    LIMIT 1;";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@sku", sku);
                    using (SQLiteDataReader r = cmd.ExecuteReader())
                    {
                        return r.Read() ? MapProduct(r) : null;
                    }
                }
            }
        }

        public bool SkuExists(string sku, int excludeId = 0)
        {
            using (DbContext ctx = new DbContext())
            {
                const string sql = "SELECT COUNT(1) FROM products WHERE LOWER(sku) = LOWER(@sku) AND id <> @id;";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@sku", sku);
                    cmd.Parameters.AddWithValue("@id", excludeId);
                    return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public int Create(Product product)
        {
            using (DbContext ctx = new DbContext())
            {
                const string sql = @"
                    INSERT INTO products (sku, category_id, name, buy_price, sell_price, stock, min_stock, image_path, is_active)
                    VALUES (@sku, @catId, @name, @buy, @sell, 0, @minStock, @img, @active);
                    SELECT last_insert_rowid();";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    BindSaveParameters(cmd, product);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public void Update(Product product)
        {
            using (DbContext ctx = new DbContext())
            {
                const string sql = @"
                    UPDATE products
                    SET sku = @sku,
                        category_id = @catId,
                        name = @name,
                        buy_price = @buy,
                        sell_price = @sell,
                        min_stock = @minStock,
                        image_path = @img,
                        is_active = @active
                    WHERE id = @id;";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    BindSaveParameters(cmd, product);
                    cmd.Parameters.AddWithValue("@id", product.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void SetActiveStatus(int productId, bool isActive)
        {
            using (DbContext ctx = new DbContext())
            {
                const string sql = "UPDATE products SET is_active = @active WHERE id = @id;";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@active", isActive ? 1 : 0);
                    cmd.Parameters.AddWithValue("@id", productId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void BindSaveParameters(SQLiteCommand cmd, Product p)
        {
            cmd.Parameters.AddWithValue("@sku", p.Sku);
            cmd.Parameters.AddWithValue("@catId", p.CategoryId);
            cmd.Parameters.AddWithValue("@name", p.Name);
            cmd.Parameters.AddWithValue("@buy", p.BuyPrice);
            cmd.Parameters.AddWithValue("@sell", p.SellPrice);
            cmd.Parameters.AddWithValue("@minStock", p.MinStock);
            cmd.Parameters.AddWithValue("@img", p.ImagePath ?? string.Empty);
            cmd.Parameters.AddWithValue("@active", p.IsActive ? 1 : 0);
        }

        private static Product MapProduct(SQLiteDataReader r)
        {
            return new Product
            {
                Id = Convert.ToInt32(r["id"]),
                Sku = r["sku"].ToString(),
                CategoryId = Convert.ToInt32(r["category_id"]),
                CategoryName = r["category_name"].ToString(),
                Name = r["name"].ToString(),
                BuyPrice = Convert.ToDecimal(r["buy_price"]),
                SellPrice = Convert.ToDecimal(r["sell_price"]),
                Stock = Convert.ToInt32(r["stock"]),
                MinStock = Convert.ToInt32(r["min_stock"]),
                ImagePath = r["image_path"]?.ToString() ?? string.Empty,
                IsActive = Convert.ToInt32(r["is_active"]) == 1
            };
        }
    }
}
