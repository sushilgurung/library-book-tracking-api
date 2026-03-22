using Application;
using Domain.Entities;
using Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests;

/// <summary>
/// Base class for integration tests that provides an in-memory database.
/// </summary>
public abstract class IntegrationTestBase : IDisposable
{
    protected readonly ApplicationDbContext DbContext;
    protected readonly IApplicationDbContext Context;

    protected IntegrationTestBase()
    {
        var services = new ServiceCollection();

        // Use in-memory database for testing
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}"));

        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        var serviceProvider = services.BuildServiceProvider();
        DbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();
        Context = DbContext;

        SeedTestData();
    }

    private void SeedTestData()
    {
        // Seed test books
        var books = new List<Book>
        {
            new Book
            {
                Id = 1,
                ISBN = "978-0-13-468599-1",
                Title = "Clean Architecture",
                Author = "Robert C. Martin",
                PublicationYear = 2017,
                CreatedAt = DateTime.UtcNow
            },
            new Book
            {
                Id = 2,
                ISBN = "978-0-13-235088-4",
                Title = "Clean Code",
                Author = "Robert C. Martin",
                PublicationYear = 2008,
                CreatedAt = DateTime.UtcNow
            }
        };

        DbContext.Books.AddRange(books);

        var bookCopies = new List<BookCopy>
        {
            new BookCopy
            {
                Id = 1,
                BookId = 1,
                CopyNumber = "001",
                CreatedAt = DateTime.UtcNow
            },
            new BookCopy
            {
                Id = 2,
                BookId = 2,
                CopyNumber = "001",
                CreatedAt = DateTime.UtcNow
            }
        };

        DbContext.BookCopies.AddRange(bookCopies);

        // Seed test members
        var members = new List<Member>
        {
            new Member
            {
                Id = Guid.Parse("a0000000-0000-0000-0000-000000000001"),
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@test.com",
                MembershipDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            },
            new Member
            {
                Id = Guid.Parse("a0000000-0000-0000-0000-000000000002"),
                FirstName = "Jane",
                LastName = "Doe",
                Email = "jane.doe@test.com",
                MembershipDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            }
        };

        DbContext.Members.AddRange(members);
        DbContext.SaveChanges();
    }

    public void Dispose()
    {
        DbContext?.Dispose();
        GC.SuppressFinalize(this);
    }
}
