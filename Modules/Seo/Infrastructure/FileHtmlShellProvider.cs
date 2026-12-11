using Microsoft.Extensions.Caching.Memory;
using PaginaVentasNet.Api.Modules.Seo.Application;
using PaginaVentasNet.Api.Modules.Seo.Application.Ports;

namespace PaginaVentasNet.Api.Modules.Seo.Infrastructure;

/// <summary>
/// Lee el index.html del build del front (FRONTEND_INDEX_PATH) y lo guarda en memoria.
/// La clave incluye la fecha del archivo: al publicar un build nuevo se lee de nuevo solo.
/// </summary>
public class FileHtmlShellProvider : IHtmlShellProvider
{
    private readonly SeoOptions _options;
    private readonly IMemoryCache _cache;

    public FileHtmlShellProvider(SeoOptions options, IMemoryCache cache)
    {
        _options = options;
        _cache = cache;
    }

    public async Task<string> GetAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.FrontendIndexPath))
            throw new InvalidOperationException("Falta la variable de entorno FRONTEND_INDEX_PATH (ruta al index.html del front).");

        var file = new FileInfo(_options.FrontendIndexPath);
        if (!file.Exists)
            throw new FileNotFoundException("No se encontró el index.html del front.", file.FullName);

        var key = $"seo:shell:{file.FullName}:{file.LastWriteTimeUtc.Ticks}";
        var html = await _cache.GetOrCreateAsync(key, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
            return await File.ReadAllTextAsync(file.FullName, cancellationToken);
        });

        return html!;
    }
}
