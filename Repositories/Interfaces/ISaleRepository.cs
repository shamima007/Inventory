using Inventory.Entities;

namespace Inventory.Repositories.Interfaces;

public interface ISaleRepository
{
    Task<Sale> AddAsync(Sale sale);
    Task<IEnumerable<Sale>> GetAllAsync();
    Task<IEnumerable<Sale>> GetByProductIdAsync(int productId);
}
