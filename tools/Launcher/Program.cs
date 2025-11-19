using System.Diagnostics;

static class Program
{
    static async Task<int> Main(string[] args)
    {
        Console.WriteLine("Launcher: starting backend and frontend...");

        var repoRoot = FindRepoRoot();
        if (repoRoot == null)
        {
            Console.WriteLine("Could not find repository root (looking for 'backend' and 'frontend' folders). Run launcher from repository tree.");
            return 1;
        }

        var backendProj = Path.Combine(repoRoot, "backend", "NauticalRouteApi.csproj");
        var frontendDir = Path.Combine(repoRoot, "frontend");

        if (!File.Exists(backendProj))
        {
            Console.WriteLine($"Backend project not found at {backendProj}");
            return 1;
        }

        var backendProcess = StartProcess("dotnet", $"run --project \"{backendProj}\" --urls http://localhost:5000", repoRoot);

        var frontendCommand = "npx";
        var frontendArgs = "-p @angular/cli ng serve --open --port 4200";
        var frontendProcess = StartProcess(frontendCommand, frontendArgs, frontendDir);

        Console.CancelKeyPress += (s, e) =>
        {
            e.Cancel = true;
            Console.WriteLine("Shutting down child processes...");
            TryKill(backendProcess);
            TryKill(frontendProcess);
        };

        // Forward output asynchronously
        var tasks = new List<Task>();
        if (backendProcess != null)
        {
            tasks.Add(ForwardOutputAsync(backendProcess, "[backend] "));
        }
        if (frontendProcess != null)
        {
            tasks.Add(ForwardOutputAsync(frontendProcess, "[frontend] "));
        }

        Console.WriteLine("Press Ctrl+C to stop.");
        await Task.WhenAll(tasks);

        return 0;
    }

    static string? FindRepoRoot()
    {
        var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
        for (int i = 0; i < 6 && dir != null; i++)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "backend")) && Directory.Exists(Path.Combine(dir.FullName, "frontend")))
                return dir.FullName;
            dir = dir.Parent;
        }
        return null;
    }

    static Process? StartProcess(string fileName, string args, string workingDirectory)
    {
        try
        {
            var psi = new ProcessStartInfo(fileName, args)
            {
                WorkingDirectory = workingDirectory,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                RedirectStandardInput = false,
                CreateNoWindow = true
            };

            var p = Process.Start(psi);
            if (p == null)
            {
                Console.WriteLine($"Failed to start process: {fileName} {args}");
                return null;
            }
            return p;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error starting process {fileName}: {ex.Message}");
            return null;
        }
    }

    static async Task ForwardOutputAsync(Process? p, string prefix)
    {
        if (p == null) return;
        var stdout = p.StandardOutput;
        var stderr = p.StandardError;

        var t1 = Task.Run(async () =>
        {
            string? line;
            while ((line = await stdout.ReadLineAsync()) != null)
            {
                Console.WriteLine(prefix + line);
            }
        });

        var t2 = Task.Run(async () =>
        {
            string? line;
            while ((line = await stderr.ReadLineAsync()) != null)
            {
                Console.WriteLine(prefix + line);
            }
        });

        await Task.WhenAll(t1, t2);
    }

    static void TryKill(Process? p)
    {
        try
        {
            if (p == null || p.HasExited) return;
            p.Kill(true);
        }
        catch { }
    }
}
