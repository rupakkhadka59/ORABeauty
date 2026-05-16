using ORABeauty.Core.Enums;
using System.Collections.Generic;

namespace ORABeauty.Core.Entities
{
    public class Order : BaseEntity
    {
        public int UserId{ get; set; }

        public User User { get; set; } = null!;

        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public decimal  TotalAmount{ get; set; }

        public string ShippingAddress { get; set; } = string.Empty;

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
