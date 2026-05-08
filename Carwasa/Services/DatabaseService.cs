using SQLite;
using Carwasa.Models;
using System.Security.Cryptography;
using System.Text;

namespace Carwasa.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _db;

        private async Task InitAsync()
        {
            if (_db != null) return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "carwasa.db3");
            _db = new SQLiteAsyncConnection(dbPath);
            await _db.CreateTableAsync<User>();
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            await InitAsync();
            var user = await _db!.Table<User>()
                                .Where(u => u.Email == email)
                                .FirstOrDefaultAsync();
            return user != null;
        }

        public async Task<User?> LoginAsync(string email, string password)
        {
            await InitAsync();
            string hashedPassword = HashPassword(password);

            return await _db!.Table<User>()
                             .Where(u => u.Email == email && u.Password == hashedPassword)
                             .FirstOrDefaultAsync();
        }

        public async Task<int> RegisterUserAsync(User user)
        {
            await InitAsync();
            user.Password = HashPassword(user.Password);
            return await _db!.InsertAsync(user);
        }

        // FIX PARA SA CS1061: VerifyCurrentPasswordAsync
        public async Task<bool> VerifyCurrentPasswordAsync(string email, string currentPassword)
        {
            await InitAsync();
            string hashedInput = HashPassword(currentPassword);

            var user = await _db!.Table<User>()
                                 .Where(u => u.Email == email && u.Password == hashedInput)
                                 .FirstOrDefaultAsync();

            return user != null;
        }

        // FIX PARA SA CS1061: UpdatePasswordAsync
        public async Task<bool> UpdatePasswordAsync(string email, string newPassword)
        {
            await InitAsync();
            var user = await _db!.Table<User>()
                                 .Where(u => u.Email == email)
                                 .FirstOrDefaultAsync();

            if (user != null)
            {
                user.Password = HashPassword(newPassword);
                int result = await _db.UpdateAsync(user);
                return result > 0;
            }
            return false;
        }

        private static string HashPassword(string password)
        {
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = SHA256.HashData(bytes);
            return Convert.ToBase64String(hash);
        }

        public async Task<int> UpdateUserAsync(User user)
        {
            await InitAsync();
            return await _db!.UpdateAsync(user);
        }

        internal async Task<(bool success, string message)> RegisterAsync(string fullName, string username, string email, string password)
        {
            throw new NotImplementedException();
        }
    }
}