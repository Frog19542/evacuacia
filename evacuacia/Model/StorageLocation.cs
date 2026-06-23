using System.Collections.Generic;

namespace evacuacia
{
    public class StorageLocation
    {
        public int Id { get; set; }
        public string StorageName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public decimal StoragePricePerDay { get; set; }
        public int? Capacity { get; set; }

        public virtual ICollection<TowTruck> TowTrucks { get; set; } = new List<TowTruck>();
        public virtual ICollection<EvacuationRequest> EvacuationRequests { get; set; } = new List<EvacuationRequest>();
    }
}