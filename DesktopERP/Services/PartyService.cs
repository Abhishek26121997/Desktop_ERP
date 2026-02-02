using DesktopERP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopERP.Services
{
    public class PartyService
    {
        private readonly DesktopErpContext _context;

        public PartyService()
        {
            _context = new DesktopErpContext();
        }

        public List<PartyMaster> GetAllActive()
        {
            return _context.PartyMasters
                           .Where(p => (bool)p.IsActive)
                           .ToList();
        }

        public void AddParty(PartyMaster party)
        {
            _context.PartyMasters.Add(party);
            _context.SaveChanges();
        }

        public void UpdateParty(PartyMaster party)
        {
            _context.PartyMasters.Update(party);
            _context.SaveChanges();
        }

        // NO DELETE – ERP RULE
        public void DeactivateParty(int partyId)
        {
            var party = _context.PartyMasters.Find(partyId);
            party.IsActive = false;
            _context.SaveChanges();
        }
    }
}
