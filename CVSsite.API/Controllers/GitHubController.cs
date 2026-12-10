using CVSite.Service;
using Microsoft.AspNetCore.Mvc;
using Octokit;

namespace CVSsite.API.Controllers;

[ApiController]
[Route("api/[controller]")]       
public class GitHubController : ControllerBase
{
    private readonly IGitHubService _gitHubService;

  
    public GitHubController(IGitHubService gitHubService)
    {
        _gitHubService = gitHubService;
    }

    [HttpGet("portfolio")]        // GET api/github/portfolio
    public async Task<ActionResult<List<PortfolioRepository>>> GetPortfolio()
    {
        var portfolio = await _gitHubService.GetPortfolio();
        return Ok(portfolio);     // 200 והנתונים כ-JSON
    }

    [HttpGet("search")]      // GET api/github/search
    public async Task<ActionResult<List<Repository>>> SearchRepositories(
    [FromQuery] string? repoName,
    [FromQuery] Language? language,
    [FromQuery] string? userName)
    {
        return Ok(await _gitHubService.SearchRepositories(
            repoName, language, userName));
    }
}