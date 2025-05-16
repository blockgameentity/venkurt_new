using venkurt;

if (Directory.Exists("random"))
    DeleteDirectoryRecursively("random");

Builder.InitBun();

/*if (!Directory.Exists(Builder.GetPath()))
{*/
    //Directory.CreateDirectory(Builder.GetPath());

// temporary measure ig
if (Directory.Exists("equicord"))
    DeleteDirectoryRecursively("equicord");

    Git.Clone("https://github.com/equicord/equicord", Builder.GetPath());
/*}
else
    Git.Pull(Builder.GetPath());*/

Builder.Install();

Directory.CreateDirectory("random");

if (!Directory.Exists(Path.Combine(Builder.GetPath(), "src", "userplugins")))
    Directory.CreateDirectory(Path.Combine(Builder.GetPath(), "src", "userplugins"));

Plugins.Load();

Builder.Build();

Builder.Inject();
return;

void DeleteDirectoryRecursively(string dirPath)
{
    if (!Directory.Exists(dirPath)) return;
    
    foreach (var file in Directory.GetFiles(dirPath))
        DeleteReadOnlyFile(file);

    foreach (var subDir in Directory.GetDirectories(dirPath))
        DeleteDirectoryRecursively(subDir);

    Directory.Delete(dirPath);
}

void DeleteReadOnlyFile(string filePath)
{
    if (!File.Exists(filePath)) return;
    var attributes = File.GetAttributes(filePath);
    if ((attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
        File.SetAttributes(filePath, attributes & ~FileAttributes.ReadOnly);

    File.Delete(filePath);
}