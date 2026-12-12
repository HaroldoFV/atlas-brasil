using System.Text.Json.Serialization;
using Atlas.Api.Catalogs;
using Atlas.Api.Endpoints;
using Atlas.Api.Search;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton(await Catalog.LoadAsync(Path.Combine(AppContext.BaseDirectory, "catalogo.json")));
builder.Services.AddDestinationSearch(builder.Configuration);
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull);

var app = builder.Build();
app.Use(async (http, next) =>
{
    http.Response.Headers.XContentTypeOptions = "nosniff";
    http.Response.Headers.ContentSecurityPolicy = "default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self'; connect-src 'self'; base-uri 'none'; frame-ancestors 'none'";
    await next();
});
app.UseExceptionHandler(handler => handler.Run(ApiErrors.WriteAsync));
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapSearchEndpoints();
app.MapHealthEndpoints();
app.MapFallbackToFile("/como-funciona", "index.html");
await app.RunAsync();
