namespace Application.Common.Results;

/// <summary>
/// Common domain errors for the library system.
/// </summary>
public static class DomainErrors
{
    /// <summary>
    /// Book-related errors.
    /// </summary>
    public static class Book
    {
        public static Error NotFound(string isbn) => Error.NotFound(
            "Book.NotFound",
            $"Book with ISBN '{isbn}' was not found");

        public static Error AlreadyCheckedOut => Error.Conflict(
            "Book.AlreadyCheckedOut",
            "Book is already checked out by another member");
    }

    /// <summary>
    /// Member-related errors.
    /// </summary>
    public static class Member
    {
        public static Error NotFound(Guid memberId) => Error.NotFound(
            "Member.NotFound",
            $"Member with ID '{memberId}' was not found");
    }

    /// <summary>
    /// Checkout-related errors.
    /// </summary>
    public static class Checkout
    {
        public static Error InvalidOperation => Error.Validation(
            "Checkout.InvalidOperation",
            "The checkout operation is invalid");
    }
}
