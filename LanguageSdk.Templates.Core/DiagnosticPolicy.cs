namespace LanguageSdk.Templates.Core;

// Applies the warning levels of the settings to the messages of a compilation, as MSBuild applies them.
// Warnings listed in NoWarn are dropped. Warnings become errors with TreatWarningsAsErrors or when their
// ID is listed in WarningsAsErrors. Errors and informational messages are never changed.
public static class DiagnosticPolicy
{
    public static void Apply(DriverSettings settings, List<CompilationMessage> messages)
    {
        var noWarn = Ids(settings.NoWarn);
        var warningsAsErrors = Ids(settings.WarningsAsErrors);

        var result = new List<CompilationMessage>(messages.Count);
        foreach (var message in messages)
        {
            if (message.Severity != CompilationMessageSeverity.Warning)
            {
                result.Add(message);
                continue;
            }

            if (message.Code is not null && noWarn.Contains(message.Code))
            {
                continue;
            }

            if (settings.TreatWarningsAsErrors || (message.Code is not null && warningsAsErrors.Contains(message.Code)))
            {
                message.Severity = CompilationMessageSeverity.Error;
            }

            result.Add(message);
        }

        messages.Clear();
        messages.AddRange(result);
    }

    private static HashSet<string> Ids(IEnumerable<string>? values) =>
        new((values ?? []).SelectMany(value => value.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)),
            StringComparer.OrdinalIgnoreCase);
}
