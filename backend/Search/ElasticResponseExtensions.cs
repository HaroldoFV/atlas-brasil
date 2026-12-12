using Elastic.Transport.Products.Elasticsearch;

namespace Atlas.Api.Search;

internal sealed class SearchUnavailableException(string message, Exception? cause) : Exception(message, cause);

internal static class ElasticResponseExtensions
{
    public static void EnsureAvailable(this ElasticsearchResponse response)
    {
        if (!response.IsValidResponse)
            throw new SearchUnavailableException(response.ElasticsearchServerError?.Error?.Reason
                ?? "O Elasticsearch não respondeu à operação.", response.ApiCallDetails?.OriginalException);
    }
}
