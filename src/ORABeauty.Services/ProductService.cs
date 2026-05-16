using System.Collections.Generic;
using ORABeauty.Core.Entities;
using ORABeauty.Core.Interfaces;

namespace ORABeauty.Services
{
    public class ProductService : IProductService
    {
        private readonly IRepository<Product> _repo;
        public ProductService(IRepository<Product> repo) { _repo = repo; }
        public IEnumerable<Product> GetAll() => _repo.GetAll();
        public Product GetById(int id) => _repo.GetById(id);
        public Product Create(Product product) => _repo.Add(product);
    }
}
