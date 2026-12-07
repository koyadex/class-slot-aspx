using System;
using System.Security.Cryptography;
using System.Text;

namespace ClassSlot.BLL
{
    // Tiện ích băm và kiểm tra mật khẩu bằng SHA-256 (chuỗi hex 64 ký tự viết thường)
    public static class PasswordHelper
    {
        public static string HashPassword(string plainText)
        {
            if (plainText == null)
            {
                plainText = string.Empty;
            }

            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(plainText);
                byte[] hash = sha256.ComputeHash(bytes);
                var sb = new StringBuilder(64);
                for (int i = 0; i < hash.Length; i++)
                {
                    sb.Append(hash[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }

        public static bool VerifyPassword(string plainText, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash))
            {
                return false;
            }

            string computed = HashPassword(plainText);
            return string.Equals(computed, storedHash.Trim(), StringComparison.OrdinalIgnoreCase);
        }
    }
}
