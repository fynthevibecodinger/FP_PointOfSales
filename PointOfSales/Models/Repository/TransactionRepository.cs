using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using PointOfSales.Models.Context;
using PointOfSales.Models.Entity;

namespace PointOfSales.Models.Repository
{
    public class TransactionRepository
    {
        public string GenerateNextInvoiceNo()
        {
            string prefix = "INV-" + DateTime.Now.ToString("yyyyMMdd") + "-";

            using (DbContext ctx = new DbContext())
            {
                const string sql = "SELECT COUNT(1) FROM transactions WHERE invoice_no LIKE @prefix || '%';";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@prefix", prefix);
                    long countToday = Convert.ToInt64(cmd.ExecuteScalar());
                    return prefix + (countToday + 1).ToString("D4");
                }
            }
        }

        public bool SaveTransaction(Transaction trx, out string errorMessage)
        {
            errorMessage = string.Empty;

            using (DbContext ctx = new DbContext())
            using (SQLiteTransaction dbTx = ctx.Conn.BeginTransaction())
            {
                if (string.IsNullOrWhiteSpace(trx.InvoiceNo))
                {
                    trx.InvoiceNo = GenerateNextInvoiceNo();
                }

                trx.TransactionDate = DateTime.Now;
                string dtStr = trx.TransactionDate.ToString("yyyy-MM-dd HH:mm:ss");

                const string insertHeaderSql = @"
                    INSERT INTO transactions (invoice_no, transaction_date, user_id, cashier_name, payment_method, subtotal, discount, total_pay, cash_received, change_amount)
                    VALUES (@inv, @dt, @uid, @cashier, @method, @sub, @disc, @total, @cash, @change);
                    SELECT last_insert_rowid();";

                using (SQLiteCommand cmd = new SQLiteCommand(insertHeaderSql, ctx.Conn, dbTx))
                {
                    cmd.Parameters.AddWithValue("@inv", trx.InvoiceNo);
                    cmd.Parameters.AddWithValue("@dt", dtStr);
                    cmd.Parameters.AddWithValue("@uid", trx.UserId);
                    cmd.Parameters.AddWithValue("@cashier", trx.CashierName ?? "Kasir");
                    cmd.Parameters.AddWithValue("@method", trx.PaymentMethod ?? "Tunai");
                    cmd.Parameters.AddWithValue("@sub", trx.Subtotal);
                    cmd.Parameters.AddWithValue("@disc", trx.Discount);
                    cmd.Parameters.AddWithValue("@total", trx.TotalPay);
                    cmd.Parameters.AddWithValue("@cash", trx.CashReceived);
                    cmd.Parameters.AddWithValue("@change", trx.ChangeAmount);
                    trx.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }

                foreach (TransactionDetail item in trx.Details)
                {
                    int currentStock;
                    const string stockSql = "SELECT stock FROM products WHERE id = @pid LIMIT 1;";
                    using (SQLiteCommand stockCmd = new SQLiteCommand(stockSql, ctx.Conn, dbTx))
                    {
                        stockCmd.Parameters.AddWithValue("@pid", item.ProductId);
                        object val = stockCmd.ExecuteScalar();
                        if (val == null)
                        {
                            errorMessage = string.Format("Produk '{0}' tidak ditemukan.", item.ProductNameSnapshot);
                            return false;
                        }
                        currentStock = Convert.ToInt32(val);
                    }

                    if (currentStock < item.Qty)
                    {
                        errorMessage = string.Format(
                            "Stok '{0}' tidak mencukupi (tersedia {1}, diminta {2}).",
                            item.ProductNameSnapshot, currentStock, item.Qty);
                        return false;
                    }

                    int stockAfter = currentStock - item.Qty;

                    const string insertDetailSql = @"
                        INSERT INTO transaction_details (transaction_id, product_id, sku_snapshot, product_name_snapshot, buy_price_snapshot, sell_price_snapshot, qty, subtotal_item)
                        VALUES (@tid, @pid, @sku, @name, @buy, @sell, @qty, @sub);";
                    using (SQLiteCommand dCmd = new SQLiteCommand(insertDetailSql, ctx.Conn, dbTx))
                    {
                        dCmd.Parameters.AddWithValue("@tid", trx.Id);
                        dCmd.Parameters.AddWithValue("@pid", item.ProductId);
                        dCmd.Parameters.AddWithValue("@sku", item.SkuSnapshot);
                        dCmd.Parameters.AddWithValue("@name", item.ProductNameSnapshot);
                        dCmd.Parameters.AddWithValue("@buy", item.BuyPriceSnapshot);
                        dCmd.Parameters.AddWithValue("@sell", item.SellPriceSnapshot);
                        dCmd.Parameters.AddWithValue("@qty", item.Qty);
                        dCmd.Parameters.AddWithValue("@sub", item.SubtotalItem);
                        dCmd.ExecuteNonQuery();
                    }

                    const string updateStockSql = "UPDATE products SET stock = @after WHERE id = @pid;";
                    using (SQLiteCommand uCmd = new SQLiteCommand(updateStockSql, ctx.Conn, dbTx))
                    {
                        uCmd.Parameters.AddWithValue("@after", stockAfter);
                        uCmd.Parameters.AddWithValue("@pid", item.ProductId);
                        uCmd.ExecuteNonQuery();
                    }

                    const string moveSql = @"
                        INSERT INTO stock_movements (product_id, movement_date, movement_type, qty, buy_price, stock_after, ref_invoice, staff_name, notes)
                        VALUES (@pid, @dt, 'Keluar', @qty, 0, @after, @inv, @staff, 'Penjualan kasir');";
                    using (SQLiteCommand mCmd = new SQLiteCommand(moveSql, ctx.Conn, dbTx))
                    {
                        mCmd.Parameters.AddWithValue("@pid", item.ProductId);
                        mCmd.Parameters.AddWithValue("@dt", dtStr);
                        mCmd.Parameters.AddWithValue("@qty", -item.Qty);
                        mCmd.Parameters.AddWithValue("@after", stockAfter);
                        mCmd.Parameters.AddWithValue("@inv", trx.InvoiceNo);
                        mCmd.Parameters.AddWithValue("@staff", trx.CashierName ?? "Kasir");
                        mCmd.ExecuteNonQuery();
                    }
                }

                dbTx.Commit();
                return true;
            }
        }

        public List<Transaction> GetAll(DateTime fromDate, DateTime toDate, string paymentMethod, string invoiceKeyword)
        {
            List<Transaction> list = new List<Transaction>();
            string method = string.IsNullOrWhiteSpace(paymentMethod) || paymentMethod == "Semua" ? string.Empty : paymentMethod;
            string kw = (invoiceKeyword ?? string.Empty).Trim();
            string fromStr = fromDate.Date.ToString("yyyy-MM-dd 00:00:00");
            string toStr = toDate.Date.ToString("yyyy-MM-dd 23:59:59");

            using (DbContext ctx = new DbContext())
            {
                const string sql = @"
                    SELECT id, invoice_no, transaction_date, user_id, cashier_name, payment_method,
                           subtotal, discount, total_pay, cash_received, change_amount
                    FROM transactions
                    WHERE transaction_date >= @fromDate
                      AND transaction_date <= @toDate
                      AND (@method = '' OR payment_method = @method)
                      AND (@kw = '' OR LOWER(invoice_no) LIKE '%' || LOWER(@kw) || '%')
                    ORDER BY transaction_date DESC, id DESC;";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@fromDate", fromStr);
                    cmd.Parameters.AddWithValue("@toDate", toStr);
                    cmd.Parameters.AddWithValue("@method", method);
                    cmd.Parameters.AddWithValue("@kw", kw);

                    using (SQLiteDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(MapTransaction(r));
                        }
                    }
                }
            }

            return list;
        }

        public Transaction GetWithDetails(int transactionId)
        {
            Transaction trx = null;

            using (DbContext ctx = new DbContext())
            {
                const string headerSql = @"
                    SELECT id, invoice_no, transaction_date, user_id, cashier_name, payment_method,
                           subtotal, discount, total_pay, cash_received, change_amount
                    FROM transactions
                    WHERE id = @id
                    LIMIT 1;";

                using (SQLiteCommand cmd = new SQLiteCommand(headerSql, ctx.Conn))
                {
                    cmd.Parameters.AddWithValue("@id", transactionId);
                    using (SQLiteDataReader r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return null;
                        trx = MapTransaction(r);
                    }
                }

                const string detailsSql = @"
                    SELECT id, transaction_id, product_id, sku_snapshot, product_name_snapshot,
                           buy_price_snapshot, sell_price_snapshot, qty, subtotal_item
                    FROM transaction_details
                    WHERE transaction_id = @tid
                    ORDER BY id ASC;";

                using (SQLiteCommand dCmd = new SQLiteCommand(detailsSql, ctx.Conn))
                {
                    dCmd.Parameters.AddWithValue("@tid", transactionId);
                    using (SQLiteDataReader dr = dCmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            trx.Details.Add(new TransactionDetail
                            {
                                Id = Convert.ToInt32(dr["id"]),
                                TransactionId = Convert.ToInt32(dr["transaction_id"]),
                                ProductId = Convert.ToInt32(dr["product_id"]),
                                SkuSnapshot = dr["sku_snapshot"].ToString(),
                                ProductNameSnapshot = dr["product_name_snapshot"].ToString(),
                                BuyPriceSnapshot = Convert.ToDecimal(dr["buy_price_snapshot"]),
                                SellPriceSnapshot = Convert.ToDecimal(dr["sell_price_snapshot"]),
                                Qty = Convert.ToInt32(dr["qty"]),
                                SubtotalItem = Convert.ToDecimal(dr["subtotal_item"])
                            });
                        }
                    }
                }
            }

            return trx;
        }

        internal static Transaction MapTransaction(SQLiteDataReader r)
        {
            DateTime dt;
            DateTime.TryParseExact(
                r["transaction_date"].ToString(),
                "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out dt);

            return new Transaction
            {
                Id = Convert.ToInt32(r["id"]),
                InvoiceNo = r["invoice_no"].ToString(),
                TransactionDate = dt,
                UserId = Convert.ToInt32(r["user_id"]),
                CashierName = r["cashier_name"].ToString(),
                PaymentMethod = r["payment_method"].ToString(),
                Subtotal = Convert.ToDecimal(r["subtotal"]),
                Discount = Convert.ToDecimal(r["discount"]),
                TotalPay = Convert.ToDecimal(r["total_pay"]),
                CashReceived = Convert.ToDecimal(r["cash_received"]),
                ChangeAmount = Convert.ToDecimal(r["change_amount"])
            };
        }
    }
}
