using System;

namespace evacuacia
{
    public class ServicePriceHistory
    {
        public int Id { get; set; }
        public int ServiceId { get; set; }
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }
        public DateTime ChangeDate { get; set; }
        public string? ChangedBy { get; set; }

        public virtual Service Service { get; set; }
    }
}