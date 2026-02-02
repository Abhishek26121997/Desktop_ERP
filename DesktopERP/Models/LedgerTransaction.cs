using System;
using System.Collections.Generic;

namespace DesktopERP.Models;

public partial class LedgerTransaction
{
    public int TranId { get; set; }

    public DateOnly? TranDate { get; set; }

    public string? RefNo { get; set; }

    public decimal? Debit { get; set; }

    public decimal? Credit { get; set; }

    public int LedgerId { get; set; }

    public virtual LedgerMaster Ledger { get; set; } = null!;
}
