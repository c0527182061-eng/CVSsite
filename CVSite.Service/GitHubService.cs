using Microsoft.Extensions.Options;
using Microsoft.Extensions.Options;
using Octokit;                      // בשביל GitHubClient ו-Credentials

namespace CVSite.Service;

public class GitHubService : IGitHubService
{
    private readonly GitHubClient _client;
    private readonly GitHubOptions _options;
    private readonly GitHubClient _searchClient;

    public GitHubService(IOptions<GitHubOptions> options)
    {
        _options = options.Value;
        _client = new GitHubClient(new ProductHeaderValue("my-github-app"))
        {
            Credentials = new Credentials(_options.Token)
        };
        _searchClient = new GitHubClient(new ProductHeaderValue("my-github-app"));
    }

    public async Task<List<PortfolioRepository>> GetPortfolio()
    {
      
        var repos = await _client.Repository.GetAllForCurrent(
            new RepositoryRequest { Type = RepositoryType.Owner });
        var portfolio = new List<PortfolioRepository>();

        foreach (var repo in repos)
        {
            var languages = await _client.Repository
                .GetAllLanguages(repo.Owner.Login, repo.Name);

            var pullRequests = await _client.PullRequest.GetAllForRepository(
                repo.Owner.Login, repo.Name,
                new PullRequestRequest { State = ItemStateFilter.All });

            portfolio.Add(new PortfolioRepository
            {
                Name = repo.Name,
                Languages = languages.Select(l => l.Name).ToList(),
                LastCommit = await GetLastCommitDate(repo),
                Stars = repo.StargazersCount,
                PullRequests = pullRequests.Count,
                SiteUrl = repo.Homepage,
                RepoUrl = repo.HtmlUrl
            });
        }

        return portfolio;
    }

    private async Task<DateTimeOffset?> GetLastCommitDate(Repository repo)
    {
        try
        {
            // מבקשים רק את הקומיט הראשון ברשימה, שהוא האחרון בזמן
            var commits = await _client.Repository.Commit.GetAll(
                repo.Owner.Login, repo.Name,
                new ApiOptions { PageSize = 1, PageCount = 1 });

            return commits.FirstOrDefault()?.Commit.Committer.Date;
        }
        catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Conflict)
        {
            return null;   // repository ריק
        }
    }


    public async Task<List<Repository>> SearchRepositories(
    string? repoName, Language? language, string? userName)
    {
        var request = string.IsNullOrWhiteSpace(repoName)
            ? new SearchRepositoriesRequest()
            : new SearchRepositoriesRequest(repoName)
            {
                In = new[] { InQualifier.Name }   // חיפוש לפי שם בלבד
            };

        request.Language = language;
        request.User = userName;

        // GitHub לא מאפשר חיפוש בלי אף תנאי
        if (string.IsNullOrWhiteSpace(repoName) && language == null
            && string.IsNullOrWhiteSpace(userName))
        {
            request.Stars = Octokit.Range.GreaterThan(1000);  // פופולריים
        }
        try
        {
            var result = await _searchClient.Search.SearchRepo(request);
            return result.Items.ToList();
        }
        catch (ApiValidationException)
        {
            return new List<Repository>();   // תנאי לא תקין: אין תוצאות
        }
    }
}