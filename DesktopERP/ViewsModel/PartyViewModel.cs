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
    public class PartyViewModel : BaseViewModel
    {
        private readonly GenericRepository<PartyMaster> _repo;

        public ObservableCollection<PartyMaster> Parties { get; set; }

        private PartyMaster _selectedParty;
        public PartyMaster SelectedParty
        {
            get => _selectedParty;
            set
            {
                _selectedParty = value;
                OnPropertyChanged();
            }
        }

        public PartyViewModel()
        {
            _repo = new GenericRepository<PartyMaster>(new DesktopErpContext());
            LoadParties();
            SelectedParty = new PartyMaster { IsActive = true };
        }

        public void Save()
        {
            if (SelectedParty.PartyId == 0)
                _repo.Insert(SelectedParty);
            else
                _repo.Update(SelectedParty);

            Reset();
        }

        public void Deactivate()
        {
            SelectedParty.IsActive = false;
            _repo.Update(SelectedParty);
            Reset();
        }

        private void LoadParties()
        {
            Parties = new ObservableCollection<PartyMaster>(
                _repo.GetAll().Where(x => x.IsActive == true)
            );
            OnPropertyChanged(nameof(Parties));
        }

        private void Reset()
        {
            LoadParties();
            SelectedParty = new PartyMaster { IsActive = true };
            OnPropertyChanged(nameof(SelectedParty));
        }
    }
}
