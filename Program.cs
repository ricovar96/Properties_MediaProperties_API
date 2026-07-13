
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Properties_MediaProperties_API.Data;
using Properties_MediaProperties_API.Services;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices(services =>
    {
        services.AddDbContext<RealStateDbContext>(options =>
            options.UseSqlServer(
                Environment.GetEnvironmentVariable("SqlConnectionString")));

        services.AddSingleton<ApiKeyAuthService>();

        services.AddScoped<PropertyService>();
    })
    .Build();

host.Run();