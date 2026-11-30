using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Workshop.Api;
using Workshop.Components;
using Workshop.Data;
using Workshop.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContextFactory<WorkshopContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddQuickGridEntityFrameworkAdapter();
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddOpenApi();

var app = builder.Build();

var factory = app.Services
    .GetRequiredService<IDbContextFactory<WorkshopContext>>();
await using (var db = await factory.CreateDbContextAsync())
{
    await db.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.UseHttpsRedirection();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
    app.UseMigrationsEndPoint();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

var api = app.MapGroup("/api");

api.MapGet("/projects",
    async Task<Ok<List<WorkshopProjectDto>>> (IDbContextFactory<WorkshopContext> f) =>
    {
        await using var db = await f.CreateDbContextAsync();
        var data = await db.WorkshopProjects
            .OrderBy(x => x.ProductName)
            .Select(x => new WorkshopProjectDto(
                x.Id,
                x.ProductName,
                x.ProductCategory!.Name,
                x.Master!.Name,
                x.SalePrice,
                x.DeadlineOn,
                x.Stage.ToString()))
            .ToListAsync();
        return TypedResults.Ok(data);
    });

api.MapGet("/projects/{id:int}",
    async Task<Results<Ok<WorkshopProjectDto>, NotFound>> (
        int id, IDbContextFactory<WorkshopContext> f) =>
    {
        await using var db = await f.CreateDbContextAsync();
        var item = await db.WorkshopProjects
            .Where(x => x.Id == id)
            .Select(x => new WorkshopProjectDto(
                x.Id,
                x.ProductName,
                x.ProductCategory!.Name,
                x.Master!.Name,
                x.SalePrice,
                x.DeadlineOn,
                x.Stage.ToString()))
            .FirstOrDefaultAsync();

        return item is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(item);
    });

api.MapGet("/summary",
    async Task<Ok<List<SummaryRow>>> (IDbContextFactory<WorkshopContext> f) =>
    {
        await using var db = await f.CreateDbContextAsync();
        return TypedResults.Ok(await SummaryCalculator.ByCategoryAsync(db.WorkshopProjects));
    });

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();