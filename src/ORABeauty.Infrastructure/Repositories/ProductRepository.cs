using System.Collections.Generic;
using System.Linq;
using ORABeauty.Core.Entities;
using ORABeauty.Core.Interfaces;
using ORABeauty.Infrastructure.Data;

namespace ORABeauty.Infrastructure.Repositories
{
    public class ProductRepository : IRepository<Product>
    {
        private readonly AppDbContext _db;
        public ProductRepository(AppDbContext db) { _db = db; }
        public IEnumerable<Product> GetAll() => _db.Products.ToList();
        public Product GetById(int id) => _db.Products.Find(id);
        public Product Add(Product entity)
        {
            _db.Products.Add(entity);
            _db.SaveChanges();
            return entity;
        }
    }
}
