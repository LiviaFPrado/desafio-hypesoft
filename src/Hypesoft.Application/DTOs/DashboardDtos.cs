namespace Hypesoft.Application.DTOs;

public record DashboardSummaryDto(
    int TotalProducts,
    decimal TotalInventoryValue,
    int LowStockCount
);

public record ProductsByCategoryDto(
    string CategoryId,
    string CategoryName,
    int Count
);
