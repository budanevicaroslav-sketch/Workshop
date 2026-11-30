using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Workshop.Data;
using Workshop.Models;
using Workshop.Services;

namespace Workshop.Tests;

public class SummaryCalculatorTests : IDisposable
{
    private readonly SqliteConnection connection;
    private readonly WorkshopContext db;

    public SummaryCalculatorTests()
    {
        connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<WorkshopContext>()
            .UseSqlite(connection)
            .Options;

        db = new WorkshopContext(options);
        db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        db.Dispose();
        connection.Dispose();
    }

    private static WorkshopProject CreateProject(
        string name,
        ProductCategory category,
        Master master,
        decimal salePrice,
        DateOnly startedOn) => new()
        {
            ProductName = name,
            ProductNameSearch = name.ToLowerInvariant(),
            MaterialsSummary = "Деревина, фурнітура",
            MaterialCost = salePrice / 2,
            SalePrice = salePrice,
            StartedOn = startedOn,
            DeadlineOn = startedOn.AddDays(7),
            ProductCategory = category,
            Master = master
        };

    [Fact]
    public async Task ByCategoryForEmptySetReturnsNoRows()
    {
        var result = await SummaryCalculator.ByCategoryAsync(db.WorkshopProjects);

        Assert.Empty(result);
    }

    [Fact]
    public async Task SingleProjectProducesOneRowWithCountOne()
    {
        var category = new ProductCategory { Name = "Меблі" };
        var master = new Master { Name = "Іван Коваленко" };
        db.ProductCategories.Add(category);
        db.Masters.Add(master);
        db.WorkshopProjects.Add(
            CreateProject("Стіл дубовий", category, master, 4500m, new DateOnly(2026, 11, 10)));
        await db.SaveChangesAsync();

        var result = await SummaryCalculator.ByCategoryAsync(db.WorkshopProjects);

        var row = Assert.Single(result);
        Assert.Equal("Меблі", row.Name);
        Assert.Equal(1, row.Count);
        Assert.Equal(4500m, row.Total, 2);
    }

    [Fact]
    public async Task ProjectsOfSameCategoryMergeIntoSingleRowWithSum()
    {
        var category = new ProductCategory { Name = "Меблі" };
        var master = new Master { Name = "Іван Коваленко" };
        db.ProductCategories.Add(category);
        db.Masters.Add(master);
        db.WorkshopProjects.AddRange(
            CreateProject("Стіл дубовий", category, master, 4000m, new DateOnly(2026, 11, 1)),
            CreateProject("Стілець буковий", category, master, 1500m, new DateOnly(2026, 11, 5)));
        await db.SaveChangesAsync();

        var result = await SummaryCalculator.ByCategoryAsync(db.WorkshopProjects);

        var row = Assert.Single(result);
        Assert.Equal(2, row.Count);
        Assert.Equal(5500m, row.Total, 2);
    }

    [Fact]
    public async Task ProjectsFromDifferentMonthsSplitIntoSeparateRows()
    {
        var category = new ProductCategory { Name = "Декор" };
        var master = new Master { Name = "Олена Мельник" };
        db.ProductCategories.Add(category);
        db.Masters.Add(master);
        db.WorkshopProjects.AddRange(
            CreateProject("Рамка різьблена", category, master, 800m, new DateOnly(2026, 10, 15)),
            CreateProject("Свічник", category, master, 600m, new DateOnly(2026, 11, 20)));
        await db.SaveChangesAsync();

        var result = await SummaryCalculator.ByMonthAsync(db.WorkshopProjects);

        Assert.Equal(2, result.Count);
        Assert.Equal("10.2026", result[0].Name);
        Assert.Equal(800m, result[0].Total, 2);
        Assert.Equal("11.2026", result[1].Name);
        Assert.Equal(600m, result[1].Total, 2);
    }

    [Fact]
    public async Task TotalAsyncReturnsOverallCountAndSumAcrossCategories()
    {
        var furniture = new ProductCategory { Name = "Меблі" };
        var decor = new ProductCategory { Name = "Декор" };
        var master = new Master { Name = "Іван Коваленко" };
        db.ProductCategories.AddRange(furniture, decor);
        db.Masters.Add(master);
        db.WorkshopProjects.AddRange(
            CreateProject("Тумба", furniture, master, 3200m, new DateOnly(2026, 11, 2)),
            CreateProject("Полиця", decor, master, 1300m, new DateOnly(2026, 11, 8)));
        await db.SaveChangesAsync();

        var total = await SummaryCalculator.TotalAsync(db.WorkshopProjects);

        Assert.Equal("Усього", total.Name);
        Assert.Equal(2, total.Count);
        Assert.Equal(4500m, total.Total, 2);
    }
}