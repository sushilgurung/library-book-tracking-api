using Application;
using Domain.Entities;
using Infrastructure.Persistence.Configurations.ApplicationDbConfigurations;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Contexts;

/// <summary>
/// The application database context.
/// </summary>
public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Checkout> Checkouts => Set<Checkout>();
    public DbSet<BookCopy> BookCopies => Set<BookCopy>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ApplyEntityConfigurations(modelBuilder);
    }

    /// <summary>
    /// Applies all entity configurations from the ApplicationDbConfigurations namespace.
    /// </summary>
    private static void ApplyEntityConfigurations(ModelBuilder modelBuilder)
    {
        Type configType = typeof(IApplicationDbConfigurations);
        System.Reflection.Assembly assembly = configType.Assembly;
        string? namespaceName = configType.Namespace;

        IEnumerable<Type> configurations = assembly.GetTypes()
            .Where(t => t.Namespace == namespaceName
                && t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEntityTypeConfiguration<>))
                && !t.IsInterface
                && !t.IsAbstract);

        foreach (Type config in configurations)
        {
            object? configurationInstance = Activator.CreateInstance(config);
            modelBuilder.ApplyConfiguration((dynamic)configurationInstance!);
        }
    }

}
