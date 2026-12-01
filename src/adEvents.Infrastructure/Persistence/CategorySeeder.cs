using adEvents.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace adEvents.Infrastructure.Persistence;

public static class CategorySeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        string[] names = ["Conference", "Workshop", "Meetup", "Webinar", "Social"];
        var existing = await db.Categories.Select(c => c.Name).ToListAsync();

        foreach (var name in names.Where(n => !existing.Contains(n)))
            db.Categories.Add(new Category { Name = name });

        await db.SaveChangesAsync();
    }
}
