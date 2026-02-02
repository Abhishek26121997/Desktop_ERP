using System;
using System.Collections.Generic;

namespace DesktopERP.Models;

public partial class CompanyMaster
{
    public int CompanyId { get; set; }

    public string? CompanyName { get; set; }

    public string? Gstin { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<BranchMaster> BranchMasters { get; set; } = new List<BranchMaster>();
}
