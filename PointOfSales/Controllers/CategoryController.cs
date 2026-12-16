using System;
using System.Collections.Generic;
using PointOfSales.Models.Entity;
using PointOfSales.Models.Repository;

namespace PointOfSales.Controllers
{
    public class CategoryController
    {
        private readonly CategoryRepository _repo = new CategoryRepository();

        public List<Category> GetAll(string keyword = "")
        {
            return _repo.GetAll(keyword);
        }

        public bool Save(Category category, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (category == null)
            {
                errorMessage = "Data kategori tidak valid.";
                return false;
            }

            string name = (category.Name ?? string.Empty).Trim();
            string desc = (category.Description ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(name))
            {
                errorMessage = "Nama kategori wajib diisi.";
                return false;
            }

            try
            {
                if (_repo.NameExists(name, category.Id))
                {
                    errorMessage = "Nama kategori sudah ada.";
                    return false;
                }

                category.Name = name;
                category.Description = desc;

                if (category.Id <= 0)
                {
                    category.Id = _repo.Create(category);
                }
                else
                {
                    _repo.Update(category);
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Gagal menyimpan kategori: " + ex.Message;
                return false;
            }
        }

        public bool Delete(int categoryId, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                if (_repo.HasProducts(categoryId))
                {
                    errorMessage = "Kategori tidak dapat dihapus karena masih digunakan oleh produk.";
                    return false;
                }

                _repo.Delete(categoryId);
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Gagal menghapus kategori: " + ex.Message;
                return false;
            }
        }
    }
}
