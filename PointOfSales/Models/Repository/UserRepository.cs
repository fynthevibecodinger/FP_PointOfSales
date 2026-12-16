using System;
using System.Collections.Generic;
using System.Data.SQLite;
using PointOfSales.Models.Context;
using PointOfSales.Models.Entity;

namespace PointOfSales.Models.Repository
{
    /// <summary>
    /// Mengelola akses data pengguna pada tabel users.
    /// </summary>
    public class UserRepository
    {
        public List<User> GetAll(string keyword = "", string roleFilter = "Semua")
        {
            List<User> list = new List<User>();
            string kw = (keyword ?? string.Empty).Trim();
            string role = string.IsNullOrWhiteSpace(roleFilter) || roleFilter == "Semua" ? string.Empty : roleFilter;

            using (DbContext ctx = new DbContext())
            {
                const string sql = @"
                    SELECT id, username, password_hash, full_name, role, is_active
                    FROM users
                    WHERE (@kw = '' OR LOWER(username) LIKE '%' || LOWER(@kw) || '%' OR LOWER(full_name) LIKE '%' || LOWER(@kw) || '%')
                      AND (@role = '' OR role = @role)
                    ORDER BY id ASC;";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@kw", kw);
                    cmd.Parameters.AddWithValue("@role", role);

                    using (SQLiteDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(MapUser(r));
                        }
                    }
                }
            }

            return list;
        }

        public User GetById(int id)
        {
            using (DbContext ctx = new DbContext())
            {
                const string sql = "SELECT id, username, password_hash, full_name, role, is_active FROM users WHERE id = @id LIMIT 1;";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (SQLiteDataReader r = cmd.ExecuteReader())
                    {
                        return r.Read() ? MapUser(r) : null;
                    }
                }
            }
        }

        public User FindByUsername(string username)
        {
            using (DbContext ctx = new DbContext())
            {
                const string sql = @"
                    SELECT id, username, password_hash, full_name, role, is_active
                    FROM users
                    WHERE LOWER(username) = LOWER(@username)
                    LIMIT 1;";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@username", (username ?? string.Empty).Trim());
                    using (SQLiteDataReader r = cmd.ExecuteReader())
                    {
                        return r.Read() ? MapUser(r) : null;
                    }
                }
            }
        }

        public bool UsernameExists(string username, int excludeId = 0)
        {
            using (DbContext ctx = new DbContext())
            {
                const string sql = "SELECT COUNT(1) FROM users WHERE LOWER(username) = LOWER(@u) AND id <> @id;";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@u", (username ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@id", excludeId);
                    return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public int Create(User user)
        {
            using (DbContext ctx = new DbContext())
            {
                const string sql = @"
                    INSERT INTO users (username, password_hash, full_name, role, is_active)
                    VALUES (@u, @p, @f, @r, @a);
                    SELECT last_insert_rowid();";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@u", user.Username);
                    cmd.Parameters.AddWithValue("@p", user.PasswordHash);
                    cmd.Parameters.AddWithValue("@f", user.FullName);
                    cmd.Parameters.AddWithValue("@r", user.Role);
                    cmd.Parameters.AddWithValue("@a", user.IsActive ? 1 : 0);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public void Update(User user, string newPasswordHash = null)
        {
            using (DbContext ctx = new DbContext())
            {
                bool changePassword = !string.IsNullOrEmpty(newPasswordHash);
                string sql = changePassword
                    ? "UPDATE users SET username = @u, password_hash = @p, full_name = @f, role = @r, is_active = @a WHERE id = @id;"
                    : "UPDATE users SET username = @u, full_name = @f, role = @r, is_active = @a WHERE id = @id;";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@u", user.Username);
                    if (changePassword)
                    {
                        cmd.Parameters.AddWithValue("@p", newPasswordHash);
                    }
                    cmd.Parameters.AddWithValue("@f", user.FullName);
                    cmd.Parameters.AddWithValue("@r", user.Role);
                    cmd.Parameters.AddWithValue("@a", user.IsActive ? 1 : 0);
                    cmd.Parameters.AddWithValue("@id", user.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void SetActiveStatus(int userId, bool isActive)
        {
            using (DbContext ctx = new DbContext())
            {
                const string sql = "UPDATE users SET is_active = @a WHERE id = @id;";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@a", isActive ? 1 : 0);
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static User MapUser(SQLiteDataReader r)
        {
            return new User
            {
                Id = Convert.ToInt32(r["id"]),
                Username = r["username"].ToString(),
                PasswordHash = r["password_hash"].ToString(),
                FullName = r["full_name"].ToString(),
                Role = r["role"].ToString(),
                IsActive = Convert.ToInt32(r["is_active"]) == 1
            };
        }
    }
}
