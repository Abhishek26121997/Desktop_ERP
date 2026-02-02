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
    public class ReceiptViewModel : BaseViewModel
    {
        private readonly ReceiptService _service;

        public ObservableCollection<PartyMaster> Parties { get; set; }
        public ObservableCollection<LedgerMaster> CashBankLedgers { get; set; }

        private PartyMaster _selectedParty;
        public PartyMaster SelectedParty
        {
            get => _selectedParty;
            set { _selectedParty = value; OnPropertyChanged(); }
        }

        private LedgerMaster _selectedLedger;
        public LedgerMaster SelectedLedger
        {
            get => _selectedLedger;
            set { _selectedLedger = value; OnPropertyChanged(); }
        }

        private decimal _amount;
        public decimal Amount
        {
            get => _amount;
            set { _amount = value; OnPropertyChanged(); }
        }

        public ReceiptViewModel()
        {
            _service = new ReceiptService();
            using var ctx = new DesktopErpContext();

            Parties = new ObservableCollection<PartyMaster>(
                ctx.PartyMasters.Where(x => x.IsActive == true));

            CashBankLedgers = new ObservableCollection<LedgerMaster>(
                ctx.LedgerMasters.Where(x => x.PartyId == null));

            Amount = 0;
        }

        public void SaveReceipt()
        {
            if (SelectedParty == null)
                throw new Exception("Select Party");

            if (SelectedLedger == null)
                throw new Exception("Select Cash / Bank");

            if (Amount <= 0)
                throw new Exception("Invalid amount");

            _service.SaveReceipt(
                SelectedParty.PartyId,
                SelectedLedger.LedgerId,
                Amount
            );

            Amount = 0;
        }
    }  
}
