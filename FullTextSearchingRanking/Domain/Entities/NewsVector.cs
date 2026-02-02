using NpgsqlTypes;

namespace FullTextSearchingRanking.Domain.Entities;

public sealed class NewsVector
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public NpgsqlTsVector Vector { get; set; }
}
