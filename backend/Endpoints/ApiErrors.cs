using Atlas.Api.Search;
using Microsoft.AspNetCore.Diagnostics;

namespace Atlas.Api.Endpoints;

internal static class ApiErrors
{
    public static Task WriteAsync(HttpContext context)
    {
        var unavailable = context.Features.Get<IExceptionHandlerFeature>()?.Error is SearchUnavailableException;
        context.Response.StatusCode = unavailable ? StatusCodes.Status503ServiceUnavailable : StatusCodes.Status500InternalServerError;
        return context.Response.WriteAsJsonAsync(new { error = unavailable ? "Busca indisponível. Tente novamente." : "Erro interno." });
    }
}
