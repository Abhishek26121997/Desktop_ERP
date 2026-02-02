using System;
using System.Collections.Generic;

namespace DesktopERP.Models;

public partial class ReceiptMaster
{
    public int ReceiptId { get; set; }

    public string ReceiptNo { get; set; } = null!;

    public DateOnly ReceiptDate { get; set; }

    public int PartyId { get; set; }

    public decimal Amount { get; set; }

    public int LedgerId { get; set; }

    public virtual LedgerMaster Ledger { get; set; } = null!;

    public virtual PartyMaster Party { get; set; } = null!;
}
