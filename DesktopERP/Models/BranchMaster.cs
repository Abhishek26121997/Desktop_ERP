using System;
using System.Collections.Generic;

namespace DesktopERP.Models;

public partial class BranchMaster
{
    public int BranchId { get; set; }

    public string BranchName { get; set; } = null!;

    public int CompanyId { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;
}
