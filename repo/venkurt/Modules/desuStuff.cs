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
        var folder2 = Path.Combine("random", new Random().Next().ToString());
        
        Git.Clone("https://github.com/Loukious/Vencord.git", folder2);

        var folders = new[] { "philsPluginLibrary", "betterMicrophone.desktop" };
        foreach (var folder in folders)
        {
            Directory.Move(Path.Combine(folder2, "src", "plugins", folder),
                Path.Combine(Builder.GetPath(), "src", "userplugins", folder));
        }

        var etcPath = Path.Combine(Directory.GetCurrentDirectory(), "Etc", GetType().Name);

        Builder.Patch(Path.Combine(etcPath, "phil.patch"), Builder.GetPath());
        
        // throw in fake deafen and downmix
        foreach (var plugin in new DirectoryInfo(etcPath).EnumerateDirectories())
            Utils.CopyDirectory(plugin.FullName, Path.Combine(Builder.GetPath(), "src", "userplugins", plugin.Name));
    }
}