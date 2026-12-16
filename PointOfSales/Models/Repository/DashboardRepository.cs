using System;
using System.Data.SQLite;
using PointOfSales.Models.Context;
using PointOfSales.Models.Entity;

namespace PointOfSales.Models.Repository
{
    public class DashboardRepository
    {
        public DashboardSummary GetSummary()
        {
            DashboardSummary summary = new DashboardSummary();
            string todayPrefix = DateTime.Now.ToString("yyyy-MM-dd");

            using (DbContext ctx = new DbContext())
            {
                const string trxStatsSql = @"
                    SELECT COUNT(1) AS cnt, IFNULL(SUM(total_pay), 0) AS rev
                    FROM transactions
                    WHERE transaction_date LIKE @today || '%';";
                using (SQLiteCommand cmd = new SQLiteCommand(trxStatsSql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@today", todayPrefix);
                    using (SQLiteDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            summary.TodayTransactionCount = Convert.ToInt32(r["cnt"]);
                            summary.TodayRevenue = Convert.ToDecimal(r["rev"]);
                        }
                    }
                }

                const string prodStatsSql = @"
                    SELECT
                        SUM(CASE WHEN is_active = 1 THEN 1 ELSE 0 END) AS active_count,
                        SUM(CASE WHEN is_active = 1 AND stock <= min_stock THEN 1 ELSE 0 END) AS low_count
                    FROM products;";
                using (SQLiteCommand cmd = new SQLiteCommand(prodStatsSql, ctx.Conn))
                using (SQLiteDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        summary.TotalActiveProducts = r["active_count"] == DBNull.Value ? 0 : Convert.ToInt32(r["active_count"]);
                        summary.LowStockCount = r["low_count"] == DBNull.Value ? 0 : Convert.ToInt32(r["low_count"]);
                    }
                }

                const string recentSql = @"
                    SELECT id, invoice_no, transaction_date, user_id, cashier_name, payment_method,
                           subtotal, discount, total_pay, cash_received, change_amount
                    FROM transactions
                    ORDER BY transaction_date DESC, id DESC
                    LIMIT 10;";
                using (SQLiteCommand cmd = new SQLiteCommand(recentSql, ctx.Conn))
                using (SQLiteDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        summary.RecentTransactions.Add(TransactionRepository.MapTransaction(r));
                    }
                }

                const string lowStockSql = @"
                    SELECT id, sku, name, stock, min_stock
                    FROM products
                    WHERE is_active = 1 AND stock <= min_stock
                    ORDER BY stock ASC, name ASC;";
                using (SQLiteCommand cmd = new SQLiteCommand(lowStockSql, ctx.Conn))
                using (SQLiteDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        summary.LowStockProducts.Add(new Product
                        {
                            Id = Convert.ToInt32(r["id"]),
                            Sku = r["sku"].ToString(),
                            Name = r["name"].ToString(),
                            Stock = Convert.ToInt32(r["stock"]),
                            MinStock = Convert.ToInt32(r["min_stock"])
                        });
                    }
                }
            }

            return summary;
        }
    }
}
