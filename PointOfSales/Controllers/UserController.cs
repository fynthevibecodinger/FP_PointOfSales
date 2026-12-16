using System;
using System.Collections.Generic;
using PointOfSales.Models.Context;
using PointOfSales.Models.Entity;
using PointOfSales.Models.Repository;

namespace PointOfSales.Controllers
{
    public class UserController
    {
        private readonly UserRepository _repo = new UserRepository();

        public List<User> GetAll(string keyword = "", string roleFilter = "Semua")
        {
            return _repo.GetAll(keyword, roleFilter);
        }

        public User GetById(int id)
        {
            return _repo.GetById(id);
        }

        public bool Save(User user, string plainPassword, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (user == null)
            {
                errorMessage = "Data pengguna tidak valid.";
                return false;
            }

            string username = (user.Username ?? string.Empty).Trim();
            string fullName = (user.FullName ?? string.Empty).Trim();
            string role = (user.Role ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(fullName))
            {
                errorMessage = "Username dan Nama Lengkap wajib diisi.";
                return false;
            }

            if (username.Contains(" ") || username.Length < 3)
            {
                errorMessage = "Username minimal 3 karakter dan tanpa spasi.";
                return false;
            }

            if (user.Id <= 0 && string.IsNullOrEmpty(plainPassword))
            {
                errorMessage = "Password wajib diisi untuk pengguna baru.";
                return false;
            }

            if (!string.IsNullOrEmpty(plainPassword) && plainPassword.Length < 3)
            {
                errorMessage = "Password minimal 3 karakter.";
                return false;
            }

            if (role != "Admin" && role != "Kasir")
            {
                errorMessage = "Role harus Admin atau Kasir.";
                return false;
            }

            try
            {
                if (_repo.UsernameExists(username, user.Id))
                {
                    errorMessage = "Username sudah digunakan.";
                    return false;
                }

                user.Username = username;
                user.FullName = fullName;
                user.Role = role;

                if (user.Id <= 0)
                {
                    user.PasswordHash = DbContext.HashPassword(plainPassword);
                    user.Id = _repo.Create(user);
                }
                else
                {
                    string newHash = string.IsNullOrEmpty(plainPassword) ? null : DbContext.HashPassword(plainPassword);
                    _repo.Update(user, newHash);
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Gagal menyimpan pengguna: " + ex.Message;
                return false;
            }
        }

        public bool SetActiveStatus(int userId, bool isActive, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                _repo.SetActiveStatus(userId, isActive);
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Gagal memperbarui status pengguna: " + ex.Message;
                return false;
            }
        }
    }
}
