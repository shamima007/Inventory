namespace Inventory.DTOs;

public record AddIngredientDto(
    string Name,
    decimal Quantity,
    string Unit,
    decimal BuyingPrice
);

public record IngredientResponseDto(
    int Id,
    string Name,
    decimal Quantity,
    string Unit,
    decimal BuyingPrice
);
