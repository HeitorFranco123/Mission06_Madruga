using Mission06_Madruga.Models;

namespace Mission06_Madruga.Data;

public static class DbInitializer
{
    public static void Seed(MovieCollectionContext context)
    {
        // Seed categories
        if (!context.Categories.Any())
        {
            context.Categories.AddRange(
                new Category { Name = "Action/Adventure" },
                new Category { Name = "Comedy" },
                new Category { Name = "Drama" },
                new Category { Name = "Family" },
                new Category { Name = "Sci-Fi" }
            );
            context.SaveChanges();
        }

        // Seed movies (at least 3)
        if (!context.Movies.Any())
        {
            var family = context.Categories.First(c => c.Name == "Family").CategoryId;
            var drama = context.Categories.First(c => c.Name == "Drama").CategoryId;
            var scifi = context.Categories.First(c => c.Name == "Sci-Fi").CategoryId;

            context.Movies.AddRange(
                new Movie
                {
                    CategoryId = family,
                    Title = "The Incredibles",
                    Year = 2004,
                    Director = "Brad Bird",
                    Rating = Rating.PG,
                    Edited = false,
                    LentTo = null,
                    Notes = "Classic"
                },
                new Movie
                {
                    CategoryId = drama,
                    Title = "The Shawshank Redemption",
                    Year = 1994,
                    Director = "Frank Darabont",
                    Rating = Rating.R,
                    Edited = false,
                    LentTo = null,
                    Notes = "All-time fav"
                },
                new Movie
                {
                    CategoryId = scifi,
                    Title = "Interstellar",
                    Year = 2014,
                    Director = "Christopher Nolan",
                    Rating = Rating.PG13,
                    Edited = false,
                    LentTo = null,
                    Notes = "Space!"
                }
            );

            context.SaveChanges();
        }
    }
}
