using System;
using System.IO;
using venkurt;

public class desuStuff
{
    private static void CopyDirectory(string sourceDir, string destDir)
    {
        if (!Directory.Exists(destDir))
            Directory.CreateDirectory(destDir);

        foreach (var file in Directory.GetFiles(sourceDir))
        {
            var destFile = Path.Combine(destDir, Path.GetFileName(file));
            File.Copy(file, destFile, overwrite: true);
        }

        foreach (var subDir in Directory.GetDirectories(sourceDir))
        {
            var destSubDir = Path.Combine(destDir, Path.GetFileName(subDir));
            CopyDirectory(subDir, destSubDir);
        }
    }
    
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

        var etcPath = Path.Combine(Directory.GetCurrentDirectory(), "Etc", "desuStuff");

        Builder.Patch(Path.Combine(etcPath, "phil.patch"), Builder.GetPath());
        
        // throw in fake deafen and downmix
        foreach (var plugin in new DirectoryInfo(etcPath).EnumerateDirectories())
        {
            CopyDirectory(plugin.FullName, Path.Combine(Builder.GetPath(), "src", "userplugins", plugin.Name));
        }
        
    }
}