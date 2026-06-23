using System;
using System.Collections.Generic;

namespace evacuacia;

public partial class VDriverPerformance
{
    public int? Id { get; set; }

    public string? FullName { get; set; }

    public string? DriverLicense { get; set; }

    public string? Phone { get; set; }

    public string? TowTruckModel { get; set; }

    public string? TowTruckPlate { get; set; }

    public long? TotalMissions { get; set; }

    public long? CompletedMissions { get; set; }

    public decimal? AvgMissionDistance { get; set; }

    public decimal? TotalDistance { get; set; }

    public long? WorkingDays { get; set; }

    public decimal? AvgMissionsPerDay { get; set; }
}
