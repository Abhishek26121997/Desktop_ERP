using DesktopERP.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DesktopERP.Services
{
    public class SalesService
    {
        private readonly DesktopErpContext _context;

        public SalesService()
        {
            _context = new DesktopErpContext();
        }

        //create invoice
        public void CreateSalesInvoice(
            SalesInvoiceMaster invoice,
            List<SalesInvoiceItemMaster> items)
        {
            using var dbTran = _context.Database.BeginTransaction();

            try
            {
                
                _context.SalesInvoiceMasters.Add(invoice);
                _context.SaveChanges();

                
                foreach (var item in items)
                {
                    item.InvoiceId = invoice.InvoiceId;
                    _context.SalesInvoiceItemMasters.Add(item);

                    var stockItem = _context.ItemMasters.Find(item.ItemId);
                    if (stockItem == null)
                        throw new Exception("Item not found");

                    if (stockItem.StockQty < item.Qty)
                        throw new Exception($"Insufficient stock for item {stockItem.ItemName}");

                    stockItem.StockQty -= item.Qty;
                }

                _context.SaveChanges();

               
                var ledger = _context.LedgerMasters
                    .FirstOrDefault(x => x.PartyId == invoice.PartyId);

                if (ledger == null)
                {
                    var party = _context.PartyMasters.Find(invoice.PartyId);
                    if (party == null)
                        throw new Exception("Party not found");

                    ledger = new LedgerMaster
                    {
                        LedgerName = party.PartyName,
                        PartyId = party.PartyId
                    };

                    _context.LedgerMasters.Add(ledger);
                    _context.SaveChanges(); 
                }

                
                _context.LedgerTransactions.Add(new LedgerTransaction
                {
                    TranDate = DateOnly.FromDateTime(DateTime.Now),
                    RefNo = invoice.InvoiceNo,
                    Debit = invoice.TotalAmount,
                    Credit = 0,
                    LedgerId = ledger.LedgerId
                });

                _context.SaveChanges();
                dbTran.Commit();
            }
            catch
            {
                dbTran.Rollback();
                throw;
            }
        }

        // cancel invoice 
     
        public void CancelInvoice(int invoiceId)
        {
            using var tran = _context.Database.BeginTransaction();

            try
            {
                var invoice = _context.SalesInvoiceMasters
                    .FirstOrDefault(x => x.InvoiceId == invoiceId);

                if (invoice == null)
                    throw new Exception("Invoice not found");

                if (invoice.IsCancelled == true)
                    throw new Exception("Invoice already cancelled");

                
                invoice.IsCancelled = true;

               
                var items = _context.SalesInvoiceItemMasters
                    .Where(x => x.InvoiceId == invoiceId)
                    .ToList();

                foreach (var item in items)
                {
                    var stockItem = _context.ItemMasters.Find(item.ItemId);
                    if (stockItem != null)
                        stockItem.StockQty += item.Qty;
                }

            
                var ledger = _context.LedgerMasters
                    .FirstOrDefault(x => x.PartyId == invoice.PartyId);

                if (ledger == null)
                    throw new Exception("Ledger not found for party");

              
                _context.LedgerTransactions.Add(new LedgerTransaction
                {
                    TranDate = DateOnly.FromDateTime(DateTime.Now),
                    RefNo = invoice.InvoiceNo + "-CANCEL",
                    Debit = 0,
                    Credit = invoice.TotalAmount,
                    LedgerId = ledger.LedgerId
                });

                _context.SaveChanges();
                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
    }
}