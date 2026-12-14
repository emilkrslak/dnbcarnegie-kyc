using KYC.Business.Interfaces;
using KYC.Business.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly;

namespace KYC.Business;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        var integrationUrl = configuration["IntegrationUrl"] ?? throw new InvalidOperationException("IntegrationUrl is missing");

        services.AddHttpClient<IIntegrationService, IntegrationService>(client =>
        {
            client.BaseAddress = new Uri(integrationUrl);
        })
        .AddResilienceHandler("Integration-Api", configure =>
        {
            configure.AddTimeout(TimeSpan.FromSeconds(90)); // 3x GETs + some buffer

            configure.AddRetry(new HttpRetryStrategyOptions
            {
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromSeconds(1),
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = true,
                ShouldRetryAfterHeader = true // Wait as long as the Integration API returns
            });

            configure.AddTimeout(TimeSpan.FromSeconds(10));
        });


        services.AddScoped<ICustomerService, CustomerService>();

        return services;
    }
}
