using KYC.Business.Interfaces;
using KYC.Common.Integration;
using Microsoft.Extensions.Logging;
using System.Net;

namespace KYC.Business.Services;

public class IntegrationService(HttpClient httpClient, ILogger<IntegrationService> logger) : IIntegrationService
{
    public async Task<IntegrationCustomer?> GetIntegrationCustomer(string ssn, CancellationToken cancellationToken)
    {
        var personalDetails = await GetCustomerPersonalDetails(ssn, cancellationToken);

        // Personal details contains the required fields, so if this is null we move on
        if (personalDetails is null)
        {
            return null;
        }

        var contactTask = GetCustomerContactDetail(ssn, cancellationToken);
        var formTask = GetCustomerKycForm(ssn, cancellationToken);
        await Task.WhenAll(contactTask, formTask);

        return new IntegrationCustomer
        {
            PersonalDetails = personalDetails,
            ContactDetails = await contactTask,
            KycForm = await formTask
        };
    }

    private async Task<PersonalDetailsResponse?> GetCustomerPersonalDetails(string safeSsn, CancellationToken cancellationToken)
    {
        return await GetAsync<PersonalDetailsResponse>($"personal-details/{safeSsn}", cancellationToken);
    }

    private async Task<ContactDetailsResponse?> GetCustomerContactDetail(string safeSsn, CancellationToken cancellationToken)
    {
        return await GetAsync<ContactDetailsResponse>($"contact-details/{safeSsn}", cancellationToken);
    }

    private async Task<Dictionary<string, string>> GetCustomerKycForm(string safeSsn, CancellationToken cancellationToken)
    {
        var form = await GetAsync<FormResponse>($"kyc-form/{safeSsn}", cancellationToken);

        var items = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in form?.Items ?? [])
        {
            items[item.Key] = item.Value;
        }

        return items;
    }

    private async Task<T?> GetAsync<T>(string endpoint, CancellationToken cancellationToken)
    {
        using var res = await httpClient.GetAsync(endpoint, cancellationToken);

        if (res.StatusCode == HttpStatusCode.NotFound)
        {
            logger.LogInformation("Integration endpoint {Path} returned 404", endpoint);
            return default;
        }

        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<T>(cancellationToken);
    }

}
