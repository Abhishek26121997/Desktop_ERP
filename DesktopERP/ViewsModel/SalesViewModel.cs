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
    public class SalesViewModel : BaseViewModel
    {
        private readonly SalesService _service;

        public ObservableCollection<PartyMaster> Parties { get; set; }
        public ObservableCollection<ItemMaster> Items { get; set; }
        public ObservableCollection<SalesInvoiceItemMaster> InvoiceItems { get; set; }

        public SalesInvoiceMaster Invoice { get; set; }

        public SalesViewModel()
        {
            _service = new SalesService();
            using var ctx = new DesktopErpContext();

            Parties = new ObservableCollection<PartyMaster>(
                ctx.PartyMasters.Where(x => x.IsActive == true));

            Items = new ObservableCollection<ItemMaster>(ctx.ItemMasters);

            InvoiceItems = new ObservableCollection<SalesInvoiceItemMaster>();

            Invoice = new SalesInvoiceMaster
            {
                InvoiceDate = DateOnly.FromDateTime(DateTime.Now)
            };
        }



        public void AddItem(ItemMaster item, decimal qty)
        {
            if (qty <= 0) return;

            var rate = item.SaleRate;
            var gstPercent = item.Gstpercent;

            var basic = rate * qty;
            var gstAmount = basic * gstPercent / 100;
            var total = basic + gstAmount;

            InvoiceItems.Add(new SalesInvoiceItemMaster
            {
                ItemId = item.ItemId,
                Qty = qty,
                Rate = rate,
                GstPercent = gstPercent,
                GstAmount = gstAmount,
                LineTotal = total
            });

            CalculateGrandTotal();
        }

        private void CalculateGrandTotal()
        {
            GrandTotal = InvoiceItems.Sum(x => x.LineTotal ?? 0);
            Invoice.TotalAmount = GrandTotal;
        }

        private decimal _grandTotal;
        public decimal GrandTotal
        {
            get => _grandTotal;
            set
            {
                _grandTotal = value;
                OnPropertyChanged();
            }
        }

        private decimal _quantity = 1;
        public decimal Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                OnPropertyChanged();
            }
        }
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
        public void SaveInvoice()
        {
            if (SelectedParty == null)
                throw new Exception("Please select a party");

            if (!InvoiceItems.Any())
                return;

            Invoice.InvoiceNo = $"INV-{DateTime.Now:yyyyMMddHHmmss}";
            Invoice.InvoiceDate = DateOnly.FromDateTime(DateTime.Now);
            Invoice.PartyId = SelectedParty.PartyId;   // ⭐ ADD THIS
            Invoice.TotalAmount = GrandTotal;
            Invoice.IsCancelled = false;

            _service.CreateSalesInvoice(Invoice, InvoiceItems.ToList());
        }
        public void CancelSelectedInvoice(int invoiceId)
        {
            _service.CancelInvoice(invoiceId);
        }
    }
}
