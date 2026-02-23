using System.Text.Json;
using NodePackageGraph.Common;

namespace NodePackageGraph.Util;

public static class PackageLockUtil
{
    public static IEnumerable<Package> ReadLockFile(string path)
    {
        using FileStream stream = File.OpenRead(path);
        var decoded = JsonSerializer.Deserialize<JsonElement>(stream);
        return decoded
            .GetProperty("packages")
            .EnumerateObject()
            .Select(x => Package.FromJsonProperty(x));
    }
}
