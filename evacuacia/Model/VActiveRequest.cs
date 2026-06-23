using System;
using System.Collections.Generic;

namespace evacuacia;

public partial class VActiveRequest
{
    public int? Id { get; set; }

    public string? RequestNumber { get; set; }

    public DateTime? CreatedDatetime { get; set; }

    public string? ClientFullName { get; set; }

    public string? ClientPhone { get; set; }

    public string? VehicleName { get; set; }

    public string? LicensePlate { get; set; }

    public string? StatusName { get; set; }

    public string? Priority { get; set; }

    public string? PickupAddress { get; set; }

    public string? DeliveryAddress { get; set; }

    public decimal? DistanceKm { get; set; }

    public string? TowTruckModel { get; set; }

    public string? TowTruckPlate { get; set; }

    public string? DriverName { get; set; }
}
