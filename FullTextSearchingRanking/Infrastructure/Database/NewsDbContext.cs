using FullTextSearchingRanking.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FullTextSearchingRanking.Infrastructure.Database;

public sealed class NewsDbContext(DbContextOptions options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<News>(builder =>
        {
            builder.HasIndex(x => new {x.Title, x.Content}).HasMethod("GIN").IsTsVectorExpressionIndex("english");
        });

        modelBuilder.Entity<NewsVector>(builder =>
        {
            builder.HasGeneratedTsVectorColumn(x => x.Vector, "english", x => new {x.Title, x.Content})
            .HasIndex(x =>x.Vector).HasMethod("GIN");

            builder.HasData(SeedData.GetVectorData());
        });
    }
}
