using System.Text.RegularExpressions;

namespace Application.Common.Validators;

/// <summary>
/// Provides ISBN validation and cleaning utilities.
/// </summary>
public static class ISBNValidator
{
    /// <summary>
    /// Removes spaces and hyphens from an ISBN string.
    /// </summary>
    /// <param name="isbn">The ISBN to clean.</param>
    /// <returns>The cleaned ISBN with spaces and hyphens removed.</returns>
    public static string CleanISBN(string isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return string.Empty;

        return Regex.Replace(isbn, @"[\s\-]", "");
    }

    /// <summary>
    /// Validates if an ISBN is in a valid format (10 or 13 digits, hyphens and spaces allowed).
    /// </summary>
    /// <param name="isbn">The ISBN to validate.</param>
    /// <returns>True if the ISBN is valid; otherwise, false.</returns>
    public static bool IsValidISBN(string isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return false;

        var cleanIsbn = CleanISBN(isbn);

        return Regex.IsMatch(cleanIsbn, @"^\d{10}$") || Regex.IsMatch(cleanIsbn, @"^\d{13}$");
    }
}
