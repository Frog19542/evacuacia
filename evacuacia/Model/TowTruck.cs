using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace evacuacia
{
    public class TowTruck
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public int CapacityKg { get; set; }
        public string PlatformType { get; set; }
        public string LicensePlate { get; set; }
        public string Status { get; set; }
        public int StorageLocationId { get; set; }

        public virtual StorageLocation StorageLocation { get; set; }
        public virtual Driver? Driver { get; set; }
        public virtual ICollection<EvacuationRequest> EvacuationRequests { get; set; } = new List<EvacuationRequest>();

        public string DisplayName => $"{Model} ({LicensePlate}) - {Status}";

        [NotMapped]
        public string StatusColor
        {
            get
            {
                switch (Status)
                {
                    case "AVAILABLE": return "#27AE60";
                    case "ON_MISSION": return "#F39C12";
                    case "MAINTENANCE": return "#E74C3C";
                    default: return "#95A5A6";
                }
            }
        }
    }
}