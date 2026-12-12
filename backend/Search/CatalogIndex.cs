using Atlas.Api.Catalogs;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Analysis;
using Elastic.Clients.Elasticsearch.Core.Bulk;
using Elastic.Clients.Elasticsearch.IndexManagement;
using Elastic.Clients.Elasticsearch.Mapping;

namespace Atlas.Api.Search;

internal sealed class CatalogIndex(ElasticsearchClient elastic, IndexTarget index, Catalog catalog, ILogger<CatalogIndex> logger)
    : IHostedService
{
    private const string Analyzer = "portugues_simples";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var exists = await elastic.Indices.ExistsAsync(index.Name, cancellationToken);
        if (exists.ApiCallDetails?.HttpStatusCode == 404)
        {
            var created = await elastic.Indices.CreateAsync(Mapping(), cancellationToken);
            if (created.ElasticsearchServerError?.Error?.Type != "resource_already_exists_exception")
                created.EnsureAvailable();
        }
        else
        {
            exists.EnsureAvailable();
        }

        var operations = new BulkOperationsCollection();
        foreach (var entry in catalog.Entries)
        {
            string[] inputs = [entry.Name, entry.State, entry.Uf, entry.Region, entry.Category, .. entry.Aliases];
            var document = entry with { Id = null, Suggest = new(inputs.Distinct(StringComparer.Ordinal).ToArray(), entry.Weight) };
            operations.Add(new BulkIndexOperation<CatalogEntry>(document)
            {
                Id = new Id(entry.Id!)
            });
        }
        var result = await elastic.BulkAsync(new BulkRequest(index.Name)
        {
            Operations = operations,
            Refresh = Refresh.WaitFor
        }, cancellationToken);
        if (result.Errors)
        {
            var first = result.ItemsWithErrors.FirstOrDefault();
            throw new InvalidDataException($"Falha ao indexar o catálogo em '{index.Name}'. Documento '{first?.Id}': {first?.Error?.Reason}");
        }
        result.EnsureAvailable();
        logger.LogInformation("Índice {Index} pronto com {Count} destinos do catálogo.", index.Name, catalog.Entries.Count);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private CreateIndexRequest Mapping()
    {
        var properties = new Properties();
        foreach (var field in new[] { "name", "state", "uf", "region", "aliases", "category", "summary" })
            properties.Add(field, new TextProperty { Analyzer = Analyzer });
        properties.Add("image", new KeywordProperty());
        properties.Add("detail", new TextProperty { Index = false });
        properties.Add("weight", new IntegerNumberProperty());
        properties.Add("suggest", new CompletionProperty { Analyzer = Analyzer, SearchAnalyzer = Analyzer });

        return new CreateIndexRequest(index.Name)
        {
            Settings = new IndexSettings
            {
                NumberOfShards = 1,
                NumberOfReplicas = index.Replicas,
                Analysis = new IndexSettingsAnalysis
                {
                    Analyzers = new Analyzers
                    {
                        { Analyzer, new CustomAnalyzer("standard") { Filter = ["lowercase", "asciifolding"] } }
                    }
                }
            },
            Mappings = new TypeMapping { Dynamic = DynamicMapping.Strict, Properties = properties }
        };
    }
}
