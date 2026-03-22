using Bogus;
using Domain.Entities;
using Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Persistence.Data.Seed;

/// <summary>
/// Seeds initial data into the application database.
/// </summary>
public static class ApplicationDbContextSeed
{
    /// <summary>
    /// Seeds books, book copies, and members when the corresponding tables are empty.
    /// </summary>
    /// <param name="dbContext">The application database context.</param>
    /// <param name="logger">The logger used for diagnostics.</param>
    public static async Task InitializeDatabaseAsync(
        ApplicationDbContext dbContext,
        ILogger logger)
    {
        try
        {
            await SeedBooksAndCopiesAsync(dbContext, logger);
            await SeedMembersAsync(dbContext, logger);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database. Error: {ErrorMessage}", ex.Message);
            throw;
        }
    }

    private static async Task SeedBooksAndCopiesAsync(ApplicationDbContext dbContext, ILogger logger)
    {
        Randomizer.Seed = new Random(12345);
        var random = new Random(12345);

        bool hasBooks = await dbContext.Books.AnyAsync();

        if (!hasBooks)
        {
            List<Book> books = new Faker<Book>()
                .RuleFor(b => b.ISBN, f => f.Commerce.Ean13())
                .RuleFor(b => b.Title, f => f.Lorem.Sentence(3, 5).TrimEnd('.'))
                .RuleFor(b => b.Author, f => f.Name.FullName())
                .RuleFor(b => b.PublicationYear, f => f.Random.Int(1950, 2024))
                .RuleFor(b => b.CreatedAt, _ => DateTime.UtcNow)
                .Generate(100);

            await dbContext.Books.AddRangeAsync(books);
            await dbContext.SaveChangesAsync();

            List<BookCopy> copies = new();

            foreach (Book book in books)
            {
                int copyCount = random.Next(1, 6);

                for (int i = 1; i <= copyCount; i++)
                {
                    copies.Add(new BookCopy
                    {
                        BookId = book.Id,
                        CopyNumber = i.ToString("D3"),
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            await dbContext.BookCopies.AddRangeAsync(copies);
            await dbContext.SaveChangesAsync();

            logger.LogInformation("Seeded {BookCount} books and {CopyCount} book copies", books.Count, copies.Count);
            return;
        }

        bool hasCopies = await dbContext.BookCopies.AnyAsync();
        if (!hasCopies)
        {
            List<Book> books = await dbContext.Books.AsNoTracking().ToListAsync();
            List<BookCopy> copies = new();

            foreach (Book book in books)
            {
                int copyCount = random.Next(2, 6);

                for (int i = 1; i <= copyCount; i++)
                {
                    copies.Add(new BookCopy
                    {
                        BookId = book.Id,
                        CopyNumber = i.ToString("D3"),
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            await dbContext.BookCopies.AddRangeAsync(copies);
            await dbContext.SaveChangesAsync();

            logger.LogInformation("Backfilled {CopyCount} book copies for existing books", copies.Count);
        }
    }

    private static async Task SeedMembersAsync(ApplicationDbContext dbContext, ILogger logger)
    {
        bool hasMembers = await dbContext.Members.AnyAsync();
        if (hasMembers)
        {
            return;
        }

        Randomizer.Seed = new Random(54321);

        List<Member> members = new Faker<Member>()
            .RuleFor(m => m.Id, _ => Guid.NewGuid())
            .RuleFor(m => m.FirstName, f => f.Name.FirstName())
            .RuleFor(m => m.LastName, f => f.Name.LastName())
            .RuleFor(m => m.Email, (f, m) => f.Internet.Email(m.FirstName, m.LastName).ToLower())
            .RuleFor(m => m.PhoneNumber, f => f.Phone.PhoneNumber("###-####"))
            .RuleFor(m => m.MembershipDate, f => f.Date.Past(5))
            .RuleFor(m => m.CreatedAt, _ => DateTime.UtcNow)
            .Generate(20);

        dbContext.Members.AddRange(members);
        await dbContext.SaveChangesAsync();

        logger.LogInformation("Seeded {MemberCount} members", members.Count);
    }
}
