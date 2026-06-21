using Inventory.Entities;

namespace Inventory.Repositories.Interfaces;

public interface IIngredientRepository
{
    Task<Ingredient?> GetByIdAsync(int id);
    Task<IEnumerable<Ingredient>> GetAllAsync();
    Task<Ingredient> AddAsync(Ingredient ingredient);
    Task UpdateAsync(Ingredient ingredient);
    Task<IEnumerable<Ingredient>> GetByIdsAsync(IEnumerable<int> ids);
}
