using DesktopERP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopERP.Services
{
    public class ReceiptService
    {
        private readonly DesktopErpContext _context = new();

        public void SaveReceipt(int partyId, int cashBankLedgerId, decimal amount)
        {
            using var tran = _context.Database.BeginTransaction();

            // Get or create Party ledger
            var partyLedger = _context.LedgerMasters
                .First(x => x.PartyId == partyId);

            // Save Receipt
            var receipt = new ReceiptMaster
            {
                ReceiptNo = $"RCPT-{DateTime.Now:yyyyMMddHHmmss}",
                ReceiptDate = DateOnly.FromDateTime(DateTime.Now),
                PartyId = partyId,
                Amount = amount,
                LedgerId = cashBankLedgerId
            };

            _context.ReceiptMasters.Add(receipt);

            // Ledger Posting
            // Credit Party
            _context.LedgerTransactions.Add(new LedgerTransaction
            {
                TranDate = receipt.ReceiptDate,
                Debit = 0,
                Credit = amount,
                LedgerId = partyLedger.LedgerId,
                RefNo = receipt.ReceiptNo
            });

            // Debit Cash / Bank
            _context.LedgerTransactions.Add(new LedgerTransaction
            {
                TranDate = receipt.ReceiptDate,
                Debit = amount,
                Credit = 0,
                LedgerId = cashBankLedgerId,
                RefNo = receipt.ReceiptNo
            });

            _context.SaveChanges();
            tran.Commit();
        }
    }
}
