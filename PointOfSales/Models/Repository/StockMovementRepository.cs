using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using PointOfSales.Models.Context;
using PointOfSales.Models.Entity;

namespace PointOfSales.Models.Repository
{
    public class StockMovementRepository
    {
        public List<StockMovement> GetAll(int productId, string movementType, DateTime fromDate, DateTime toDate)
        {
            List<StockMovement> list = new List<StockMovement>();
            string typeFilter = string.IsNullOrWhiteSpace(movementType) || movementType == "Semua" ? string.Empty : movementType;
            string fromStr = fromDate.Date.ToString("yyyy-MM-dd 00:00:00");
            string toStr = toDate.Date.ToString("yyyy-MM-dd 23:59:59");

            using (DbContext ctx = new DbContext())
            {
                const string sql = @"
                    SELECT sm.id, sm.product_id, p.name AS product_name, sm.movement_date, sm.movement_type,
                           sm.qty, sm.buy_price, sm.stock_after, sm.ref_invoice, sm.staff_name, sm.notes
                    FROM stock_movements sm
                    INNER JOIN products p ON p.id = sm.product_id
                    WHERE (@pid = 0 OR sm.product_id = @pid)
                      AND (@type = '' OR sm.movement_type = @type)
                      AND sm.movement_date >= @fromDate
                      AND sm.movement_date <= @toDate
                    ORDER BY sm.movement_date DESC, sm.id DESC;";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@pid", productId);
                    cmd.Parameters.AddWithValue("@type", typeFilter);
                    cmd.Parameters.AddWithValue("@fromDate", fromStr);
                    cmd.Parameters.AddWithValue("@toDate", toStr);

                    using (SQLiteDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            DateTime dt;
                            DateTime.TryParseExact(
                                r["movement_date"].ToString(),
                                "yyyy-MM-dd HH:mm:ss",
                                CultureInfo.InvariantCulture,
                                DateTimeStyles.None,
                                out dt);

                            list.Add(new StockMovement
                            {
                                Id = Convert.ToInt32(r["id"]),
                                ProductId = Convert.ToInt32(r["product_id"]),
                                ProductName = r["product_name"].ToString(),
                                MovementDate = dt,
                                MovementType = r["movement_type"].ToString(),
                                Qty = Convert.ToInt32(r["qty"]),
                                BuyPrice = Convert.ToDecimal(r["buy_price"]),
                                StockAfter = Convert.ToInt32(r["stock_after"]),
                                RefInvoice = r["ref_invoice"]?.ToString() ?? "-",
                                StaffName = r["staff_name"].ToString(),
                                Notes = r["notes"]?.ToString() ?? string.Empty
                            });
                        }
                    }
                }
            }

            return list;
        }

        public bool RecordMovement(
            int productId,
            string movementType,
            int qty,
            decimal buyPrice,
            string staffName,
            string notes,
            out string errorMessage)
        {
            errorMessage = string.Empty;

            using (DbContext ctx = new DbContext())
            using (SQLiteTransaction tx = ctx.Conn.BeginTransaction())
            {
                int currentStock;
                decimal existingBuyPrice;

                const string readSql = "SELECT stock, buy_price FROM products WHERE id = @id LIMIT 1;";
                using (SQLiteCommand readCmd = new SQLiteCommand(readSql, ctx.Conn, tx))
                {
                    readCmd.Parameters.AddWithValue("@id", productId);
                    using (SQLiteDataReader r = readCmd.ExecuteReader())
                    {
                        if (!r.Read())
                        {
                            errorMessage = "Produk tidak ditemukan.";
                            return false;
                        }
                        currentStock = Convert.ToInt32(r["stock"]);
                        existingBuyPrice = Convert.ToDecimal(r["buy_price"]);
                    }
                }

                int stockAfter = currentStock + qty;
                if (stockAfter < 0)
                {
                    errorMessage = "Stok sesudah mutasi tidak boleh negatif.";
                    return false;
                }

                decimal effectiveBuyPrice = movementType == "Masuk" && buyPrice > 0 ? buyPrice : existingBuyPrice;

                const string updateProdSql = @"
                    UPDATE products
                    SET stock = @stockAfter,
                        buy_price = @buyPrice
                    WHERE id = @id;";
                using (SQLiteCommand upCmd = new SQLiteCommand(updateProdSql, ctx.Conn, tx))
                {
                    upCmd.Parameters.AddWithValue("@stockAfter", stockAfter);
                    upCmd.Parameters.AddWithValue("@buyPrice", effectiveBuyPrice);
                    upCmd.Parameters.AddWithValue("@id", productId);
                    upCmd.ExecuteNonQuery();
                }

                const string insertMoveSql = @"
                    INSERT INTO stock_movements (product_id, movement_date, movement_type, qty, buy_price, stock_after, ref_invoice, staff_name, notes)
                    VALUES (@pid, @dt, @type, @qty, @buy, @after, '-', @staff, @notes);";
                using (SQLiteCommand moveCmd = new SQLiteCommand(insertMoveSql, ctx.Conn, tx))
                {
                    moveCmd.Parameters.AddWithValue("@pid", productId);
                    moveCmd.Parameters.AddWithValue("@dt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    moveCmd.Parameters.AddWithValue("@type", movementType);
                    moveCmd.Parameters.AddWithValue("@qty", qty);
                    moveCmd.Parameters.AddWithValue("@buy", movementType == "Masuk" ? effectiveBuyPrice : 0);
                    moveCmd.Parameters.AddWithValue("@after", stockAfter);
                    moveCmd.Parameters.AddWithValue("@staff", string.IsNullOrWhiteSpace(staffName) ? "Admin" : staffName);
                    moveCmd.Parameters.AddWithValue("@notes", (notes ?? string.Empty).Trim());
                    moveCmd.ExecuteNonQuery();
                }

                tx.Commit();
                return true;
            }
        }
    }
}
