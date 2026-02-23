using CommandLine;
using NodePackageGraph.Common;
using NodePackageGraph.Util;

namespace NodePackageGraph;

public static class Program
{
    static void Main(string[] args)
    {
        Parser
            .Default.ParseArguments<Args>(args)
            .WithParsed(args =>
            {
                var packages = PackageLockUtil.ReadLockFile(args.Path);
                GraphUtil.RenderGraph(packages);
            });
    }
}
