using System;
using System.IO;
using venkurt;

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