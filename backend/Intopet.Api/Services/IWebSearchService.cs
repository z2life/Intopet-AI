using Intopet.Api.DTOs;

namespace Intopet.Api.Services;

public interface IWebSearchService
{
    Task<IReadOnlyList<WebSourceDto>> SearchAsync(string query, CancellationToken cancellationToken);
}

public sealed class SearchNotConfiguredException : InvalidOperationException
{
    public SearchNotConfiguredException()
        : base("Web search is not configured. Set Search__ApiKey on the API server.") { }
}
