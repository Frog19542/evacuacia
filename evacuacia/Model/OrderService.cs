using System.ComponentModel.DataAnnotations.Schema;

namespace evacuacia
{
    [Table("order_services")]  
    public class OrderService
    {
        [Column("order_id")]
        public int OrderId { get; set; }

        [Column("service_id")]
        public int ServiceId { get; set; }

        [Column("quantity")]
        public decimal Quantity { get; set; }

        [Column("price_per_unit")]
        public decimal PricePerUnit { get; set; }

        [Column("total")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal Total { get; set; }

        public virtual Order Order { get; set; }
        public virtual Service Service { get; set; }
    }
}