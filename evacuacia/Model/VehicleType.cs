using System.Collections.Generic;

namespace evacuacia
{
    public class VehicleType
    {
        public int Id { get; set; }
        public string TypeName { get; set; }
        public string? Description { get; set; }

        public virtual ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    }
}