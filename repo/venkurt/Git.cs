using LibGit2Sharp;

namespace venkurt;

public static class Git
{
    public static void Clone(string url, string dirName)
    {
        Repository.Clone(url, Path.Combine(Directory.GetCurrentDirectory(), dirName));
    }

    public static void Pull(string repoPath, string remoteName = "origin", string branchName = "main")
    {
        try
        {
            using var repo = new Repository(repoPath);

            // Ensure the current branch is checked out
            var currentBranch = repo.Head;
            if (currentBranch.FriendlyName != branchName)
            {
                Console.WriteLine($"Switching to branch {branchName}...");
                Commands.Checkout(repo, branchName);
            }

            // Fetch the latest changes from the remote
            Console.WriteLine("Fetching changes from remote...");
            var remote = repo.Network.Remotes[remoteName];
            var refspecs = new[] { $"+refs/heads/{branchName}:refs/remotes/{remoteName}/{branchName}" };
            repo.Network.Fetch(remote.Name, refspecs);

            var remoteBranch = repo.Branches[$"{remoteName}/{branchName}"];
            var signature = new Signature(new Identity("Your Name", "youremail@example.com"), DateTimeOffset.Now);
            var mergeResult = repo.Merge(remoteBranch, signature, new MergeOptions());

            // Check merge result
            if (mergeResult.Status == MergeStatus.Conflicts)
            {
                Console.WriteLine("Merge conflicts detected.");
                // You can handle conflicts here, depending on your use case.
            }
            else
            {
                Console.WriteLine("Pull successful! The changes have been merged.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during git pull: {ex.Message}");
        }
    }
}