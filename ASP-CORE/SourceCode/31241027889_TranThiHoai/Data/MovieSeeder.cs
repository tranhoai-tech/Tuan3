using _31241027889_TranThiHoai.Models;
using Microsoft.EntityFrameworkCore;

namespace _31241027889_TranThiHoai.Data;

public static class MovieSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        var genres = await context.Genres.ToListAsync();
        var movies = new[]
        {
            new MovieSeed("Hậu Duệ Mặt Trời", "Bác sĩ Kang Mo-yeon và đại úy Yoo Si-jin gặp nhau giữa những nhiệm vụ đầy hiểm nguy, nơi tình yêu phải đối mặt với lựa chọn khó khăn.", new DateTime(2016, 2, 24), 90000m, 4.8, "hauduemattroi.png", new[] { "tình cảm", "romance", "romantic" }),
            new MovieSeed("Lovely Runner", "Im Sol quay ngược thời gian để cứu thần tượng Ryu Sun-jae, mở ra câu chuyện tình yêu và những cơ hội thay đổi định mệnh.", new DateTime(2024, 4, 8), 85000m, 4.9, "lovelyrunner.png", new[] { "tình cảm", "romance", "romantic" }),
            new MovieSeed("The Conjuring", "Hai nhà điều tra hiện tượng siêu nhiên Ed và Lorraine Warren tìm cách giúp một gia đình thoát khỏi thế lực đáng sợ trong ngôi nhà mới.", new DateTime(2013, 7, 19), 95000m, 4.6, "Theconjuring.png", new[] { "kinh dị", "horror" }),
            new MovieSeed("Interstellar", "Trong tương lai Trái Đất dần cạn kiệt tài nguyên, một phi hành đoàn lên đường tìm kiếm mái nhà mới cho nhân loại giữa những bí ẩn của vũ trụ.", new DateTime(2014, 11, 7), 100000m, 4.9, "interstella.png", new[] { "viễn tưởng", "khoa học viễn tưởng", "science fiction", "sci-fi", "scifi" })
        };

        foreach (var seed in movies)
        {
            if (await context.Movies.AnyAsync(movie => movie.Title == seed.Title))
                continue;

            var genre = genres.FirstOrDefault(candidate =>
                seed.GenreNames.Any(name => candidate.Name.Contains(name, StringComparison.OrdinalIgnoreCase)));
            if (genre is null)
                continue;

            context.Movies.Add(new Movie
            {
                Title = seed.Title,
                Summary = seed.Summary,
                ReleaseDate = seed.ReleaseDate,
                Genre = genre.ID.ToString(),
                GenreID = genre.ID,
                Price = seed.Price,
                Rated = seed.Rated,
                PicturePath = "/images/" + seed.ImageName
            });
        }

        await context.SaveChangesAsync();
    }

    private sealed record MovieSeed(
        string Title,
        string Summary,
        DateTime ReleaseDate,
        decimal Price,
        double Rated,
        string ImageName,
        string[] GenreNames);
}
