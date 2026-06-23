using System;
using System.Collections.Generic;

namespace evacuacia
{
    public class Order
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedDate { get; set; }
        public string PaymentStatus { get; set; }
        public int RequestId { get; set; }

        public virtual EvacuationRequest EvacuationRequest { get; set; } 
        public virtual ICollection<OrderService> OrderServices { get; set; } = new List<OrderService>();
    }
}