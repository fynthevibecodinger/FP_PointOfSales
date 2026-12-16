using System;
using System.Configuration;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace PointOfSales.Models.Context
{
    /// <summary>
    /// Mengelola koneksi SQLite, inisialisasi skema tabel, migrasi ringan, dan data awal aplikasi.
    /// </summary>
    public class DbContext : IDisposable
    {
        private static bool _initialized = false;
        private static readonly object _initLock = new object();

        public SQLiteConnection Conn { get; private set; }

        public DbContext()
        {
            Conn = CreateConnection();
            Conn.Open();
        }

        public static string GetDatabasePath()
        {
            string dbFile = ConfigurationManager.AppSettings["SqliteDbFile"];
            if (string.IsNullOrWhiteSpace(dbFile))
            {
                dbFile = "kasirku.db";
            }

            if (Path.IsPathRooted(dbFile))
            {
                return dbFile;
            }

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dbFile);
        }

        public static SQLiteConnection CreateConnection()
        {
            EnsureInitialized();
            string dbPath = GetDatabasePath();
            return new SQLiteConnection(string.Format("Data Source={0};Version=3;", dbPath));
        }

        public static void EnsureInitialized()
        {
            if (_initialized) return;

            lock (_initLock)
            {
                if (_initialized) return;

                string dbPath = GetDatabasePath();
                string directory = Path.GetDirectoryName(dbPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                using (SQLiteConnection conn = new SQLiteConnection(string.Format("Data Source={0};Version=3;", dbPath)))
                {
                    conn.Open();
                    CreateTables(conn);
                    MigrateUsersTable(conn);
                    SeedDefaultUsers(conn);
                    SeedSampleCatalog(conn);
                }

                _initialized = true;
            }
        }

        private static void CreateTables(SQLiteConnection conn)
        {
            const string sql = @"
                PRAGMA foreign_keys = ON;

                CREATE TABLE IF NOT EXISTS users (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    username TEXT NOT NULL UNIQUE,
                    password_hash TEXT NOT NULL,
                    full_name TEXT NOT NULL,
                    role TEXT NOT NULL,
                    is_active INTEGER NOT NULL DEFAULT 1
                );

                CREATE TABLE IF NOT EXISTS categories (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    name TEXT NOT NULL UNIQUE,
                    description TEXT
                );

                CREATE TABLE IF NOT EXISTS products (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    sku TEXT NOT NULL UNIQUE,
                    category_id INTEGER NOT NULL,
                    name TEXT NOT NULL,
                    buy_price REAL NOT NULL DEFAULT 0,
                    sell_price REAL NOT NULL DEFAULT 0,
                    stock INTEGER NOT NULL DEFAULT 0,
                    min_stock INTEGER NOT NULL DEFAULT 5,
                    image_path TEXT,
                    is_active INTEGER NOT NULL DEFAULT 1,
                    FOREIGN KEY (category_id) REFERENCES categories(id)
                );

                CREATE TABLE IF NOT EXISTS stock_movements (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    product_id INTEGER NOT NULL,
                    movement_date TEXT NOT NULL,
                    movement_type TEXT NOT NULL,
                    qty INTEGER NOT NULL,
                    buy_price REAL NOT NULL DEFAULT 0,
                    stock_after INTEGER NOT NULL,
                    ref_invoice TEXT,
                    staff_name TEXT NOT NULL,
                    notes TEXT,
                    FOREIGN KEY (product_id) REFERENCES products(id)
                );

                CREATE TABLE IF NOT EXISTS transactions (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    invoice_no TEXT NOT NULL UNIQUE,
                    transaction_date TEXT NOT NULL,
                    user_id INTEGER NOT NULL,
                    cashier_name TEXT NOT NULL,
                    payment_method TEXT NOT NULL,
                    subtotal REAL NOT NULL DEFAULT 0,
                    discount REAL NOT NULL DEFAULT 0,
                    total_pay REAL NOT NULL DEFAULT 0,
                    cash_received REAL NOT NULL DEFAULT 0,
                    change_amount REAL NOT NULL DEFAULT 0
                );

                CREATE TABLE IF NOT EXISTS transaction_details (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    transaction_id INTEGER NOT NULL,
                    product_id INTEGER NOT NULL,
                    sku_snapshot TEXT NOT NULL,
                    product_name_snapshot TEXT NOT NULL,
                    buy_price_snapshot REAL NOT NULL DEFAULT 0,
                    sell_price_snapshot REAL NOT NULL DEFAULT 0,
                    qty INTEGER NOT NULL,
                    subtotal_item REAL NOT NULL,
                    FOREIGN KEY (transaction_id) REFERENCES transactions(id) ON DELETE CASCADE
                );";

            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private static void MigrateUsersTable(SQLiteConnection conn)
        {
            bool hasIsActive = false;
            using (SQLiteCommand cmd = new SQLiteCommand("PRAGMA table_info(users);", conn))
            using (SQLiteDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    if (string.Equals(reader["name"].ToString(), "is_active", StringComparison.OrdinalIgnoreCase))
                    {
                        hasIsActive = true;
                        break;
                    }
                }
            }

            if (!hasIsActive)
            {
                using (SQLiteCommand alterCmd = new SQLiteCommand("ALTER TABLE users ADD COLUMN is_active INTEGER NOT NULL DEFAULT 1;", conn))
                {
                    alterCmd.ExecuteNonQuery();
                }
            }
        }

        private static void SeedDefaultUsers(SQLiteConnection conn)
        {
            using (SQLiteCommand countCmd = new SQLiteCommand("SELECT COUNT(1) FROM users;", conn))
            {
                if (Convert.ToInt64(countCmd.ExecuteScalar()) > 0) return;
            }

            string defaultHash = HashPassword("123");
            const string sql = @"
                INSERT INTO users (username, password_hash, full_name, role, is_active)
                VALUES (@u, @p, @f, @r, 1);";

            InsertUser(conn, sql, "admin", defaultHash, "Administrator Toko", "Admin");
            InsertUser(conn, sql, "kasir", defaultHash, "Siti Rahma (Kasir 1)", "Kasir");
        }

        private static void InsertUser(SQLiteConnection conn, string sql, string u, string p, string f, string r)
        {
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@u", u);
                cmd.Parameters.AddWithValue("@p", p);
                cmd.Parameters.AddWithValue("@f", f);
                cmd.Parameters.AddWithValue("@r", r);
                cmd.ExecuteNonQuery();
            }
        }

        private static void SeedSampleCatalog(SQLiteConnection conn)
        {
            using (SQLiteCommand countCmd = new SQLiteCommand("SELECT COUNT(1) FROM categories;", conn))
            {
                if (Convert.ToInt64(countCmd.ExecuteScalar()) > 0) return;
            }

            using (SQLiteTransaction tx = conn.BeginTransaction())
            {
                long catMinuman = InsertCategory(conn, tx, "Minuman", "Air mineral, teh kemasan, kopi, dan minuman dingin");
                long catMakanan = InsertCategory(conn, tx, "Makanan Ringan", "Snack, biskuit, cokelat, dan roti kemasan");
                long catSembako = InsertCategory(conn, tx, "Sembako", "Beras, minyak goreng, gula pasir, dan mie instan");
                long catRumahTangga = InsertCategory(conn, tx, "Kebutuhan Rumah", "Sabun, deterjen, tisu, dan perlengkapan mandi");

                InsertProduct(conn, tx, "8991001001", catMinuman, "Aqua Botol 600ml", 2400, 3500, 48, 12);
                InsertProduct(conn, tx, "8991001002", catMinuman, "Teh Pucuk Harum 350ml", 2800, 4000, 36, 10);
                InsertProduct(conn, tx, "8991002001", catMakanan, "Chitato Sapi Panggang 68g", 8500, 11000, 18, 6);
                InsertProduct(conn, tx, "8991002002", catMakanan, "Oreo Original 123g", 7200, 9500, 8, 10);
                InsertProduct(conn, tx, "8991003001", catSembako, "Indomie Goreng Spesial", 2600, 3500, 60, 15);
                InsertProduct(conn, tx, "8991003002", catSembako, "Minyak Goreng Bimoli 1L", 16500, 19500, 5, 8);
                InsertProduct(conn, tx, "8991004001", catRumahTangga, "Sabun Lifebuoy Total 75g", 3200, 4500, 24, 8);

                tx.Commit();
            }
        }

        private static long InsertCategory(SQLiteConnection conn, SQLiteTransaction tx, string name, string desc)
        {
            const string sql = "INSERT INTO categories (name, description) VALUES (@n, @d); SELECT last_insert_rowid();";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@d", desc);
                return Convert.ToInt64(cmd.ExecuteScalar());
            }
        }

        private static void InsertProduct(
            SQLiteConnection conn,
            SQLiteTransaction tx,
            string sku,
            long categoryId,
            string name,
            decimal buyPrice,
            decimal sellPrice,
            int stock,
            int minStock)
        {
            const string sql = @"
                INSERT INTO products (sku, category_id, name, buy_price, sell_price, stock, min_stock, image_path, is_active)
                VALUES (@sku, @cat, @name, @buy, @sell, @stock, @min, '', 1);
                SELECT last_insert_rowid();";

            long productId;
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@sku", sku);
                cmd.Parameters.AddWithValue("@cat", categoryId);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@buy", buyPrice);
                cmd.Parameters.AddWithValue("@sell", sellPrice);
                cmd.Parameters.AddWithValue("@stock", stock);
                cmd.Parameters.AddWithValue("@min", minStock);
                productId = Convert.ToInt64(cmd.ExecuteScalar());
            }

            const string moveSql = @"
                INSERT INTO stock_movements (product_id, movement_date, movement_type, qty, buy_price, stock_after, ref_invoice, staff_name, notes)
                VALUES (@pid, @dt, 'Masuk', @qty, @buy, @after, '-', 'System', 'Stok awal katalog');";
            using (SQLiteCommand moveCmd = new SQLiteCommand(moveSql, conn, tx))
            {
                moveCmd.Parameters.AddWithValue("@pid", productId);
                moveCmd.Parameters.AddWithValue("@dt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                moveCmd.Parameters.AddWithValue("@qty", stock);
                moveCmd.Parameters.AddWithValue("@buy", buyPrice);
                moveCmd.Parameters.AddWithValue("@after", stock);
                moveCmd.ExecuteNonQuery();
            }
        }

        public static string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password ?? string.Empty);
                byte[] hash = sha.ComputeHash(bytes);
                StringBuilder sb = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        public void Dispose()
        {
            if (Conn != null)
            {
                Conn.Dispose();
                Conn = null;
            }
        }
    }
}
