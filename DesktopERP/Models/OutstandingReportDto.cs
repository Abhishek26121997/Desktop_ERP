using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopERP.Models
{
    public class OutstandingReportDto
    {
        public int PartyId { get; set; }

        public string PartyName { get; set; }
        public decimal OutstandingAmount { get; set; }
    }
}
