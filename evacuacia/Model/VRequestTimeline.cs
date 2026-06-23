using System;
using System.Collections.Generic;

namespace evacuacia;

public partial class VRequestTimeline
{
    public int? RequestId { get; set; }

    public string? RequestNumber { get; set; }

    public string? OldStatus { get; set; }

    public string? NewStatus { get; set; }

    public DateTime? ChangeDatetime { get; set; }

    public string? ChangedBy { get; set; }

    public string? Notes { get; set; }

    public decimal? HoursInPreviousStatus { get; set; }
}
