using KYC.Business.Interfaces;
using KYC.Common.Integration;
using KYC.Common.Results;
using Microsoft.Extensions.Logging;
using Polly.Timeout;
using System.Net;
using System.Text.Json;

namespace KYC.Business.Services;

public class IntegrationService(HttpClient httpClient, ILogger<IntegrationService> logger) : IIntegrationService
{
    public async Task<Result<IntegrationCustomer>> GetIntegrationCustomer(string ssn, CancellationToken cancellationToken)
    {
        try
        {
            var customer = await FetchCustomer(ssn, cancellationToken);
            if (customer is null)
            {
                return new Result<IntegrationCustomer>(ResultStatus.NotFound);
            }

            return new Result<IntegrationCustomer>(ResultStatus.Success, customer);
        }

        // If integration API has changed requested SSN format
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.BadRequest)
        {
            return new Result<IntegrationCustomer>(ResultStatus.InvalidSsn);
        }

        // Unreachable API
        catch (Exception ex) when (ex is HttpRequestException or TimeoutRejectedException or JsonException)
        {
            logger.LogError(ex, "Integration API is unavailable, may be offline");
            return new Result<IntegrationCustomer>(ResultStatus.Unavailable);
        }
    }

    private async Task<IntegrationCustomer?> FetchCustomer(string ssn, CancellationToken cancellationToken)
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
        return await GetAsync<PersonalDetailsResponse>("personal-details", safeSsn, cancellationToken);
    }

    private async Task<ContactDetailsResponse?> GetCustomerContactDetail(string safeSsn, CancellationToken cancellationToken)
    {
        return await GetAsync<ContactDetailsResponse>("contact-details", safeSsn, cancellationToken);
    }

    private async Task<Dictionary<string, string>> GetCustomerKycForm(string safeSsn, CancellationToken cancellationToken)
    {
        var form = await GetAsync<FormResponse>("kyc-form", safeSsn, cancellationToken);

        // Order differ between customers
        var items = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in form?.Items ?? [])
        {
            items[item.Key] = item.Value;
        }

        return items;
    }

    private async Task<T?> GetAsync<T>(string endpoint, string safeSsn, CancellationToken cancellationToken)
    {
        using var res = await httpClient.GetAsync($"{endpoint}/{safeSsn}", cancellationToken);

        if (res.StatusCode == HttpStatusCode.NotFound)
        {
            logger.LogInformation("Integration API: {Endpoint} returned 404", endpoint);
            return default;
        }

        if (!res.IsSuccessStatusCode)
        {
            logger.LogWarning("Integration API: {Endpoint} failed with status {StatusCode}", endpoint, res.StatusCode);
        }

        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<T>(cancellationToken);
    }

}
