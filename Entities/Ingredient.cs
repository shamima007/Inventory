namespace Inventory.Entities;

public class Ingredient
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal BuyingPrice { get; set; }

    public ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
}
