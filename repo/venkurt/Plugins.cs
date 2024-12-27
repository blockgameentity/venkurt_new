using System;
using System.IO;
using System.Linq;
using System.Reflection;

namespace venkurt;

public class Plugins
{
    public static void Load()
    {
        var modulesPath = Path.Combine("modules");

        if (!Directory.Exists(modulesPath)) {
            Console.WriteLine($"The 'modules' folder does not exist at path: {modulesPath}");
            return;
        }

        var dllFiles = Directory.GetFiles(modulesPath, "*.dll");
        if (dllFiles.Length == 0) {
            Console.WriteLine("No DLL files found in the 'modules' folder.");
            return;
        }

        foreach (var dllFile in dllFiles) {
            Console.WriteLine($"Processing DLL: {Path.GetFileName(dllFile)}");

            //try {
            // Load the DLL assembly
            var assembly = Assembly.LoadFrom(dllFile);
            if (assembly == null) {
                Console.WriteLine($"Failed to load assembly: {Path.GetFileName(dllFile)}");
                continue;
            }

            // Get the type you're looking for (e.g., desuStuff)
            var typeName = Path.GetFileNameWithoutExtension(dllFile); // Assuming the class name is the same as the DLL name
            var type = assembly.GetTypes().FirstOrDefault(t => t.Name == typeName);

            if (type != null) {
                Console.WriteLine($"Found class '{typeName}' in {Path.GetFileName(dllFile)}.");
                Activator.CreateInstance(type);
            } else {
                Console.WriteLine($"Class '{typeName}' not found in {Path.GetFileName(dllFile)}.");
            }
            /*} catch (Exception ex) {
                Console.WriteLine($"Error processing DLL {Path.GetFileName(dllFile)}: {ex.Message}");
            }*/
        }

        Console.WriteLine("All DLLs processed.");
    }
}