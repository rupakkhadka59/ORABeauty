using System.Collections.Generic;
using System.Linq;
using ORABeauty.Core.Entities;
using ORABeauty.Core.Interfaces;
using ORABeauty.Infrastructure.Data;

namespace ORABeauty.Infrastructure.Repositories
{
    public class UserRepository : IRepository<User>
    {
        private readonly AppDbContext _db;
        public UserRepository(AppDbContext db) { _db = db; }
        public IEnumerable<User> GetAll() => _db.Users.ToList();
        public User GetById(int id) => _db.Users.Find(id);
        public User Add(User entity)
        {
            _db.Users.Add(entity);
            _db.SaveChanges();
            return entity;
        }
    }
}
