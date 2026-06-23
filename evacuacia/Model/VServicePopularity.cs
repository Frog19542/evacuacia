using System;
using System.Collections.Generic;

namespace evacuacia;

public partial class VServicePopularity
{
    public int? Id { get; set; }

    public string? ServiceName { get; set; }

    public decimal? BasePrice { get; set; }

    public string? Unit { get; set; }

    public long? TimesOrdered { get; set; }

    public decimal? TotalQuantity { get; set; }

    public decimal? TotalRevenue { get; set; }

    public long? UniqueRequests { get; set; }

    public decimal? AvgQuantityPerOrder { get; set; }

    public long? RevenueRank { get; set; }
}
