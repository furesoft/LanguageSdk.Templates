using Cilica;
using Cilica.AsmIO;
using Cilica.IR;
using LanguageSdk.Templates.Core;
using System.Reflection;
using System.Runtime.Versioning;
using System.Text.RegularExpressions;

namespace MyLanguageC;

public class Driver
{
    public DriverSettings Settings { get; private init; } = new();
    public required Cilica.Compilation Compilation { get; set; }
    public required ModuleResolver ModuleResolver { get; init; }

    public Optimizer Optimizer { get; set; } = null!;
    public List<CompilationMessage> Messages { get; set; } = [];
    public bool HasErrors => Messages.Any(message => message.Severity == CompilationMessageSeverity.Error);

    public static Driver Create(DriverSettings settings)
    {
        var moduleResolver = new ModuleResolver();
        moduleResolver.AddTrustedSearchPaths();

        // Referenced libraries are loaded first, so their types resolve during compilation.
        foreach (var reference in settings.References ?? [])
        {
            moduleResolver.Load(reference);
        }

        var version = ParseVersion(settings.Version);
        var module = moduleResolver.Create(settings.RootNamespace ?? "", version);
        // The emitted assembly otherwise has an empty name, which the runtime rejects.
        module.AsmName = new AssemblyName(
            string.IsNullOrWhiteSpace(settings.RootNamespace) ? "MyLanguage.Output" : settings.RootNamespace)
        {
            Version = version
        };
        SetTargetFrameworkAttribute(module, moduleResolver, settings.TargetFramework);

        // Resources given on the command line are embedded under their file name.
        foreach (var resource in settings.EmbeddedResources ?? [])
        {
            module.CreateEmbeddedResource(Path.GetFileName(resource), File.ReadAllBytes(resource));
        }

        var compilation = new Cilica.Compilation(module, new ConsoleLogger(), new CompilationSettings());
        var optimizer = new Optimizer();

        // The optimizer knows its passes only after the defaults are defined.
        optimizer.DefineDefaults();
        optimizer.CreatePassManager(compilation, settings);

        return new Driver
        {
            Compilation = compilation,
            Settings = settings,
            Optimizer = optimizer,
            ModuleResolver = moduleResolver
        };
    }

    private static Version ParseVersion(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return new Version(1, 0);
        }

        return Version.TryParse(text, out var version) ? version : new Version(1, 0);
    }

    private const string DefaultFrameworkName = ".NETCoreApp,Version=v11.0";

    private static void SetTargetFrameworkAttribute(ModuleDef module, ModuleResolver moduleResolver, string? moniker)
    {
        var frameworkName = FrameworkName(moniker);
        var constructor = moduleResolver.Import(typeof(TargetFrameworkAttribute))
            .FindMethod(".ctor", new MethodSig(default, [PrimType.String]));
        var attribute = new CustomAttrib(constructor, [frameworkName]);

        module.GetCustomAttribs(true).Add(attribute);
    }

    // The name the runtime reads from TargetFrameworkAttribute. A moniker such as net11.0 becomes
    // .NETCoreApp,Version=v11.0; without a known moniker, the default of the compiler is kept.
    private static string FrameworkName(string? moniker)
    {
        if (string.IsNullOrWhiteSpace(moniker))
        {
            return DefaultFrameworkName;
        }

        var match = Regex.Match(moniker.Trim(), @"^net(\d+\.\d+)$");
        return match.Success ? $".NETCoreApp,Version=v{match.Groups[1].Value}" : DefaultFrameworkName;
    }

    public async Task Compile()
    {
        try
        {
            // ToDo: implement compilation
            await Task.CompletedTask;
        }
        catch (Exception exception)
        {
            var source = Settings.Sources?.FirstOrDefault();
            Messages.Add(new CompilationMessage
            {
                Code = "MYL0001",
                Severity = CompilationMessageSeverity.Error,
                Text = $"{exception.GetType().Name}: {exception.Message}",
                Document = source
            });
        }

        DiagnosticPolicy.Apply(Settings, Messages);
    }
}