using System;
using System.Collections.Generic;
using PointOfSales.Models.Entity;
using PointOfSales.Models.Repository;

namespace PointOfSales.Controllers
{
    public class ProductController
    {
        private readonly ProductRepository _repo = new ProductRepository();

        public List<Product> GetAll(string keyword = "", int categoryId = 0, bool activeOnly = false)
        {
            return _repo.GetAll(keyword, categoryId, activeOnly);
        }

        public Product GetById(int id)
        {
            return _repo.GetById(id);
        }

        public Product GetBySku(string sku)
        {
            string cleanSku = (sku ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(cleanSku)) return null;
            return _repo.GetBySku(cleanSku);
        }

        public bool Save(Product product, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (product == null)
            {
                errorMessage = "Data produk tidak valid.";
                return false;
            }

            string sku = (product.Sku ?? string.Empty).Trim();
            string name = (product.Name ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(sku) || string.IsNullOrEmpty(name))
            {
                errorMessage = "SKU dan Nama Produk wajib diisi.";
                return false;
            }

            if (product.CategoryId <= 0)
            {
                errorMessage = "Kategori produk wajib dipilih.";
                return false;
            }

            if (product.SellPrice < product.BuyPrice)
            {
                errorMessage = "Harga jual sebaiknya tidak lebih rendah dari harga beli.";
                return false;
            }

            try
            {
                if (_repo.SkuExists(sku, product.Id))
                {
                    errorMessage = "SKU sudah digunakan oleh produk lain.";
                    return false;
                }

                product.Sku = sku;
                product.Name = name;

                if (product.Id <= 0)
                {
                    product.Id = _repo.Create(product);
                }
                else
                {
                    _repo.Update(product);
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Gagal menyimpan produk: " + ex.Message;
                return false;
            }
        }

        public bool SetActiveStatus(int productId, bool isActive, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                _repo.SetActiveStatus(productId, isActive);
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Gagal memperbarui status produk: " + ex.Message;
                return false;
            }
        }
    }
}
