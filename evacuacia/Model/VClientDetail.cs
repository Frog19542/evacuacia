using System;
using System.Collections.Generic;

namespace evacuacia;

public partial class VClientDetail
{
    public int? Id { get; set; }

    public string? FullName { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public DateTime? RegisteredDate { get; set; }

    public long? VehiclesCount { get; set; }

    public long? TotalRequests { get; set; }

    public long? TotalOrders { get; set; }

    public decimal? TotalSpent { get; set; }

    public DateTime? LastRequestDate { get; set; }
}
