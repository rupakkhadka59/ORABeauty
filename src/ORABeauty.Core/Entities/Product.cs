using System.Diagnostics.Eventing.Reader;

namespace ORABeauty.Core.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Descrption { get; set; } = string.Empty;
        public decimal  price{ get; set; }
        public object Price { get; internal set; }
        public int StockQuantity{ get; set; }
        public string? ImageUrl{ get; set; }
        public bool IsActive { get; set; } = true;


        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}
