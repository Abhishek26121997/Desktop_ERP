using DesktopERP.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopERP.Services
{
    public class ReportService
    {
        private readonly DesktopErpContext _context = new();

        public List<OutstandingReportDto> OutstandingByParty()
        {
            return _context.LedgerTransactions
                .Where(x => x.Ledger.PartyId != null)  
                .GroupBy(x => new
                {
                    x.Ledger.PartyId,
                    x.Ledger.Party.PartyName
                })
                .Select(g => new OutstandingReportDto
                {
                    PartyId = g.Key.PartyId.Value,
                    PartyName = g.Key.PartyName,

                   
                    OutstandingAmount =
                        g.Sum(x => (x.Debit ?? 0m) - (x.Credit ?? 0m))
                })
                .Where(x => x.OutstandingAmount != 0)
                .ToList();
        }
    }
}