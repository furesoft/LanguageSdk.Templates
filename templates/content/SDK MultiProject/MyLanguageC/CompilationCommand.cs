using CommandLine;
using LanguageSdk.Templates.Core;

namespace MyLanguageC;

// Shared parsing, diagnostics and exit-code handling for the local `build` and `check` commands.
internal static class CompilationCommand
{
    public static bool IsHelpRequest(string[] args) =>
        args.Any(arg => arg == "--help" || arg == "-h");

    // The parser for normal invocations never writes to the console: parse errors must not pollute stdout.
    private static Parser CreateParser() => new(settings =>
    {
        settings.AutoHelp = false;
        settings.AutoVersion = false;
        settings.HelpWriter = null;
    });

    private static Parser CreateHelpParser() => new(settings =>
    {
        settings.AutoHelp = true;
        settings.AutoVersion = false;
        settings.HelpWriter = Console.Out;
    });

    public static void ShowHelp<T>() where T : class, new()
    {
        CreateHelpParser().ParseArguments<T>(["--help"]);
    }

    public static bool TryParse<T>(string[] args, out T settings) where T : class, new()
    {
        var parsed = CreateParser().ParseArguments<T>(args);
        if (parsed.Value is { } value)
        {
            settings = value;
            return true;
        }

        if (parsed is NotParsed<T> notParsed)
        {
            foreach (var error in notParsed.Errors)
            {
                Console.Error.WriteLine(error.ToString());
            }
        }

        settings = default!;
        return false;
    }

    public static bool ValidateErrorFormat(DriverSettings settings)
    {
        if (IsKnownFormat(settings.ErrorFormat))
        {
            return true;
        }

        Console.Error.WriteLine($"Unknown --error-format '{settings.ErrorFormat}'. Use text or json.");
        return false;
    }

    public static bool IsKnownFormat(string? format) =>
        string.Equals(format, "text", StringComparison.OrdinalIgnoreCase)
        || string.Equals(format, "json", StringComparison.OrdinalIgnoreCase);

    // Compiles with the shared diagnostics format. With json, stdout carries only the document, so anything the compiler
    // logs while working goes to stderr.
    public static async Task<int> CompileAndReport(DriverSettings settings)
    {
        var json = string.Equals(settings.ErrorFormat, "json", StringComparison.OrdinalIgnoreCase);
        var stdout = Console.Out;

        List<CompilationMessage> messages;
        try
        {
            if (json)
            {
                Console.SetOut(Console.Error);
            }

            try
            {
                var driver = Driver.Create(settings);
                await driver.Compile();
                messages = driver.Messages;
            }
            catch (Exception exception)
            {
                messages =
                [
                    new CompilationMessage
                    {
                        Code = "MYL0001",
                        Severity = CompilationMessageSeverity.Error,
                        Text = $"{exception.GetType().Name}: {exception.Message}",
                        Document = settings.Sources.FirstOrDefault()
                    }
                ];
            }
        }
        finally
        {
            Console.SetOut(stdout);
        }

        if (json)
        {
            await Console.Out.WriteLineAsync(DiagnosticJson.Serialize(messages));
        }
        else
        {
            foreach (var message in messages)
            {
                Console.Error.WriteLine($"{message.Severity}: {message}");
            }
        }

        return messages.Any(message => message.Severity == CompilationMessageSeverity.Error) ? 1 : 0;
    }
}
