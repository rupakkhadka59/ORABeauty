using Microsoft.AspNetCore.Mvc;
using ORABeauty.Core.Entities;
using ORABeauty.Core.Interfaces;

namespace ORABeauty.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;
        public ProductsController(IProductService service) { _service = service; }

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id) => Ok(_service.GetById(id));

        [HttpPost]
        public IActionResult Create(Product product) => Ok(_service.Create(product));
    }
}
