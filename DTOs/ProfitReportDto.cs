namespace Inventory.DTOs;

public record ProfitReportDto(
    decimal TotalRevenue,
    decimal TotalCost,
    decimal TotalProfit,
    int TotalSalesCount,
    List<SaleResponseDto> Sales
);
