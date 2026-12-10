namespace CVSite.Service;

public class PortfolioRepository
{
    public string Name { get; set; } = "";
    public List<string> Languages { get; set; } = new();
    public DateTimeOffset? LastCommit { get; set; }  // ריק אם אין קומיטים
    public int Stars { get; set; }
    public int PullRequests { get; set; }
    public string? SiteUrl { get; set; }             // אתר, אם הוגדר
    public string RepoUrl { get; set; } = "";
}