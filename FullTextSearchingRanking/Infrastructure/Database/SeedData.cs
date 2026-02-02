using Bogus;
using FullTextSearchingRanking.Domain.Entities;

namespace FullTextSearchingRanking.Infrastructure.Database;

public static class SeedData
{
    public static List<News> GetData()
    {
        Faker faker = new ();
        List<News> data = [];
        int size = 1000;

        for (int i = 1; i <= size; i++)
        {
            News item = new()
            {
                Id = i,
                Title = faker.Lorem.Text(),
                Content = faker.Lorem.Paragraph(),
            };

            data.Add(item);
        }


        return data;
    }
    public static List<NewsVector> GetVectorData()
    {
        Faker faker = new();
        List<NewsVector> data = [];
        int size = 1000;

        for (int i = 1; i <= size; i++)
        {
            NewsVector item = new()
            {
                Id = i,
                Title = faker.Lorem.Text(),
                Content = faker.Lorem.Paragraph(),
            };

            data.Add(item);
        }


        return data;
    }
}
