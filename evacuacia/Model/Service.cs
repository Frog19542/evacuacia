using System.Collections.Generic;

namespace evacuacia
{
    public class Service
    {
        public int Id { get; set; }
        public string ServiceName { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string Unit { get; set; } 
        public virtual ICollection<OrderService> OrderServices { get; set; } = new List<OrderService>();    
    }
}