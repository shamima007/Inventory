using Inventory.Entities;

namespace Inventory.Repositories.Interfaces;

public interface IRecipeRepository
{
    Task<IEnumerable<Recipe>> GetByProductIdAsync(int productId);
    Task AddRangeAsync(IEnumerable<Recipe> recipes);
    Task RemoveByProductIdAsync(int productId);
}
