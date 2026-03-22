using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Infrastructure.Logging;

/// <summary>
/// Utility for sanitizing log data by redacting sensitive properties.
/// </summary>
public static class LogSanitizer
{
    private static readonly HashSet<string> SensitivePropertyNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "Password",
        "Pin",
        "Otp",
        "Token",
        "Secret",
        "CreditCard",
        "Ssn",
        "AccessToken",
        "RefreshToken",
        "ApiKey",
        "PrivateKey",
        "SecurityCode",
        "Cvv",
        "CardNumber",
        "SecurityAnswer",
        "TwoFactorCode"
    };

    private const string RedactedValue = "[REDACTED]";

    /// <summary>
    /// Sanitizes an object for logging by redacting sensitive properties.
    /// </summary>
    /// <typeparam name="T">The type of object to sanitize.</typeparam>
    /// <param name="obj">The object to sanitize.</param>
    /// <returns>A sanitized dictionary representation of the object.</returns>
    public static Dictionary<string, object?> Sanitize<T>(T obj) where T : class
    {
        if (obj == null)
        {
            return new Dictionary<string, object?>();
        }

        Dictionary<string, object?> sanitized = new();
        PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (PropertyInfo property in properties)
        {
            string propertyName = property.Name;
            object? value = property.GetValue(obj);

            if (IsSensitiveProperty(propertyName))
            {
                sanitized[propertyName] = RedactedValue;
            }
            else
            {
                sanitized[propertyName] = value;
            }
        }

        return sanitized;
    }

    /// <summary>
    /// Sanitizes an object and returns it as a JSON-serializable anonymous object.
    /// Use this with structured logging: logger.LogInformation("Message: {@Data}", LogSanitizer.SanitizeObject(command))
    /// </summary>
    /// <typeparam name="T">The type of object to sanitize.</typeparam>
    /// <param name="obj">The object to sanitize.</param>
    /// <returns>A sanitized object suitable for structured logging.</returns>
    public static object SanitizeObject<T>(T obj) where T : class
    {
        return Sanitize(obj);
    }

    /// <summary>
    /// Creates a sanitized copy of an object with specific property overrides.
    /// Automatically redacts sensitive properties unless explicitly provided in overrides.
    /// </summary>
    /// <typeparam name="T">The type of object to sanitize.</typeparam>
    /// <param name="obj">The object to sanitize.</param>
    /// <param name="overrides">Optional property overrides (e.g., new { Email = "custom@email.com" }).</param>
    /// <returns>A sanitized object with overrides applied.</returns>
    public static object SanitizeWithOverrides<T>(T obj, object? overrides = null) where T : class
    {
        Dictionary<string, object?> sanitized = Sanitize(obj);

        if (overrides != null)
        {
            PropertyInfo[] overrideProperties = overrides.GetType().GetProperties();
            foreach (PropertyInfo prop in overrideProperties)
            {
                sanitized[prop.Name] = prop.GetValue(overrides);
            }
        }

        return sanitized;
    }

    /// <summary>
    /// Checks if a property name is considered sensitive.
    /// </summary>
    private static bool IsSensitiveProperty(string propertyName)
    {
        return SensitivePropertyNames.Any(sensitive =>
            propertyName.Contains(sensitive, StringComparison.OrdinalIgnoreCase));
    }
}
