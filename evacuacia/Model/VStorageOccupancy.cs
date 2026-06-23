using System;
using System.Collections.Generic;

namespace evacuacia;

public partial class VStorageOccupancy
{
    public int? Id { get; set; }

    public string? StorageName { get; set; }

    public string? Address { get; set; }

    public string? Phone { get; set; }

    public int? Capacity { get; set; }

    public decimal? StoragePricePerDay { get; set; }

    public long? CurrentVehiclesCount { get; set; }

    public decimal? OccupancyPercentage { get; set; }

    public string? VehiclesPlates { get; set; }
}
