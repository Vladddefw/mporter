using System.Diagnostics.CodeAnalysis;

namespace EntityFramework.Models;

public class ImportHash
{
    public ImportHash(string name, string hash)
    {
        Name = name;
        Hash = hash;
    }

    public void UpdateHash(string hash)
    {
        Hash = hash;
    }

    public Guid Id { get; set; }

    public string Name { get; init; }

    public string Hash { get; private set; }

    public int Version { get; set; }
}