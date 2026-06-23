using System;
using System.Collections.Generic;

namespace evacuacia;

public partial class VTowTruckStat
{
    public int? Id { get; set; }

    public string? Model { get; set; }

    public string? LicensePlate { get; set; }

    public string? Status { get; set; }

    public int? CapacityKg { get; set; }

    public string? CurrentLocation { get; set; }

    public string? DriverName { get; set; }

    public string? DriverPhone { get; set; }

    public long? TotalMissions { get; set; }

    public long? CompletedMissions { get; set; }

    public decimal? AvgDistanceKm { get; set; }
}
