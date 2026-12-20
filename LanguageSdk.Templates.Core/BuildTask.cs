namespace LanguageSdk.Templates.Core;

using System.Linq;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

public abstract class BuildTask<T> : Task
    where T : DriverSettings, new()
{
    [System.ComponentModel.DataAnnotations.Required]
    public ITaskItem[] SourceFiles { get; set; } = [];

    [System.ComponentModel.DataAnnotations.Required]
    public string OutputPath { get; set; } = "";

    [System.ComponentModel.DataAnnotations.Required]
    public ITaskItem[] ReferencePaths { get; set; } = [];

    public ITaskItem[] EmbeddedResources { get; set; } = [];
    public ITaskItem[] Analyzers { get; set; } = [];

    public string OptimizeLevel { get; set; } = "";
    public bool DebugSymbols { get; set; }
    public string Configuration { get; set; } = "";
    public string Version { get; set; } = "";
    public string RootNamespace { get; set; } = "";
    public string OutputType { get; set; } = "";
    public string TargetFramework { get; set; } = "";
    public string LangVersion { get; set; } = "";
    public bool Documentation { get; set; }
    public bool EmitReference { get; set; }
    public bool TreatWarningsAsErrors { get; set; }
    public string WarningsAsErrors { get; set; } = "";
    public string NoWarn { get; set; } = "";

    public override bool Execute()
    {
        var settings = new T
        {
            OutputPath = OutputPath,
            RootNamespace = RootNamespace,
            Sources = SourceFiles.Select(_ => _.ItemSpec).ToArray(),
            EmbeddedResources = EmbeddedResources.Select(_ => _.ItemSpec).ToArray(),
            DebugSymbols = DebugSymbols,
            IsDebug = Configuration == "Debug",
            Documentation = Documentation,
            EmitReference = EmitReference,
            TreatWarningsAsErrors = TreatWarningsAsErrors,
            WarningsAsErrors = [WarningsAsErrors],
            NoWarn = [NoWarn],
            Analyzers = Analyzers.Select(_ => _.ItemSpec).ToArray()
        };

        if (!string.IsNullOrWhiteSpace(OptimizeLevel))
        {
            settings.OptimizeLevel = OptimizeLevel;
        }

        if (!string.IsNullOrWhiteSpace(Version))
        {
            settings.Version = Version;
        }

        if (!string.IsNullOrWhiteSpace(OutputType))
        {
            settings.OutputType = OutputType;
        }

        if (!string.IsNullOrWhiteSpace(TargetFramework))
        {
            settings.TargetFramework = TargetFramework;
        }

        if (!string.IsNullOrWhiteSpace(LangVersion))
        {
            settings.LangVersion = LangVersion;
        }

        return Execute(settings);
    }

    protected abstract bool Execute(T settings);
}