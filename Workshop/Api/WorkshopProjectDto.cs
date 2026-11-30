namespace Workshop.Api;

public record WorkshopProjectDto(
    int Id,
    string ProductName,
    string Category,
    string Master,
    decimal SalePrice,
    DateOnly DeadlineOn,
    string Stage);