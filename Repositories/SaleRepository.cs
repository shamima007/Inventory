using Inventory.Data;
using Inventory.Entities;
using Inventory.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Repositories;

public class SaleRepository : ISaleRepository
{
    private readonly InventoryDbContext _context;

    public SaleRepository(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<Sale> AddAsync(Sale sale)
    {
        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();
        return sale;
    }

    public async Task<IEnumerable<Sale>> GetAllAsync()
        => await _context.Sales
            .Include(s => s.Product)
            .ToListAsync();

    public async Task<IEnumerable<Sale>> GetByProductIdAsync(int productId)
        => await _context.Sales
            .Include(s => s.Product)
            .Where(s => s.ProductId == productId)
            .ToListAsync();
}
