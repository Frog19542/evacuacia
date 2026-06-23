using System;
using System.Collections.Generic;

namespace evacuacia;

public partial class VReasonStatistic
{
    public int? ReasonId { get; set; }

    public string? ReasonName { get; set; }

    public string? Description { get; set; }

    public long? TotalRequests { get; set; }

    public decimal? AvgDistance { get; set; }

    public decimal? MinDistance { get; set; }

    public decimal? MaxDistance { get; set; }

    public long? CompletedCount { get; set; }

    public decimal? AvgCompletionHours { get; set; }
}
