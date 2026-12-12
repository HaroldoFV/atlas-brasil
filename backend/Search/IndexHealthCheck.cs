using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Cluster;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using ElasticHealth = Elastic.Clients.Elasticsearch.HealthStatus;

namespace Atlas.Api.Search;

internal sealed class IndexHealthCheck(ElasticsearchClient elastic, IndexTarget index) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken ct)
    {
        var response = await elastic.Cluster.HealthAsync(new HealthRequest(index.Name), ct);
        return response.IsValidResponse && !response.TimedOut && response.Status is ElasticHealth.Green or ElasticHealth.Yellow
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("Índice indisponível.");
    }
}
