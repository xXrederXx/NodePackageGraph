using System.Text.Json;

public class Package : IEquatable<Package>
{
    public required string Name { get; init; }
    public required string Version { get; init; }
    public string License { get; init; } = string.Empty;
    public List<string> Dependencies { get; init; } = [];

    public static Package FromJsonProperty(JsonProperty prop)
    {
        return new Package()
        {
            Name = prop.Name.Replace("node_modules/", string.Empty),
            Version = prop.Value.TryGetProperty("version", out var version)
                ? version.GetString() ?? string.Empty
                : string.Empty,
            License = prop.Value.TryGetProperty("license", out var license)
                ? license.GetString() ?? string.Empty
                : string.Empty,
            Dependencies = prop.Value.TryGetProperty("dependencies", out var dependencies)
                ? dependencies.EnumerateObject().Select(x => x.Name).ToList()
                : [],
        };
    }

    public override string ToString()
    {
        return $"{Name} {Version} ({License}) [{string.Join(", ", Dependencies)}]";
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Name, Version, License, Dependencies);
    }

    public override bool Equals(object? obj)
    {
        return obj is Package package && Equals(package);
    }

    public bool Equals(Package? other)
    {
        if (other is null)
            return false;
        return this.Name == other.Name
            && this.Version == other.Version
            && this.License == other.Version
            && this.Dependencies == other.Dependencies;
    }
}
