using System;
using System.Collections.Generic;
using PointOfSales.Models.Entity;
using PointOfSales.Models.Repository;

namespace PointOfSales.Controllers
{
    public class StockMovementController
    {
        private readonly StockMovementRepository _repo = new StockMovementRepository();

        public List<StockMovement> GetAll(int productId, string movementType, DateTime fromDate, DateTime toDate)
        {
            return _repo.GetAll(productId, movementType, fromDate, toDate);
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

            if (productId <= 0)
            {
                errorMessage = "Produk wajib dipilih.";
                return false;
            }

            if (qty == 0)
            {
                errorMessage = "Qty mutasi tidak boleh 0.";
                return false;
            }

            if (movementType == "Masuk" && qty < 0)
            {
                errorMessage = "Untuk mutasi Masuk (Restock), Qty harus lebih dari 0.";
                return false;
            }

            try
            {
                return _repo.RecordMovement(productId, movementType, qty, buyPrice, staffName, notes, out errorMessage);
            }
            catch (Exception ex)
            {
                errorMessage = "Gagal mencatat mutasi stok: " + ex.Message;
                return false;
            }
        }
    }
}
