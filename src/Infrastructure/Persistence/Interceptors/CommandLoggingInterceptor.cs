using System.Data.Common;
using System.Text;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Persistence.Interceptors;

/// <summary>
/// Interceptor that logs database commands with sensitive data redaction.
/// </summary>
internal sealed class CommandLoggingInterceptor(ILogger<CommandLoggingInterceptor> logger) : DbCommandInterceptor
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
    /// The threshold duration for considering a query as slow (2 seconds).
    /// </summary>
    private readonly TimeSpan _slowQueryThreshold = TimeSpan.FromSeconds(2);

    /// <summary>
    /// Called after a data reader has been executed.
    /// </summary>
    public override DbDataReader ReaderExecuted(
        DbCommand command,
        CommandExecutedEventData eventData,
        DbDataReader result)
    {
        LogCommand(eventData, command);
        return base.ReaderExecuted(command, eventData, result);
    }

    /// <summary>
    /// Called after a data reader has been executed asynchronously.
    /// </summary>
    public override ValueTask<DbDataReader> ReaderExecutedAsync(
        DbCommand command,
        CommandExecutedEventData eventData,
        DbDataReader result,
        CancellationToken cancellationToken = default)
    {
        LogCommand(eventData, command);
        return base.ReaderExecutedAsync(command, eventData, result, cancellationToken);
    }

    /// <summary>
    /// Called after a non-query command has been executed.
    /// </summary>
    public override int NonQueryExecuted(
        DbCommand command,
        CommandExecutedEventData eventData,
        int result)
    {
        LogCommand(eventData, command);
        return base.NonQueryExecuted(command, eventData, result);
    }

    /// <summary>
    /// Called after a non-query command has been executed asynchronously.
    /// </summary>
    public override ValueTask<int> NonQueryExecutedAsync(
        DbCommand command,
        CommandExecutedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        LogCommand(eventData, command);
        return base.NonQueryExecutedAsync(command, eventData, result, cancellationToken);
    }

    /// <summary>
    /// Called after a scalar command has been executed.
    /// </summary>
    public override object? ScalarExecuted(
        DbCommand command,
        CommandExecutedEventData eventData,
        object? result)
    {
        LogCommand(eventData, command);
        return base.ScalarExecuted(command, eventData, result);
    }

    /// <summary>
    /// Called after a scalar command has been executed asynchronously.
    /// </summary>
    public override ValueTask<object?> ScalarExecutedAsync(
        DbCommand command,
        CommandExecutedEventData eventData,
        object? result,
        CancellationToken cancellationToken = default)
    {
        LogCommand(eventData, command);
        return base.ScalarExecutedAsync(command, eventData, result, cancellationToken);
    }

    /// <summary>
    /// Logs the database command with sensitive data redacted.
    /// </summary>
    private void LogCommand(CommandExecutedEventData eventData, DbCommand command)
    {
        if (eventData.Duration > _slowQueryThreshold)
        {
            string sanitizedCommand = SanitizeCommandText(command);
            string sanitizedParameters = SanitizeParameters(command);

            logger.LogWarning(
                "Slow query detected ({Duration:F2}ms): {CommandText} | Parameters: {Parameters}",
                eventData.Duration.TotalMilliseconds,
                sanitizedCommand,
                sanitizedParameters);
        }
        else if (logger.IsEnabled(LogLevel.Debug))
        {
            string sanitizedCommand = SanitizeCommandText(command);
            string sanitizedParameters = SanitizeParameters(command);

            logger.LogDebug(
                "Query executed ({Duration:F2}ms): {CommandText} | Parameters: {Parameters}",
                eventData.Duration.TotalMilliseconds,
                sanitizedCommand,
                sanitizedParameters);
        }
    }

    /// <summary>
    /// Sanitizes the command text by redacting sensitive data.
    /// </summary>
    private static string SanitizeCommandText(DbCommand command)
    {
        string commandText = command.CommandText;

        foreach (string sensitiveProperty in SensitivePropertyNames)
        {
            if (commandText.Contains(sensitiveProperty, StringComparison.OrdinalIgnoreCase))
            {
                commandText = System.Text.RegularExpressions.Regex.Replace(
                    commandText,
                    $@"({sensitiveProperty}\s*=\s*)(@?\w+)",
                    $"$1{RedactedValue}",
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            }
        }

        return commandText;
    }

    /// <summary>
    /// Sanitizes the command parameters by redacting sensitive values.
    /// </summary>
    private static string SanitizeParameters(DbCommand command)
    {
        if (command.Parameters.Count == 0)
        {
            return "None";
        }

        StringBuilder sb = new();
        bool isFirst = true;

        foreach (DbParameter parameter in command.Parameters)
        {
            if (!isFirst)
            {
                sb.Append(", ");
            }

            string parameterName = parameter.ParameterName;
            bool isSensitive = SensitivePropertyNames.Any(sensitive =>
                parameterName.Contains(sensitive, StringComparison.OrdinalIgnoreCase));

            if (isSensitive)
            {
                sb.Append($"{parameterName}={RedactedValue}");
            }
            else
            {
                sb.Append($"{parameterName}={parameter.Value ?? "NULL"}");
            }

            isFirst = false;
        }

        return sb.ToString();
    }
}
