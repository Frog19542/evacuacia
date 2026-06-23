namespace evacuacia
{
    public class Driver
    {
        public int Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string DriverLicense { get; set; }
        public string Phone { get; set; }
        public int TowTruckId { get; set; }
        public virtual TowTruck TowTruck { get; set; }

        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
    }
}