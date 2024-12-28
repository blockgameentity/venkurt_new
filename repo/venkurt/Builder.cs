using System.Diagnostics;
using System.IO;
using LibGit2Sharp;

namespace venkurt;

public static class Builder
{
    private static ProcessStartInfo? _psi;
    public static string GetPath()
    {
        return Path.Combine(Directory.GetCurrentDirectory(), "equicord");
    }

    public static void InitBun()
    {
        _psi = new ProcessStartInfo
        {
            FileName = "bun",
            Arguments = "i",
            WorkingDirectory = GetPath()
        };
    }

    public static void Install()
    {
        _psi.Arguments = "i";
        Process.Start(_psi)?.WaitForExit();
    }

    public static void Build()
    {
        _psi.Arguments = "run build";
        Process.Start(_psi)?.WaitForExit();
    }

    public static void Inject()
    {
        _psi.Arguments = "run inject";
        Process.Start(_psi)?.WaitForExit();
    }

    public static void Patch(string patchFile, string dirName)
    {
        using var repo = new Repository(dirName);
        repo.ApplyPatchFile(patchFile);
    }
    
    public static void DownloadFile(string fileUrl, string filePath)
    {
        using var client = new HttpClient();
        var response = client.GetAsync(fileUrl).Result;

        response.EnsureSuccessStatusCode();

        var fileBytes = response.Content.ReadAsByteArrayAsync().Result;

        File.WriteAllBytes(filePath, fileBytes);
    }
}