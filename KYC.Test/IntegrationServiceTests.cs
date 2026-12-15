using KYC.Business.Services;
using KYC.Common.Results;
using Microsoft.Extensions.Logging.Abstractions;
using System.Net;
using System.Text;

namespace KYC.Test;

public class IntegrationServiceTests
{
    private const string TestSsn = "19900220-5678";

    [Fact]
    public async Task GetIntegrationCustomer_Fields_Hasnt_Changed()
    {
        var api = new FakeApi(new()
        {
            [$"/personal-details/{TestSsn}"] = """ 
                { "firstName": "Anna", "surName": "Andersson", "address": "Parkgatan 2, 411 24 Gothenburg" }
                """,
            [$"/contact-details/{TestSsn}"] = """
                {
                    "addresses": [{ "street": "Parkgatan 2", "city": "Gothenburg", "state": "Gothenburg", "postalCode": "411 24", "country": "Sweden" }],
                    "emails": [{ "preferred": true, "emailAddress": "anna@example.com" }],
                    "phoneNumbers": [{ "preferred": true, "number": "070-234 56 78" }]
                }
                """,
            [$"/kyc-form/{TestSsn}"] = """
                { "items": [{ "key": "tax_country", "value": "SE" }, { "key": "annual_income", "value": "420000" }] }
                """
        });
        var httpClient = new HttpClient(api) { BaseAddress = new Uri("http://localhost/") };
        var service = new IntegrationService(httpClient, NullLogger<IntegrationService>.Instance);

        var result = await service.GetIntegrationCustomer(TestSsn, CancellationToken.None);

        Assert.Equal(ResultStatus.Success, result.Status);
        var customer = result.Value;
        Assert.NotNull(customer);

        Assert.Equal("Anna", customer.PersonalDetails.FirstName);
        Assert.Equal("Andersson", customer.PersonalDetails.SurName);
        Assert.Equal("Parkgatan 2, 411 24 Gothenburg", customer.PersonalDetails.Address);

        Assert.NotNull(customer.ContactDetails);

        var address = Assert.Single(customer.ContactDetails.Addresses);
        Assert.Equal("Parkgatan 2", address.Street);
        Assert.Equal("Gothenburg", address.City);
        Assert.Equal("Gothenburg", address.State);
        Assert.Equal("411 24", address.PostalCode);
        Assert.Equal("Sweden", address.Country);

        var email = Assert.Single(customer.ContactDetails.Emails);
        Assert.True(email.Preferred);
        Assert.Equal("anna@example.com", email.EmailAddress);

        var phoneNumber = Assert.Single(customer.ContactDetails.PhoneNumbers);
        Assert.True(phoneNumber.Preferred);
        Assert.Equal("070-234 56 78", phoneNumber.Number);

        Assert.Equal("SE", customer.KycForm["tax_country"]);
        Assert.Equal("420000", customer.KycForm["annual_income"]);
    }

    private class FakeApi(Dictionary<string, string> responses) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (!responses.TryGetValue(request.RequestUri!.AbsolutePath, out var json))
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
            }

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            });
        }
    }
}
