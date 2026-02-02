using FullTextSearchingRanking.Domain.Entities;
using FullTextSearchingRanking.Infrastructure.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<NewsDbContext>(cfg => {
    cfg.UseNpgsql(builder.Configuration.GetConnectionString("Postgres"));
    cfg.ConfigureWarnings(x => x.Ignore(RelationalEventId.PendingModelChangesWarning));

});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/search/{searchkey}", async (
    string searchkey,
    [FromServices] NewsDbContext dbContext) =>
{
    var news = await dbContext
        .Set<News>()
        .Where(x => x.Title.Contains(searchkey)||
        x.Content.Contains(searchkey))
        .ToListAsync();

    return Results.Ok(news);
});

app.MapGet("/search-casesentative/{searchkey}", async (
    string searchkey,
    [FromServices] NewsDbContext dbContext) =>
{
    searchkey = searchkey.ToLower();
    var news = await dbContext
        .Set<News>()
        .Where(
            x => x.Title.ToLower().Contains(searchkey) ||
            x.Content.ToLower().Contains(searchkey))
        .ToListAsync();

    return Results.Ok(news);
});

app.MapGet("/index-search/{searchkey}", async (
    string searchkey,
    [FromServices] NewsDbContext dbContext) =>
{
    searchkey = searchkey.ToLower();

    string vectorName = "english";

    var news = await dbContext
        .Set<News>()
        .Where(
        b => EF.Functions.ToTsVector(vectorName, b.Title + " " + b.Content)
        .Matches(EF.Functions.PhraseToTsQuery(vectorName, searchkey))
        )
        .Select(x => new
        {
            x.Id,
            x.Title,
            x.Content,
            Rank = EF.Functions.ToTsVector(vectorName, x.Title + " " + x.Content)
            .Rank(EF.Functions.PhraseToTsQuery(vectorName, searchkey))
        })
        .OrderByDescending(x => x.Rank)
        .ToListAsync();

    return Results.Ok(news);
});


app.MapGet("/vector-search/{searchkey}", async (
    string searchkey,
    [FromServices] NewsDbContext dbContext) =>
{
    searchkey = searchkey.ToLower();

    string vectorName = "english";

    var news = await dbContext
        .Set<NewsVector>()
        .Where(
        x => x.Vector
        .Matches(EF.Functions.PhraseToTsQuery(vectorName, searchkey))
        )
        .Select(x => new
        {
            x.Id,
            x.Title,
            x.Content,
            Rank = x.Vector
            .Rank(EF.Functions.PhraseToTsQuery(vectorName, searchkey))
        })
        .OrderByDescending(x => x.Rank)
        .ToListAsync();

    return Results.Ok(news);
});
app.Run();