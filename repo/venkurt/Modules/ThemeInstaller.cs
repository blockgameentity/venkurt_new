// ReSharper disable RedundantUsingDirective
using System;
using System.IO;
using venkurt;
// ReSharper disable UnusedType.Global

namespace venkurt.Modules;

public class ThemeInstaller
{
    public ThemeInstaller()
    {
        var cssUrls = new[]
            { "https://raw.githubusercontent.com/tom22k/discord-css/main/Themes/SpotifyRedesignV2.css" };
        var themeFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Equicord",
            "themes");

        if (!Directory.Exists(themeFolder))
            Directory.CreateDirectory(themeFolder);
        
        foreach (var url in cssUrls)
        {
            Builder.DownloadFile(url,
                Path.Combine(themeFolder, url.Substring(url.LastIndexOf("/", StringComparison.Ordinal)+1)));
        }
    }
}