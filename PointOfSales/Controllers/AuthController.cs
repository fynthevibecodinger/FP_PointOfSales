using System;
using PointOfSales.Models.Context;
using PointOfSales.Models.Entity;
using PointOfSales.Models.Repository;

namespace PointOfSales.Controllers
{
    /// <summary>
    /// Controller autentikasi untuk proses login dan registrasi pengguna.
    /// </summary>
    public class AuthController
    {
        private readonly UserRepository _userRepo = new UserRepository();

        public bool Login(string username, string password, out User user, out string errorMessage)
        {
            user = null;
            errorMessage = string.Empty;

            string cleanUsername = (username ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(cleanUsername) || string.IsNullOrEmpty(password))
            {
                errorMessage = "Username dan password wajib diisi.";
                return false;
            }

            try
            {
                User found = _userRepo.FindByUsername(cleanUsername);
                if (found == null)
                {
                    errorMessage = "Username atau password salah.";
                    return false;
                }

                string inputHash = DbContext.HashPassword(password);
                if (!string.Equals(found.PasswordHash, inputHash, StringComparison.OrdinalIgnoreCase))
                {
                    errorMessage = "Username atau password salah.";
                    return false;
                }

                if (!found.IsActive)
                {
                    errorMessage = "Akun ini sedang dinonaktifkan. Hubungi Admin.";
                    return false;
                }

                user = found;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Gagal terhubung ke database: " + ex.Message;
                return false;
            }
        }

        public bool Register(
            string fullName,
            string username,
            string password,
            string role,
            out User createdUser,
            out string errorMessage)
        {
            createdUser = null;
            errorMessage = string.Empty;

            string cleanFullName = (fullName ?? string.Empty).Trim();
            string cleanUsername = (username ?? string.Empty).Trim();
            string cleanRole = (role ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(cleanFullName) || string.IsNullOrEmpty(cleanUsername) || string.IsNullOrEmpty(password))
            {
                errorMessage = "Semua kolom wajib diisi.";
                return false;
            }

            if (cleanUsername.Contains(" ") || cleanUsername.Length < 3)
            {
                errorMessage = "Username minimal 3 karakter dan tanpa spasi.";
                return false;
            }

            if (password.Length < 3)
            {
                errorMessage = "Password minimal 3 karakter.";
                return false;
            }

            if (cleanRole != "Admin" && cleanRole != "Kasir")
            {
                errorMessage = "Role harus Admin atau Kasir.";
                return false;
            }

            try
            {
                if (_userRepo.UsernameExists(cleanUsername))
                {
                    errorMessage = "Username sudah digunakan. Silakan pilih username lain.";
                    return false;
                }

                User newUser = new User
                {
                    Username = cleanUsername,
                    PasswordHash = DbContext.HashPassword(password),
                    FullName = cleanFullName,
                    Role = cleanRole,
                    IsActive = true
                };

                newUser.Id = _userRepo.Create(newUser);
                createdUser = newUser;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Gagal menyimpan akun ke database: " + ex.Message;
                return false;
            }
        }
    }
}
