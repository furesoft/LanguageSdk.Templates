using CommandLine;

namespace LanguageSdk.Templates.Core;

public class DriverSettings
{
    [Option("debug-symbols", Required = false, HelpText = "Enable debug symbols.")]
    public bool DebugSymbols { get; set; }

    [Option("is-debug", Required = false, HelpText = "Specify if in debug mode.")]
    public bool IsDebug { get; set; }

    public bool ShouldOptimize => !string.Equals(OptimizeLevel, "O0", StringComparison.OrdinalIgnoreCase);

    [Value(0, MetaName = "sources", HelpText = "Input source files.", Required = true)]
    public IEnumerable<string> Sources { get; set; } = new List<string>();

    [Option("output-path", Default = "compiled.dll", HelpText = "Output path for the compiled file.")]
    public string OutputPath { get; set; } = "compiled.dll";

    [Option("root-namespace", Default = "", HelpText = "Root namespace for the project.")]
    public string RootNamespace { get; set; } = "";

    [Option("version", Default = "1.0", HelpText = "Version of the project.")]
    public string Version { get; set; } = "1.0";

    [Option('o', "olevel", Default = "O0", HelpText = "Optimization level.")]
    public string OptimizeLevel { get; set; } = "O0";

    [Option('r', "resource")]
    public IEnumerable<string> EmbeddedResources { get; set; } = [];

    [Option("reference", Separator = ';', HelpText = "Compiled assembly to reference.")]
    public IEnumerable<string>? References { get; set; } = new List<string>();

    [Option("analyzer", Separator = ';', HelpText = "Assembly with diagnostic analyzers to run.")]
    public IEnumerable<string>? Analyzers { get; set; } = new List<string>();

    [Option("target-framework", Default = "net11.0", HelpText = "Target framework of the output, for example net11.0.")]
    public string TargetFramework { get; set; } = "net11.0";

    [Option("lang-version", Default = "latest", HelpText = "Language version: latest, experimental, or a number.")]
    public string LangVersion { get; set; } = "latest";

    [Option("output-type", Default = "Exe", HelpText = "Output type: Exe or Library.")]
    public string OutputType { get; set; } = "Exe";

    [Option("library", HelpText = "Compile as a library, same as --output-type Library.")]
    public bool Library { get; set; }

    [Option("documentation", HelpText = "Write the documentation comments to an XML file next to the assembly.")]
    public bool Documentation { get; set; }

    [Option("emit-ref", HelpText = "Also write a reference assembly with the public API and no implementation.")]
    public bool EmitReference { get; set; }

    [Option("error-format", Default = "text", HelpText = "Diagnostic format: text or json.")]
    public string ErrorFormat { get; set; } = "text";

    public bool CheckOnly { get; set; }

    [Option("treat-warnings-as-errors", HelpText = "Report every warning as an error.")]
    public bool TreatWarningsAsErrors { get; set; }

    [Option("warn-as-error", Separator = ';', HelpText = "Warning IDs to report as errors.")]
    public IEnumerable<string>? WarningsAsErrors { get; set; } = new List<string>();

    [Option("nowarn", Separator = ';', HelpText = "Warning IDs to suppress.")]
    public IEnumerable<string>? NoWarn { get; set; } = new List<string>();

    public bool IsLibrary => Library || string.Equals(OutputType, "Library", StringComparison.OrdinalIgnoreCase);
}