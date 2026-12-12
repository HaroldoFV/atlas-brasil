using Atlas.Api.Search;

namespace Atlas.Api.Endpoints;

internal static class SearchEndpoints
{
    private const int MaxQueryLength = 120;

    public static void MapSearchEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var api = endpoints.MapGroup("/api");
        api.AddEndpointFilter(async (context, next) =>
            ReadQuery(context.HttpContext).Length > MaxQueryLength
                ? Results.BadRequest(new { error = $"Use até {MaxQueryLength} caracteres." })
                : await next(context));

        api.MapGet("/suggest", (HttpContext http, DestinationSearch search, CancellationToken ct) =>
            search.SuggestAsync(ReadQuery(http), ct));
        api.MapGet("/search", (HttpContext http, DestinationSearch search, CancellationToken ct) =>
            search.SearchAsync(ReadQuery(http), ct));
        api.MapGet("/featured", (DestinationSearch search, CancellationToken ct) => search.FeaturedAsync(ct));
    }

    private static string ReadQuery(HttpContext context) => context.Request.Query["q"].FirstOrDefault()?.Trim() ?? "";
}
