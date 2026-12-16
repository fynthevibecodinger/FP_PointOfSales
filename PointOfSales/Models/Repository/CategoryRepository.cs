using System;
using System.Collections.Generic;
using System.Data.SQLite;
using PointOfSales.Models.Context;
using PointOfSales.Models.Entity;

namespace PointOfSales.Models.Repository
{
    public class CategoryRepository
    {
        public List<Category> GetAll(string keyword = "")
        {
            List<Category> list = new List<Category>();
            string kw = (keyword ?? string.Empty).Trim();

            using (DbContext ctx = new DbContext())
            {
                const string sql = @"
                    SELECT id, name, description
                    FROM categories
                    WHERE (@kw = '' OR LOWER(name) LIKE '%' || LOWER(@kw) || '%' OR LOWER(IFNULL(description, '')) LIKE '%' || LOWER(@kw) || '%')
                    ORDER BY name ASC;";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@kw", kw);
                    using (SQLiteDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new Category
                            {
                                Id = Convert.ToInt32(r["id"]),
                                Name = r["name"].ToString(),
                                Description = r["description"]?.ToString() ?? string.Empty
                            });
                        }
                    }
                }
            }

            return list;
        }

        public bool NameExists(string name, int excludeId = 0)
        {
            using (DbContext ctx = new DbContext())
            {
                const string sql = "SELECT COUNT(1) FROM categories WHERE LOWER(name) = LOWER(@name) AND id <> @id;";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@id", excludeId);
                    return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public int Create(Category category)
        {
            using (DbContext ctx = new DbContext())
            {
                const string sql = "INSERT INTO categories (name, description) VALUES (@name, @desc); SELECT last_insert_rowid();";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@name", category.Name);
                    cmd.Parameters.AddWithValue("@desc", category.Description ?? string.Empty);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public void Update(Category category)
        {
            using (DbContext ctx = new DbContext())
            {
                const string sql = "UPDATE categories SET name = @name, description = @desc WHERE id = @id;";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@name", category.Name);
                    cmd.Parameters.AddWithValue("@desc", category.Description ?? string.Empty);
                    cmd.Parameters.AddWithValue("@id", category.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool HasProducts(int categoryId)
        {
            using (DbContext ctx = new DbContext())
            {
                const string sql = "SELECT COUNT(1) FROM products WHERE category_id = @id;";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@id", categoryId);
                    return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public void Delete(int categoryId)
        {
            using (DbContext ctx = new DbContext())
            {
                const string sql = "DELETE FROM categories WHERE id = @id;";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@id", categoryId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
