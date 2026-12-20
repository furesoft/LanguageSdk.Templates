using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LanguageSdk.Templates.Core;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;
using MyLanguageC;

namespace MyLanguage.Build.Tasks;

public class MyLanguageBuildTask : LanguageSdk.Templates.Core.BuildTask<DriverSettings>
{
    // Analyzer assemblies from NuGet packages, as the SDK resolved them. Only the ones in the mylanguage
    // folder are kept; analyzers of other languages do not describe MyLanguage code.
    public ITaskItem[] ResolvedAnalyzers { get; set; } = [];

    protected override bool Execute(DriverSettings settings)
    {
        settings.Analyzers = [.. settings.Analyzers ?? [], .. PackageAnalyzers()];

        // The resources carry their logical name as metadata; they are added below, not from the plain paths.
        settings.EmbeddedResources = [];
        var driver = Driver.Create(settings);

        // Referenced libraries must be loaded before compilation. The runtime's targeting-pack reference
        // assemblies are skipped: the compiler resolves the runtime through its trusted search paths, and
        // loading the reference assemblies would shadow the primitive types Cilica writes into attributes.
        foreach (var reference in ReferencePaths)
        {
            if (IsFrameworkReference(reference.ItemSpec))
            {
                continue;
            }

            driver.ModuleResolver.Load(reference.ItemSpec);
        }

        foreach (var er in EmbeddedResources)
        {
            var name = er.GetMetadata("LogicalName");
            if (string.IsNullOrEmpty(name))
            {
                name = er.GetMetadata("ManifestResourceName");
            }

            if (string.IsNullOrEmpty(name))
            {
                name = Path.GetFileName(er.ItemSpec);
            }

            try
            {
                driver.Compilation.Module.CreateEmbeddedResource(name, File.ReadAllBytes(er.ItemSpec));
            }
            catch (Exception ex)
            {
                Log.LogError(null, null, null, null, 0, 0, 0, 0,
                    $"Cannot embed resource '{er.ItemSpec}': {ex.Message}");
                return false;
            }
        }

        // Compile is async. Block here so the task reports only after the output is written.
        // A compiler crash on invalid input is reported as a build error, not an unhandled exception.
        try
        {
            driver.Compile().GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            string[] sources = SourceFiles is null ? [] : SourceFiles.Select(s => s.ItemSpec).ToArray();
            var file = sources.Length == 1 ? sources[0] : string.Empty;
            Log.LogError(null, null, null, file, 0, 0, 0, 0,
                $"Compilation failed: {ex.GetType().Name}: {ex.Message}\n{ex.StackTrace}");
            return false;
        }

        foreach (var message in driver.Messages)
        {
            var file = message.Document ?? string.Empty;
            var line = message.Line ?? 0;
            var column = message.Column ?? 0;
            var endLine = message.EndLine ?? line;
            var endColumn = message.EndColumn ?? column;

            switch (message.Severity)
            {
                case CompilationMessageSeverity.Error:
                    Log.LogError(null, null, null, file, line, column, endLine, endColumn, message.Text);
                    break;
                case CompilationMessageSeverity.Warning:
                    Log.LogWarning(null, null, null, file, line, column, endLine, endColumn, message.Text);
                    break;
            }
        }

        // MSBuild treats a task that returns true as success, so report failure when errors were logged.
        return !Log.HasLoggedErrors;
    }

    private static bool IsFrameworkReference(string path)
    {
        var normalized = path.Replace('\\', '/');

        return normalized.Contains("/packs/Microsoft.NETCore.App.Ref/", StringComparison.OrdinalIgnoreCase)
               || normalized.Contains("/packs/Microsoft.WindowsDesktop.App.Ref/", StringComparison.OrdinalIgnoreCase)
               || normalized.Contains("/packs/Microsoft.AspNetCore.App.Ref/", StringComparison.OrdinalIgnoreCase);
    }

    // The analyzers a package ships for MyLanguage sit in the analyzers/mylanguage folder of the package.
    private IEnumerable<string> PackageAnalyzers() =>
        ResolvedAnalyzers.Select(item => item.ItemSpec)
            .Where(path => path.Replace('\\', '/').Contains("/analyzers/mylanguage/", StringComparison.OrdinalIgnoreCase));
}