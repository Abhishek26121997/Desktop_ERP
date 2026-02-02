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
    public class ItemViewModel : BaseViewModel
    {
        private readonly GenericRepository<ItemMaster> _repo;

        public ObservableCollection<ItemMaster> Items { get; set; }

        private ItemMaster _selectedItem;
        public ItemMaster SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value;
                OnPropertyChanged();
            }
        }

        public ItemViewModel()
        {
            _repo = new GenericRepository<ItemMaster>(new DesktopErpContext());
            LoadItems();
            SelectedItem = new ItemMaster();
        }

        public void Save()
        {
            if (SelectedItem.ItemId == 0)
                _repo.Insert(SelectedItem);
            else
                _repo.Update(SelectedItem);

            LoadItems();  
        }

        private void LoadItems()
        {
            Items = new ObservableCollection<ItemMaster>(_repo.GetAll());
            OnPropertyChanged(nameof(Items));
        }

       
    }
}
