namespace Inventory.DTOs;

public record RecipeItemDto(
    int IngredientId,
    decimal Amount
);

public record RecipeItemResponseDto(
    int IngredientId,
    string IngredientName,
    decimal Amount,
    string Unit
);
