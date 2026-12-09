using System.Diagnostics;
using System.Text.Json;

namespace Kubuno.Cargo.MSBuild.Tasks.Tests.Sdk
{
    /// <summary>
    /// Kubuno.Rust.Sdk's KubunoCargoWorkspace.proj turns the space-separated CargoWorkspaceBuildArgs into one cargo
    /// argument per word (a ';'-joined list was escaped on its way through the MSBuild task and reached cargo as a
    /// single argument, so `--exclude A --exclude B` failed).
    /// </summary>
    public sealed class WorkspaceBuildArgsTests
    {
        private static string FindProj()
        {
            string? dir = AppContext.BaseDirectory;
            while (dir != null)
            {
                string candidate = Path.Combine(dir, "sdk", "Kubuno.Rust.Sdk", "Sdk", "KubunoCargoWorkspace.proj");
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                dir = Path.GetDirectoryName(dir);
            }

            throw new FileNotFoundException("KubunoCargoWorkspace.proj not found above " + AppContext.BaseDirectory);
        }

        private static string[] Evaluate(string args)
        {
            var info = new ProcessStartInfo("dotnet")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };
            info.ArgumentList.Add("msbuild");
            info.ArgumentList.Add(FindProj());
            info.ArgumentList.Add("-nologo");
            info.ArgumentList.Add("-getItem:_KubunoWorkspaceBuildArg");
            info.ArgumentList.Add("-p:CargoWorkspaceBuildArgs=" + args);
            using Process process = Process.Start(info)!;
            string output = process.StandardOutput.ReadToEnd();
            process.StandardError.ReadToEnd();
            process.WaitForExit();
            Assert.Equal(0, process.ExitCode);
            using JsonDocument json = JsonDocument.Parse(output);
            return json.RootElement.GetProperty("Items").GetProperty("_KubunoWorkspaceBuildArg")
                .EnumerateArray().Select(item => item.GetProperty("Identity").GetString()!).ToArray();
        }

        [Fact]
        public void A_space_separated_list_reaches_cargo_as_separate_arguments()
        {
            Assert.Equal(
                new[] { "--keep-going", "--exclude", "a-linux", "--exclude", "a-macos" },
                Evaluate("--exclude a-linux --exclude a-macos"));
        }

        [Fact]
        public void Extra_spaces_and_an_empty_list_add_no_empty_arguments()
        {
            Assert.Equal(new[] { "--keep-going", "--exclude", "x" }, Evaluate("  --exclude   x  "));
            Assert.Equal(new[] { "--keep-going" }, Evaluate(""));
        }
    }
}
