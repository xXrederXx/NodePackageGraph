using CommandLine;

namespace NodePackageGraph.Common;

public class Args
{
    [Option('p', "path", Required = true, HelpText = "The path to the package-lock.json")]
    public string Path { get; init; } = string.Empty;
}
