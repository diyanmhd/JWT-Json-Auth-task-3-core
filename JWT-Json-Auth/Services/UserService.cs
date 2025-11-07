using JWT_Json_Auth.Models;
using System.Collections.Concurrent;
using BCrypt.Net;

namespace JWT_Json_Auth.Services
{
    public class UserServiceL : IUserService
    {
        private readonly ConcurrentDictionary<string, User> _users = new();

        public UserServiceL()
        {
            var adminHash = BCrypt.Net.BCrypt.HashPassword("Admin123!");
            _users["admin"] = new User
            {
                Username = "admin",
                PasswordHash = adminHash,
                Role = "Admin"
            };
        }

        public bool Register(string username, string password, string role)
        {
            var normalized = username.Trim().ToLowerInvariant();
            if (_users.ContainsKey(normalized)) return false;

            var hashed = BCrypt.Net.BCrypt.HashPassword(password);
            var user = new User
            {
                Username = normalized,
                PasswordHash = hashed,
                Role = string.IsNullOrWhiteSpace(role) ? "User" : role
            };

            return _users.TryAdd(normalized, user);
        }

        public User? ValidateCredentials(string username, string password)
        {
            var normalized = username.Trim().ToLowerInvariant();
            if (!_users.TryGetValue(normalized, out var user)) return null;

            return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash) ? user : null;
        }

        public User? GetByUsername(string username)
        {
            _users.TryGetValue(username.Trim().ToLowerInvariant(), out var user);
            return user;
        }
    }
}
