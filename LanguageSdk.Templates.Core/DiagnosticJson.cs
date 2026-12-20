using System.Text.Json;
using System.Text.Json.Serialization;

namespace LanguageSdk.Templates.Core;

// The machine-readable diagnostics with --error-format json: one document with a schema version and the
// list of diagnostics. Positions are 1-based and ends are exclusive.
public static class DiagnosticJson
{
    public const int SchemaVersion = 1;

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static string Serialize(IEnumerable<CompilationMessage> messages)
    {
        var diagnostics = messages.Select(message => new
        {
            id = message.Code,
            severity = message.Severity.ToString().ToLowerInvariant(),
            text = message.Text,
            file = message.Document,
            line = message.Line,
            column = message.Column,
            endLine = message.EndLine,
            endColumn = message.EndColumn
        }).ToArray();

        return JsonSerializer.Serialize(new
        {
            schemaVersion = SchemaVersion,
            diagnostics
        }, Options);
    }
}
