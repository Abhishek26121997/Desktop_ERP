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
    public class BranchViewModel : BaseViewModel
    {
        private readonly GenericRepository<BranchMaster> _branchRepo;
        private readonly GenericRepository<CompanyMaster> _companyRepo;

        public ObservableCollection<BranchMaster> Branches { get; set; }
        public ObservableCollection<CompanyMaster> Companies { get; set; }

        private BranchMaster _selectedBranch;
        public BranchMaster SelectedBranch
        {
            get => _selectedBranch;
            set
            {
                _selectedBranch = value;
                OnPropertyChanged();
            }
        }

        public BranchViewModel()
        {
            var context = new DesktopErpContext();

            _branchRepo = new GenericRepository<BranchMaster>(context);
            _companyRepo = new GenericRepository<CompanyMaster>(context);

            LoadCompanies();
            LoadBranches();

            SelectedBranch = new BranchMaster();
        }

        public void Save()
        {
            if (SelectedBranch.BranchId == 0)
                _branchRepo.Insert(SelectedBranch);
            else
                _branchRepo.Update(SelectedBranch);

            Reset();
        }

        private void LoadBranches()
        {
            Branches = new ObservableCollection<BranchMaster>(
                _branchRepo.GetAll()
            );
            OnPropertyChanged(nameof(Branches));
        }

        private void LoadCompanies()
        {
            Companies = new ObservableCollection<CompanyMaster>(
                _companyRepo.GetAll().Where(x => x.IsActive == true)
            );
            OnPropertyChanged(nameof(Companies));
        }

        private void Reset()
        {
            LoadBranches();
            SelectedBranch = new BranchMaster();
            OnPropertyChanged(nameof(SelectedBranch));
        }
    }
}
