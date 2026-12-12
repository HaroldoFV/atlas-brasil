using System.Text.Json.Serialization;

namespace Atlas.Api.Search;

internal record Suggestion
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }
    public required string Name { get; init; }
    public required string State { get; init; }
    public required string Uf { get; init; }
    public required string Category { get; init; }
}

internal record Destination : Suggestion
{
    public required string Region { get; init; }
    public required string Summary { get; init; }
    public required string Detail { get; init; }
    public string? Image { get; init; }
}
