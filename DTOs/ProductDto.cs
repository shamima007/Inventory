namespace Inventory.DTOs;

public record AddProductDto(
    string Name,
    decimal SellPrice,
    decimal MarketingCost,
    List<RecipeItemDto> RecipeItems
);

public record ProductResponseDto(
    int Id,
    string Name,
    decimal SellPrice,
    decimal MarketingCost,
    List<RecipeItemResponseDto> RecipeItems
);
