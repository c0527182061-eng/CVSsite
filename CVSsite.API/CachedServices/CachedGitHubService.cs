using CVSite.Service;
using Microsoft.Extensions.Caching.Memory;
using Octokit;

namespace CVSsite.API.CachedServices;

public class CachedGitHubService : IGitHubService
{
    private const string PortfolioKey = "Portfolio";
    private readonly IGitHubService _gitHubService;
    private readonly IMemoryCache _cache;

    public CachedGitHubService(IGitHubService gitHubService, IMemoryCache cache)
    {
        _gitHubService = gitHubService;
        _cache = cache;
    }

    public async Task<List<PortfolioRepository>> GetPortfolio()
    {
        if (_cache.TryGetValue(PortfolioKey, out List<PortfolioRepository>? cached)
            && cached != null)
            return cached;

        var portfolio = await _gitHubService.GetPortfolio();

        // נמחק אוטומטית אחרי 5 דקות
        _cache.Set(PortfolioKey, portfolio, TimeSpan.FromMinutes(5));
        return portfolio;
    }

    // חיפוש משתנה בכל פעם, ולכן בלי Cache
    public Task<List<Repository>> SearchRepositories(
        string? repoName, Language? language, string? userName)
        => _gitHubService.SearchRepositories(repoName, language, userName);
}