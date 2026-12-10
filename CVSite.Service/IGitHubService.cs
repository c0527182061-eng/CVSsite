using Octokit;

namespace CVSite.Service;

public interface IGitHubService
{
    Task<List<PortfolioRepository>> GetPortfolio();
    Task<List<Repository>> SearchRepositories(
    string? repoName, Language? language, string? userName);
}