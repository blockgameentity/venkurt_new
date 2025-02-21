// ReSharper disable RedundantUsingDirective
using System;
using System.IO;
using venkurt;
// ReSharper disable InconsistentNaming
// ReSharper disable UnusedType.Global

namespace venkurt.Modules;

public class d3sox
{
    public d3sox()
    {
        var folder = Path.Combine("random", new Random().Next().ToString());
        
        Git.Clone("https://github.com/D3SOX/Vencord.git", folder);

        foreach (var dir in new DirectoryInfo(Path.Combine(folder, "src", "plugins-extra"))
                     .EnumerateDirectories())
        {
            dir.MoveTo(Path.Combine(Builder.GetPath(), "src", "userplugins", dir.Name));
        }
    }
}