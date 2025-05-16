// ReSharper disable RedundantUsingDirective
using System;
using System.IO;
using venkurt;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
// ReSharper disable UnusedType.Global

namespace venkurt.Modules;

#pragma warning disable CA1050
public class desuStuff
#pragma warning restore CA1050
{
    public desuStuff()
    {
        var etcPath = Path.Combine(Directory.GetCurrentDirectory(), "Etc", GetType().Name);

        foreach (var plugin in new DirectoryInfo(etcPath).EnumerateDirectories())
            Utils.CopyDirectory(plugin.FullName, Path.Combine(Builder.GetPath(), "src", "userplugins", plugin.Name));
    }
}