using System;
using System.Collections.Generic;

namespace DesktopERP.Models;

public partial class SalesInvoiceMaster
{
    public int InvoiceId { get; set; }

    public string? InvoiceNo { get; set; }

    public DateOnly? InvoiceDate { get; set; }

    public decimal? TotalAmount { get; set; }

    public bool? IsCancelled { get; set; }

    public int? PartyId { get; set; }

    public virtual PartyMaster? Party { get; set; }

    public virtual ICollection<SalesInvoiceItemMaster> SalesInvoiceItemMasters { get; set; } = new List<SalesInvoiceItemMaster>();
}
