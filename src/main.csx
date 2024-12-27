#r "nuget: Microsoft.CodeAnalysis.CSharp.Scripting"
#r "nuget: Microsoft.CodeAnalysis.Scripting"

using System;
using System.IO;
using System.Linq;
using System.Reflection;

string modulesPath = Path.Combine("modules");

if (!Directory.Exists(modulesPath)) {
    Console.WriteLine($"The 'modules' folder does not exist at path: {modulesPath}");
    return;
}

var scriptFiles = Directory.GetFiles(modulesPath, "*.csx");
if (scriptFiles.Length == 0) {
    Console.WriteLine("No C# script (.csx) files found in the 'modules' folder.");
    return;
}

foreach (var scriptFile in scriptFiles) {
    Console.WriteLine($"Processing script: {Path.GetFileName(scriptFile)}");

    try {
        var scriptCode = File.ReadAllText(scriptFile);
        var assembly = CompileScript(scriptCode);

        if (assembly != null) {
            var type = assembly.GetTypes().FirstOrDefault(t => t.Name == Path.GetFileName(scriptFile).Replace(".csx", string.Empty));
            if (type != null) {
                Console.WriteLine($"Found class 'desuStuff' in {Path.GetFileName(scriptFile)}.");
                Activator.CreateInstance(type);
            } else {
                Console.WriteLine($"Class 'desuStuff' not found in {Path.GetFileName(scriptFile)}.");
            }
        } else {
            Console.WriteLine($"Failed to compile {Path.GetFileName(scriptFile)}.");
        }
    } catch (Exception ex) {
        Console.WriteLine($"Error processing script {Path.GetFileName(scriptFile)}: {ex.Message}");
    }
}

Console.WriteLine("All scripts processed.");

static Assembly CompileScript(string scriptCode) {
    try {
        var scriptOptions = Microsoft.CodeAnalysis.Scripting.ScriptOptions.Default
            .WithReferences(AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => !a.IsDynamic)
                .Select(a => a.Location))
            .WithImports("System", "System.IO", "System.Linq");

        var script = Microsoft.CodeAnalysis.CSharp.Scripting.CSharpScript.Create(scriptCode, scriptOptions);
        var compilation = script.GetCompilation();
        using
        var ms = new MemoryStream();
        var result = compilation.Emit(ms);

        if (!result.Success) {
            Console.WriteLine("Compilation errors:");
            foreach(var diagnostic in result.Diagnostics) {
                Console.WriteLine(diagnostic.ToString());
            }
            return null;
        }

        ms.Seek(0, SeekOrigin.Begin);
        return Assembly.Load(ms.ToArray());
    } catch (Exception ex) {
        Console.WriteLine($"Compilation error: {ex.Message}");
        return null;
    }
}