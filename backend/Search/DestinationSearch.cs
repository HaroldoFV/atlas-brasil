using Atlas.Api.Catalogs;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Core.Search;
using Elastic.Clients.Elasticsearch.QueryDsl;

namespace Atlas.Api.Search;

internal sealed class DestinationSearch(ElasticsearchClient elastic, Catalog catalog, IndexTarget index)
{
    private const string SuggesterName = "destinos";
    private const int SuggestionLimit = 6;
    private const int CompletionCandidateLimit = 36;
    private const int FeaturedLimit = 3;
    private static readonly string[] PrefixFields = ["name^5", "aliases^3", "category^2", "state^2", "uf", "region"];
    private static readonly SourceFilter ResultFields = new()
    {
        Includes = Fields.FromStrings(["name", "state", "uf", "category", "region", "summary", "detail", "image"])
    };
    private static readonly SourceFilter SuggestionFields = new()
    {
        Includes = Fields.FromStrings(["name", "state", "uf", "category"])
    };

    public async Task<Suggestion[]> SuggestAsync(string prefix, CancellationToken ct)
    {
        if (prefix.Length == 0) return [];
        var response = await elastic.SearchAsync<Suggestion>(new SearchRequest(index.Name)
        {
            Size = 0,
            TrackTotalHits = false,
            AllowPartialSearchResults = false,
            Source = SuggestionFields,
            Suggest = new Suggester
            {
                Suggesters = new Dictionary<string, FieldSuggester>
                {
                    [SuggesterName] = new() { Prefix = prefix, Completion = new("suggest") { Size = CompletionCandidateLimit } }
                }
            }
        }, ct);
        response.EnsureAvailable();
        if (response.Suggest?.TryGetValue(SuggesterName, out var suggestions) != true) return [];

        return suggestions.OfType<CompletionSuggest<Suggestion>>()
            .SelectMany(group => group.Options)
            .DistinctBy(option => option.Id)
            .Take(SuggestionLimit)
            .Select(option => option.Source! with { Id = option.Id })
            .ToArray();
    }

    public Task<Destination[]> SearchAsync(string text, CancellationToken ct) =>
        ExecuteAsync(BuildQuery(text), catalog.Entries.Count, text.Length > 0, ct);

    public Task<Destination[]> FeaturedAsync(CancellationToken ct) =>
        ExecuteAsync(new ExistsQuery("image"), FeaturedLimit, false, ct);

    private async Task<Destination[]> ExecuteAsync(Query query, int size, bool rankByScore, CancellationToken ct)
    {
        var weightSort = new SortOptions { Field = new FieldSort("weight") { Order = SortOrder.Desc } };
        var response = await elastic.SearchAsync<Destination>(new SearchRequest(index.Name)
        {
            Query = query,
            Source = ResultFields,
            TrackTotalHits = false,
            AllowPartialSearchResults = false,
            Size = size,
            Sort = rankByScore ? [new SortOptions { Score = new() { Order = SortOrder.Desc } }, weightSort] : [weightSort]
        }, ct);
        response.EnsureAvailable();
        return response.Hits.Select(hit => hit.Source! with { Id = hit.Id }).ToArray();
    }

    private static Query BuildQuery(string text)
    {
        if (text.Length == 0) return new MatchAllQuery();
        return new BoolQuery
        {
            MinimumShouldMatch = 1,
            Should = [
                new MultiMatchQuery(text)
                {
                    Type = TextQueryType.CrossFields, Operator = Operator.And,
                    Fields = Fields.FromStrings([.. PrefixFields, "summary"])
                },
                new MultiMatchQuery(text)
                {
                    Type = TextQueryType.PhrasePrefix, Fields = Fields.FromStrings(PrefixFields)
                }
            ]
        };
    }
}
