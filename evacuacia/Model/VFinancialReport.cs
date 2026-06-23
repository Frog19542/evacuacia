using System;
using System.Collections.Generic;

namespace evacuacia;

public partial class VFinancialReport
{
    public int? OrderId { get; set; }

    public string? OrderNumber { get; set; }

    public DateOnly? CreatedDate { get; set; }

    public string? PaymentStatus { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? RequestNumber { get; set; }

    public string? ClientName { get; set; }

    public string? ClientPhone { get; set; }

    public string? RequestStatus { get; set; }

    public long? ServicesCount { get; set; }

    public string? ServicesList { get; set; }
}
