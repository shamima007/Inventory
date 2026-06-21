namespace Inventory.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal SellPrice { get; set; }
    public decimal MarketingCost { get; set; }

    public ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
