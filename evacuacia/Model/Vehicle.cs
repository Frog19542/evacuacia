using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace evacuacia
{
    public class Vehicle
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string? Vin { get; set; }
        public string LicensePlate { get; set; }
        public string? Color { get; set; }
        public int VehicleTypeId { get; set; }
        public int ClientId { get; set; }

        public virtual VehicleType VehicleType { get; set; }
        public virtual Client Client { get; set; }
        public virtual ICollection<EvacuationRequest> EvacuationRequests { get; set; } = new List<EvacuationRequest>();

        [NotMapped]
        public string FullName => $"{Brand} {Model} ({LicensePlate})";
    }
}