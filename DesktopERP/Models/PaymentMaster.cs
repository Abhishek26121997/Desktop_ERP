using System;
using System.Collections.Generic;

namespace DesktopERP.Models;

public partial class PaymentMaster
{
    public int PaymentId { get; set; }

    public int? PartyId { get; set; }

    public decimal? Amount { get; set; }

    public DateOnly? PayDate { get; set; }

    public string? RefNo { get; set; }
}
