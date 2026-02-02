using DesktopERP.Models;
using DesktopERP.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopERP.ViewsModel
{
    public class ReportViewModel : BaseViewModel
    {
        private readonly ReportService _service = new();

        public ObservableCollection<OutstandingReportDto> Outstanding { get; set; }

        public ReportViewModel()
        {
            Outstanding = new ObservableCollection<OutstandingReportDto>(
                _service.OutstandingByParty()
            );
        }
    }
}
