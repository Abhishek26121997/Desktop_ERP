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
    public class CompanyViewModel : BaseViewModel
    {
        private readonly GenericRepository<CompanyMaster> _repo;

        public ObservableCollection<CompanyMaster> Companies { get; set; }

        private CompanyMaster _selectedCompany;
        public CompanyMaster SelectedCompany
        {
            get => _selectedCompany;
            set
            {
                _selectedCompany = value;
                OnPropertyChanged();
            }
        }

        public CompanyViewModel()
        {
            _repo = new GenericRepository<CompanyMaster>(new DesktopErpContext());
            LoadCompanies();
            SelectedCompany = new CompanyMaster { IsActive = true };
        }

        public void Save()
        {
            if (SelectedCompany.CompanyId == 0)
                _repo.Insert(SelectedCompany);
            else
                _repo.Update(SelectedCompany);

            Reset();
        }

        public void Deactivate()
        {
            SelectedCompany.IsActive = false;
            _repo.Update(SelectedCompany);
            Reset();
        }

        private void LoadCompanies()
        {
            Companies = new ObservableCollection<CompanyMaster>(
                _repo.GetAll()  
            );
            OnPropertyChanged(nameof(Companies));
        }

        private void Reset()
        {
            LoadCompanies();
            SelectedCompany = new CompanyMaster { IsActive = true };
            OnPropertyChanged(nameof(SelectedCompany));
        }
    }
}
