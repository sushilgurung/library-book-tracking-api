using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application;

/// <summary>
/// Defines the contract for the application's database context, providing access to entity sets and methods for
/// persisting changes.
/// </summary>
/// <remarks>This interface abstracts the underlying data access implementation, enabling dependency injection and
/// unit testing of components that interact with the database. It typically represents a session with the database and
/// is used to query and save instances of entities.</remarks>
public interface IApplicationDbContext
{
    /// <summary>
    /// Gets the collection of books in the context.
    /// </summary>
    /// <remarks>Use this property to query and save instances of the Book entity. Changes made to the
    /// returned DbSet will be tracked by the context and persisted to the database when SaveChanges is
    /// called.</remarks>
    DbSet<Book> Books { get; }
    /// <summary>
    /// Gets the set of members in the database context.
    /// </summary>
    /// <remarks>This property provides access to query and manage member entities within the context. Use
    /// LINQ queries or Entity Framework operations to retrieve, add, update, or remove members as needed.</remarks>
    DbSet<Member> Members { get; }
    /// <summary>
    /// Gets the set of checkout entities for querying and saving.
    /// </summary>
    /// <remarks>Use this property to access, query, and manage checkout records in the database context.
    /// Changes made to the returned set are tracked by the context and persisted to the database when SaveChanges is
    /// called.</remarks>
    DbSet<Checkout> Checkouts { get; }
    /// <summary>
    /// Gets the set of physical book copies for querying and saving.
    /// </summary>
    DbSet<BookCopy> BookCopies { get; }
    /// <summary>
    /// Asynchronously saves all changes made in this context to the underlying database.
    /// </summary>
    /// <remarks>This method does not guarantee that all changes are persisted if an error occurs during the save
    /// operation. If the cancellation token is triggered before the operation completes, the task is canceled and no
    /// changes are saved.</remarks>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous save operation.</param>
    /// <returns>A task that represents the asynchronous save operation. The task result contains the number of state entries written
    /// to the database.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
