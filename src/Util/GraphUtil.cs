using DotNetGraph.Compilation;
using DotNetGraph.Core;
using DotNetGraph.Extensions;

public static class GraphUtil
{
    public static void RenderGraph(IEnumerable<Package> packages)
    {
        var graph = new DotGraph().WithIdentifier("Package-Lock Overview").Directed();

        Dictionary<string, DotNode> packageNodes = new Dictionary<string, DotNode>();

        System.Console.WriteLine("Start Packages");
        foreach (var package in packages)
        {
            var node = new DotNode().WithLabel(package.Name).WithIdentifier($"NODE-{package.GetHashCode()}");
            if (package.Dependencies.Count == 0)
            {
                node = node.WithShape(DotNodeShape.Box);
            }
            else
            {
                node = node.WithShape(DotNodeShape.Ellipse);
            }
            packageNodes.Add(package.Name, node);
            graph.Add(node);
        }

        System.Console.WriteLine("Start Edges");
        foreach (var package in packages)
        {
            foreach (var dependencie in package.Dependencies)
            {
                var node = new DotEdge()
                    .From(packageNodes[package.Name])
                    .To(packageNodes[dependencie]);
                graph.Add(node);
            }
        }
        System.Console.WriteLine("Start Render");
        Task.Run(async () =>
            {
                await using StringWriter writer = new StringWriter();
                CompilationContext context = new CompilationContext(
                    writer,
                    new CompilationOptions()
                );
                await graph.CompileAsync(context);

                var result = writer.GetStringBuilder().ToString();

                // Save it to a file
                File.WriteAllText("./graph.dot", result);
            })
            .Wait();
    }
}
