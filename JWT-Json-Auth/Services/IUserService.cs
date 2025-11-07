using JWT_Json_Auth.Models;

namespace JWT_Json_Auth.Services
{
    public interface IUserService
    {
        bool Register(string username, string password, string role);
        User? ValidateCredentials(string username, string password);
        User? GetByUsername(string username);
    }
}
