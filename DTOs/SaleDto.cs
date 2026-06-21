namespace Inventory.DTOs;

public record RecordSaleDto(
    int ProductId,
    int Quantity
);

public record SaleResponseDto(
    int Id,
    int ProductId,
    string ProductName,
    int Quantity,
    decimal TotalRevenue,
    decimal TotalCost,
    decimal Profit,
    DateTime CreatedAt
);
