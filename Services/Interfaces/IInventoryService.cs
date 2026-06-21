using Inventory.DTOs;

namespace Inventory.Services.Interfaces;

public interface IInventoryService
{
    Task<IngredientResponseDto> AddIngredientAsync(AddIngredientDto dto);
    Task<IEnumerable<IngredientResponseDto>> GetAllIngredientsAsync();
    Task<ProductResponseDto> AddProductAsync(AddProductDto dto);
    Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync();
    Task<SaleResponseDto> RecordSaleAsync(RecordSaleDto dto);
    Task<ProfitReportDto> GetProfitReportAsync();
}
