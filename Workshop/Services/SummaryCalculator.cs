using Microsoft.EntityFrameworkCore;
using Workshop.Models;

namespace Workshop.Services;

public record SummaryRow(string Name, int Count, decimal Total);

public static class SummaryCalculator
{
    public static async Task<List<SummaryRow>> ByCategoryAsync(
        IQueryable<WorkshopProject> query) =>
        await query
            .GroupBy(x => x.ProductCategory!.Name)
            .OrderByDescending(g => g.Sum(x => x.SalePrice))
            .Select(g => new SummaryRow(
                g.Key, g.Count(), g.Sum(x => x.SalePrice)))
            .ToListAsync();

    public static async Task<List<SummaryRow>> ByMonthAsync(
        IQueryable<WorkshopProject> query)
    {
        var raw = await query
            .GroupBy(x => new { x.StartedOn.Year, x.StartedOn.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Count = g.Count(),
                Total = g.Sum(x => x.SalePrice)
            })
            .ToListAsync();

        return raw
            .OrderBy(r => r.Year).ThenBy(r => r.Month)
            .Select(r => new SummaryRow(
                $"{r.Month:D2}.{r.Year}", r.Count, r.Total))
            .ToList();
    }

    public static async Task<SummaryRow> TotalAsync(IQueryable<WorkshopProject> query) =>
        new SummaryRow(
            "Усього",
            await query.CountAsync(),
            await query.SumAsync(x => x.SalePrice));
}