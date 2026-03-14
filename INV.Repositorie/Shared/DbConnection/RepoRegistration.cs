using INV.Repositorie.Tokens;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace INV.Repositorie.Shared.DbConnection;

public static class RepoRegistration
{
    public static void RegisterRepos(this IServiceCollection services, IConfiguration configuration)
    {
        ConnectionStringHelper.Configure(configuration);

        services.AddScoped<ITokenStorage, TokenStorage>();
    }
}
