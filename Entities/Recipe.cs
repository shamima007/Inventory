namespace Inventory.Entities;

public class Recipe
{
    public int ProductId { get; set; }
    public int IngredientId { get; set; }
    public decimal Amount { get; set; }

    public Product Product { get; set; } = null!;
    public Ingredient Ingredient { get; set; } = null!;
}
