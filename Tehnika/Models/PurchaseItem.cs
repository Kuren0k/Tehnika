namespace Tehnika.Models;

public class PurchaseItem 
{
    public int Id { get; set; }
    public string ItemName { get; set; }
    public int UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int DiscountPercent { get; set; }
    
    public double Total => UnitPrice * Quantity * (1 - DiscountPercent / 100.0);
}