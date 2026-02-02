using System;
using System.Collections.Generic;

namespace DesktopERP.Models;

public partial class ItemMaster
{
    public int ItemId { get; set; }

    public string? ItemName { get; set; }

    public string? Hsncode { get; set; }

    public decimal? Gstpercent { get; set; }

    public decimal? SaleRate { get; set; }

    public decimal? StockQty { get; set; }

    public virtual ICollection<SalesInvoiceItemMaster> SalesInvoiceItemMasters { get; set; } = new List<SalesInvoiceItemMaster>();
}
