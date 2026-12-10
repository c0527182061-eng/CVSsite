
using CVSite.Service;
using CVSsite.API.CachedServices;
namespace CVSsite.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers().AddJsonOptions(o =>
                o.JsonSerializerOptions.Converters.Add(
                    new System.Text.Json.Serialization.JsonStringEnumConverter()));
            builder.Services.AddSwaggerGen();   // לפני ה-Build
            builder.Services.Configure<GitHubOptions>(
            builder.Configuration.GetSection("GitHubOptions"));
            builder.Services.AddMemoryCache();
            builder.Services.AddScoped<IGitHubService, GitHubService>();
            builder.Services.Decorate<IGitHubService, CachedGitHubService>();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
