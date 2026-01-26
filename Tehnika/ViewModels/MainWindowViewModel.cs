using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using Tehnika.Models;

namespace Tehnika.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private PurchaseItemVM _selectedPurchaseItem;
    public ObservableCollection<PurchaseItemVM>  Purchases { get; set; }

    public ObservableCollection<PurchaseItemVM> PurchaseItems { get; set; } = new();
    public double GrandTotal => Purchases.Sum(x => x.Total);
    public PurchaseItemVM SelectedPurchaseItem
    {
        get => _selectedPurchaseItem;
        set
        {
            if (Equals(value, _selectedPurchaseItem)) return;
            _selectedPurchaseItem = value;
            OnPropertyChanged();
        }
    }

    public MainWindowViewModel()
    {
        LoadFromFile();
    }

    public void LoadFromFile()
    {
        if (File.Exists("purchases.json"))
        {
            using var booksFile = File.OpenRead("purchases.json");
            Purchases =new ObservableCollection<PurchaseItemVM>(JsonSerializer.Deserialize<ObservableCollection<PurchaseItem>>(booksFile).Select(s=>new PurchaseItemVM(s)));
        }
        else
        {
            Purchases = new ObservableCollection<PurchaseItemVM>();
        }
    }

    public void SaveToFile()
    {
        using (var fs = File.Create("purchases.json"))
        {
            JsonSerializer.Serialize(fs, Purchases);
        }
    }

    public void DeleteToFile()
    {
        if (SelectedPurchaseItem != null)
        {
            Purchases.Remove(SelectedPurchaseItem);
            OnPropertyChanged(nameof(GrandTotal));
            SaveToFile();
        }
    }

    public void AddItem()
    {
        var newItem = new PurchaseItemVM(new PurchaseItem{ ItemName = "New Item"});
        Purchases.Add(newItem);
        OnPropertyChanged(nameof(GrandTotal));
        SaveToFile();
    }
}