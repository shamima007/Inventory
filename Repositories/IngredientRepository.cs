using Inventory.Data;
using Inventory.Entities;
using Inventory.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Repositories;

public class IngredientRepository : IIngredientRepository
{
    private readonly InventoryDbContext _context;

    public IngredientRepository(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<Ingredient?> GetByIdAsync(int id)
        => await _context.Ingredients.FindAsync(id);

    public async Task<IEnumerable<Ingredient>> GetAllAsync()
        => await _context.Ingredients.ToListAsync();

    public async Task<Ingredient> AddAsync(Ingredient ingredient)
    {
        _context.Ingredients.Add(ingredient);
        await _context.SaveChangesAsync();
        return ingredient;
    }

    public async Task UpdateAsync(Ingredient ingredient)
    {
        _context.Ingredients.Update(ingredient);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Ingredient>> GetByIdsAsync(IEnumerable<int> ids)
        => await _context.Ingredients.Where(i => ids.Contains(i.Id)).ToListAsync();
}
