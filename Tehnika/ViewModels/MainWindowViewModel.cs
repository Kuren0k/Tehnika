using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using Tehnika.Models;

namespace Tehnika.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public PurchaseItem ThisPurchaseItem { get; set; }
    public ObservableCollection<PurchaseItemVM>  Purchases { get; set; }

    public MainWindowViewModel()
    {
        LoadFromFile();
    }

    public void LoadFromFile()
    {
        if (File.Exists("purchases.json"))
        {
            using var booksFile = File.OpenRead("purchases.json");
            Purchases = JsonSerializer.Deserialize<ObservableCollection<PurchaseItemVM>>(booksFile);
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
}