using Inventory.Data;
using Inventory.Entities;
using Inventory.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Repositories;

public class RecipeRepository : IRecipeRepository
{
    private readonly InventoryDbContext _context;

    public RecipeRepository(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Recipe>> GetByProductIdAsync(int productId)
        => await _context.Recipes
            .Include(r => r.Ingredient)
            .Where(r => r.ProductId == productId)
            .ToListAsync();

    public async Task AddRangeAsync(IEnumerable<Recipe> recipes)
    {
        _context.Recipes.AddRange(recipes);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveByProductIdAsync(int productId)
    {
        var recipes = await _context.Recipes
            .Where(r => r.ProductId == productId)
            .ToListAsync();
        _context.Recipes.RemoveRange(recipes);
        await _context.SaveChangesAsync();
    }
}
