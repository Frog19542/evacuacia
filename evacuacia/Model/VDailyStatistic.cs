using System;
using System.Collections.Generic;

namespace evacuacia;

public partial class VDailyStatistic
{
    public DateOnly? Date { get; set; }

    public long? TotalRequests { get; set; }

    public long? CompletedRequests { get; set; }

    public long? CancelledRequests { get; set; }

    public decimal? AvgDistance { get; set; }

    public decimal? TotalRevenue { get; set; }

    public long? ActiveTrucks { get; set; }

    public long? UniqueClients { get; set; }
}
