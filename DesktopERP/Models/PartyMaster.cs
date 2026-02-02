using System;
using System.Collections.Generic;

namespace DesktopERP.Models;

public partial class PartyMaster
{
    public int PartyId { get; set; }

    public string? PartyName { get; set; }

    public string? PartyType { get; set; }

    public string? Gstin { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<LedgerMaster> LedgerMasters { get; set; } = new List<LedgerMaster>();

    public virtual ICollection<ReceiptMaster> ReceiptMasters { get; set; } = new List<ReceiptMaster>();

    public virtual ICollection<SalesInvoiceMaster> SalesInvoiceMasters { get; set; } = new List<SalesInvoiceMaster>();
}
