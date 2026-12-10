using Microsoft.Extensions.Hosting;

namespace Shop_Api.Seed;

public sealed class IdentitySeedHostedService : IHostedService
{
    private readonly IServiceProvider _services;
    private readonly IConfiguration _configuration;

    public IdentitySeedHostedService(IServiceProvider services, IConfiguration configuration)
    {
        _services = services;
        _configuration = configuration;
    }

    public Task StartAsync(CancellationToken cancellationToken)
        => IdentitySeeder.SeedAsync(_services, _configuration);

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
