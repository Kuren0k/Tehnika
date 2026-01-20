using Tehnika.Models;

namespace Tehnika.ViewModels;

public class PurchaseItemVM : BaseVM
{
    private readonly PurchaseItem _item;

    public string ItemName
    {
        get => _item.ItemName;
        set
        {
            if (value == _item.ItemName) return;
            _item.ItemName = value;
            OnPropertyChanged();
        }
    }

    public int UnitPrice
    {
        get => _item.UnitPrice;
        set
        {
            if (value == _item.UnitPrice) return;
            _item.UnitPrice = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Total));
        }
    }
    
    public int Quantity
    {
        get => _item.Quantity;
        set
        {
            if (value == _item.Quantity) return;
            _item.Quantity = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Total));
        }
    }
    
    public int DiscountPercent
    {
        get => _item.DiscountPercent;
        set
        {
            if (value == _item.DiscountPercent) return;
            _item.DiscountPercent = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Total));
        }
    }
    
    public double Total
    {
        get => _item.Total;
    }

    public PurchaseItemVM(PurchaseItem item)
    {
        _item = item;
    }
}