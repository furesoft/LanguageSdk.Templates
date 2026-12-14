using Cilica;
using Cilica.AsmIO;
using Silverfly.Text;
using LanguageSdk.Templates.Core;

namespace MyLanguageC;

public class Driver
{
    public DriverSettings Settings { get; set; } = new();
    public required Cilica.Compilation Compilation { get; set; }

    public Optimizer Optimizer { get; set; }

    public static Driver Create(DriverSettings settings)
    {
        var moduleResolver = new ModuleResolver();
        moduleResolver.AddTrustedSearchPaths();

        var module = moduleResolver.Create(settings.RootNamespace, Version.Parse(settings.Version));

        var compilation = new Cilica.Compilation(module, new ConsoleLogger(), new CompilationSettings());
        var optimizer = new Optimizer();

        // The optimizer knows its passes only after the defaults are defined.
        optimizer.DefineDefaults();
        optimizer.CreatePassManager(compilation, settings);

        return new Driver
        {
            Compilation = compilation,
            Settings = settings,
            Optimizer = optimizer
        };
    }

    public SourceDocument[] Compile()
    {

        // ToDo: implement compilation
        return [];
    }
}