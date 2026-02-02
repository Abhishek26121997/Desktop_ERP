using DesktopERP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopERP.Services
{
    public class InvoiceReportService
    {
        public SalesInvoiceMaster GetInvoice(int invoiceId)
        {
            using var ctx = new DesktopErpContext();

            return ctx.SalesInvoiceMasters
                .Where(x => x.InvoiceId == invoiceId)
                .Select(x => new SalesInvoiceMaster
                {
                    InvoiceId = x.InvoiceId,
                    InvoiceNo = x.InvoiceNo,
                    InvoiceDate = x.InvoiceDate,
                    Party = x.Party,
                    TotalAmount = x.TotalAmount,
                    SalesInvoiceItemMasters = x.SalesInvoiceItemMasters
                })
                .First();
        }
    }
}
