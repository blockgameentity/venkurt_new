// ReSharper disable RedundantUsingDirective
using System;
using System.IO;
using venkurt;
// ReSharper disable InconsistentNaming
// ReSharper disable UnusedType.Global
#pragma warning disable CS8981 // The type name only contains lower-cased ascii characters. Such names may become reserved for the language.

namespace venkurt.Modules;

public class kyuuhachi
{
    public kyuuhachi()
    {
        var folder = Path.Combine("random", new Random().Next().ToString());
        
        Git.Clone("https://github.com/Kyuuhachi/VencordPlugins.git", folder);

        foreach (var dir in new DirectoryInfo(folder).EnumerateDirectories())
        {
            dir.MoveTo(Path.Combine(Builder.GetPath(), "src", "userplugins", dir.Name));
        }
    }
}