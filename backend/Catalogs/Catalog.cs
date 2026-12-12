using System.Text.Json;
using Atlas.Api.Search;

namespace Atlas.Api.Catalogs;

internal sealed record CatalogEntry : Destination
{
    public required string[] Aliases { get; init; }
    public required int Weight { get; init; }
    public CompletionInput? Suggest { get; init; }
}

internal sealed record CompletionInput(string[] Input, int Weight);

internal sealed record Catalog(IReadOnlyList<CatalogEntry> Entries)
{
    public static async Task<Catalog> LoadAsync(string path)
    {
        await using var file = File.OpenRead(path);
        var entries = await JsonSerializer.DeserializeAsync<CatalogEntry[]>(file, JsonSerializerOptions.Web);
        if (entries is not { Length: > 0 })
            throw new InvalidDataException("O catálogo deve conter pelo menos um destino.");

        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in entries)
        {
            if (entry is null || string.IsNullOrWhiteSpace(entry.Id) || !ids.Add(entry.Id))
                throw new InvalidDataException("O catálogo precisa de destinos com IDs preenchidos e únicos.");

            string[] requiredFields = [entry.Name, entry.State, entry.Uf, entry.Region, entry.Category, entry.Summary, entry.Detail];
            if (entry.Weight <= 0 || requiredFields.Any(string.IsNullOrWhiteSpace) || entry.Aliases is null
                || entry.Aliases.Any(string.IsNullOrWhiteSpace) || (entry.Image is not null && string.IsNullOrWhiteSpace(entry.Image)))
                throw new InvalidDataException($"Corrija os campos, os apelidos ou o peso do destino '{entry.Id}'.");
        }

        return new Catalog(entries);
    }
}
