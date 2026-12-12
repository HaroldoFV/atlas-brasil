using Elastic.Clients.Elasticsearch;
using Elastic.Transport;

namespace Atlas.Api.Search;

internal static class SearchServices
{
    public static void AddDestinationSearch(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.GetSection("Elasticsearch").Get<ElasticsearchOptions>() ?? new();
        var address = options.Url ?? configuration["ELASTIC_URL"] ?? "http://127.0.0.1:9200";
        if (!Uri.TryCreate(address, UriKind.Absolute, out var endpoint) || endpoint.Scheme is not ("http" or "https")
            || endpoint.UserInfo.Length != 0)
            throw new InvalidOperationException("Configure Elasticsearch__Url com uma URL HTTP ou HTTPS sem credenciais.");
        if (string.IsNullOrWhiteSpace(options.Index) || options.Index.IndexOfAny(['*', '?', ',', ' ']) >= 0 || options.Index.StartsWith('_'))
            throw new InvalidOperationException("Configure Elasticsearch__Index com o nome de um único índice dedicado.");
        if (options.Replicas < 0)
            throw new InvalidOperationException("Elasticsearch__Replicas deve ser maior ou igual a zero.");

        var settings = new ElasticsearchClientSettings(endpoint).RequestTimeout(TimeSpan.FromSeconds(8));
        if (!string.IsNullOrWhiteSpace(options.ApiKey))
        {
            if (endpoint.Scheme != Uri.UriSchemeHttps)
                throw new InvalidOperationException("Use HTTPS ao configurar Elasticsearch__ApiKey.");
            settings.Authentication(new ApiKey(options.ApiKey));
        }

        services.AddSingleton(new IndexTarget(options.Index, options.Replicas));
        services.AddSingleton(_ => new ElasticsearchClient(settings));
        services.AddHostedService<CatalogIndex>();
        services.AddSingleton<DestinationSearch>();
        services.AddHealthChecks().AddCheck<IndexHealthCheck>("elasticsearch", timeout: TimeSpan.FromSeconds(4));
    }

    private sealed class ElasticsearchOptions
    {
        public string? Url { get; init; }
        public string Index { get; init; } = "atlas-destinos-v1";
        public string? ApiKey { get; init; }
        public int Replicas { get; init; }
    }
}

internal sealed record IndexTarget(string Name, int Replicas);
