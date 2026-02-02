using System;
using System.Collections.Generic;

namespace DesktopERP.Models;

public partial class LedgerMaster
{
    public int LedgerId { get; set; }

    public string? LedgerName { get; set; }

    public string? LedgerType { get; set; }

    public int? PartyId { get; set; }

    public virtual ICollection<LedgerTransaction> LedgerTransactions { get; set; } = new List<LedgerTransaction>();

    public virtual PartyMaster? Party { get; set; }

    public virtual ICollection<ReceiptMaster> ReceiptMasters { get; set; } = new List<ReceiptMaster>();
}
