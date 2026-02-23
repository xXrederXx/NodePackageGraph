using System.Text.Json;
using NodePackageGraph.Common;

namespace NodePackageGraph.Util;

public static class PackageLockUtil
{
    public static void ReadLockFile(string path)
    {
        using FileStream stream = File.OpenRead(path);
        var decoded = JsonSerializer.Deserialize<JsonElement>(stream);
        var packages = decoded
            .GetProperty("packages")
            .EnumerateObject()
            .Select(x => Package.FromJsonProperty(x));
        System.Console.WriteLine(string.Join("\n", packages));
    }
}
