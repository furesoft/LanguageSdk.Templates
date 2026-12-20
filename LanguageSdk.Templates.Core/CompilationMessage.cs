namespace LanguageSdk.Templates.Core;

public class CompilationMessage
{
    public string? Code { get; set; }
    public CompilationMessageSeverity Severity { get; set; }
    public string Text { get; set; } = "";
    public string? Document { get; set; }
    public int? Line { get; set; }
    public int? Column { get; set; }
    public int? EndLine { get; set; }
    public int? EndColumn { get; set; }

    public override string ToString()
    {
        if (string.IsNullOrEmpty(Document))
        {
            return Text;
        }

        var location = Line is null ? Document : $"{Document}({Line},{Column})";
        return $"{location}: {Text}";
    }
}
