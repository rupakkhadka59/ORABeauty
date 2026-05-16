using ORABeauty.Core.Entities;
using ORABeauty.Core.Interfaces;

namespace ORABeauty.Services
{
    public class AuthService : IAuthService
    {
        // Very simple placeholder implementations
        public string Register(User user, string password)
        {
            // hash omitted
            return "token";
        }

        public string Login(string email, string password)
        {
            return "token";
        }
    }
}
