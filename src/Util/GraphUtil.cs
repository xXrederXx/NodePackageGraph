using DotNetGraph.Compilation;
using DotNetGraph.Core;
using DotNetGraph.Extensions;

public static class GraphUtil
{
    public static void RenderGraph(IEnumerable<Package> packages)
    {
        DotGraph graph = GraphGenerator();
        Dictionary<string, DotNode> packageNodes = GenerateNodes(packages, graph);
        GenerateEdges(packages, graph, packageNodes);
        RenderToFile(graph);
    }

    private static DotGraph GraphGenerator()
    {
        var graph = new DotGraph().WithIdentifier("Package-Lock Overview").Directed();
        graph.WithAttribute("rankdir", "\"LR\"");
        graph.WithAttribute("splines", "\"true\""); // curved edges
        graph.WithAttribute("concentrate", "\"true\""); // merge parallel edges
        graph.WithAttribute("overlap", "\"false\"");
        graph.WithAttribute("ranksep", "\"1.2\"");
        return graph;
    }

    private static void RenderToFile(DotGraph graph)
    {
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

    private static void GenerateEdges(
        IEnumerable<Package> packages,
        DotGraph graph,
        Dictionary<string, DotNode> packageNodes
    )
    {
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
    }

    private static Dictionary<string, DotNode> GenerateNodes(
        IEnumerable<Package> packages,
        DotGraph graph
    )
    {
        Dictionary<string, DotNode> packageNodes = new Dictionary<string, DotNode>();
        foreach (var package in packages)
        {
            var node = new DotNode()
                .WithLabel(package.Name)
                .WithIdentifier($"NODE-{package.GetHashCode()}")
                .WithStyle(DotNodeStyle.Filled)
                .WithFillColor(package.Dependencies.Count == 0 ? "lightgray" : "lightblue");

            packageNodes.Add(package.Name, node);
            graph.Add(node);
        }
        return packageNodes;
    }
}
