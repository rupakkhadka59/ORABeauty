using System.Collections.Generic;
using ORABeauty.Core.Entities;

namespace ORABeauty.Core.Interfaces
{
    public interface IProductService
    {
        IEnumerable<Product> GetAll();
        Product GetById(int id);
        Product Create(Product product);
    }

    public interface IAuthService
    {
        string Register(User user, string password);
        string Login(string email, string password);
    }
}
