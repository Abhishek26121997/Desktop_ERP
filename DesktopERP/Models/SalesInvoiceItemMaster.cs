using System;
using System.Collections.Generic;

namespace DesktopERP.Models;

public partial class SalesInvoiceItemMaster
{
    public int InvoiceItemId { get; set; }

    public int? InvoiceId { get; set; }

    public int? ItemId { get; set; }

    public decimal? Qty { get; set; }

    public decimal? Rate { get; set; }

    public decimal? GstPercent { get; set; }

    public decimal? GstAmount { get; set; }

    public decimal? LineTotal { get; set; }

    public virtual SalesInvoiceMaster? Invoice { get; set; }

    public virtual ItemMaster? Item { get; set; }
}
