using KYC.Business.Interfaces;
using KYC.Business.Services;
using KYC.Common.Integration;
using KYC.Common.Results;
using KYC.Database.Entities;
using KYC.Database.Interfaces;
using Microsoft.Extensions.Logging.Abstractions;

namespace KYC.Test;

public class CustomerServiceTests
{
    private const string TestSsn = "19900220-5678";

    private readonly FakeCustomerRepository _repository = new();
    private readonly FakeIntegrationService _integration = new();
    private readonly CustomerService _service;

    public CustomerServiceTests()
    {
        _service = new CustomerService(_repository, _integration, NullLogger<CustomerService>.Instance);
    }

    [Fact]
    public async Task GetCustomer_Returns_Stored()
    {
        _repository.Customers.Add(new Customer { Ssn = TestSsn, FirstName = "Stored" });

        var result = await _service.GetCustomer(TestSsn, CancellationToken.None);

        Assert.NotNull(result.Value);
        Assert.Equal("Stored", result.Value.FirstName);
        Assert.Equal(0, _integration.Count);
    }

    [Fact]
    public async Task GetCustomer_Returns_FetchedAnna()
    {
        _integration.Customer = CreateIntegrationCustomer();

        var result = await _service.GetCustomer(TestSsn, CancellationToken.None);

        Assert.NotNull(result.Value);
        Assert.Equal(TestSsn, result.Value.Ssn);
        Assert.Equal("Anna", result.Value.FirstName);
        Assert.Equal("Andersson", result.Value.LastName);
        Assert.Equal("Parkgatan 2, 411 24 Gothenburg", result.Value.Address);
        Assert.Equal("anna@example.com", result.Value.Email);
        Assert.Equal("070-234 56 78", result.Value.PhoneNumber);
        Assert.Equal("SE", result.Value.TaxCountry);
        Assert.Equal(420000, result.Value.Income);

        var stored = Assert.Single(_repository.Customers);
        Assert.Equal(TestSsn, stored.Ssn);
    }

    [Fact]
    public async Task GetCustomer_Duplicate_Fetch()
    {
        _integration.Customer = CreateIntegrationCustomer();

        await _service.GetCustomer(TestSsn, CancellationToken.None);
        await _service.GetCustomer(TestSsn, CancellationToken.None);

        Assert.Equal(1, _integration.Count);
    }

    [Theory]
    [InlineData(ResultStatus.NotFound)]
    [InlineData(ResultStatus.InvalidSsn)]
    [InlineData(ResultStatus.Unavailable)]
    public async Task GetCustomer_Exception_Statuses(ResultStatus status)
    {
        _integration.FailureStatus = status;

        var result = await _service.GetCustomer(TestSsn, CancellationToken.None);

        Assert.Equal(status, result.Status);
        Assert.Null(result.Value);
        Assert.Empty(_repository.Customers);
    }

    [Fact]
    public async Task GetCustomer_Stored_Exists()
    {
        _integration.Customer = CreateIntegrationCustomer();
        _repository.Stored = new Customer { Ssn = TestSsn, FirstName = "Stored" };

        var result = await _service.GetCustomer(TestSsn, CancellationToken.None);

        Assert.Equal("Stored", result.Value?.FirstName);
    }

    [Fact]
    public async Task GetCustomer_NonRequired_Fields()
    {
        _integration.Customer = CreateIntegrationCustomer(hasContactDetails: false, form: []);

        var result = await _service.GetCustomer(TestSsn, CancellationToken.None);

        Assert.NotNull(result.Value);
        Assert.Equal("Anna", result.Value.FirstName);
        Assert.Null(result.Value.Email);
        Assert.Null(result.Value.PhoneNumber);
        Assert.Null(result.Value.TaxCountry);
        Assert.Null(result.Value.Income);
    }

    [Theory]
    [InlineData(false, true, "second")]   // Preferred always comes first
    [InlineData(false, false, "first")]   // Fallback to FirstOrDefault if no preferred
    public async Task GetCustomer_Preferred_ContactDetails(bool firstPreferred, bool secondPreferred, string expected)
    {
        _integration.Customer = CreateIntegrationCustomer();
        _integration.Customer.ContactDetails = new ContactDetailsResponse
        {
            Emails =
            [
                new EmailResponse { EmailAddress = "first", Preferred = firstPreferred },
                new EmailResponse { EmailAddress = "second", Preferred = secondPreferred }
            ],
            PhoneNumbers =
            [
                new PhonenumberResponse { Number = "first", Preferred = firstPreferred },
                new PhonenumberResponse { Number = "second", Preferred = secondPreferred }
            ]
        };

        var result = await _service.GetCustomer(TestSsn, CancellationToken.None);

        Assert.Equal(expected, result.Value?.Email);
        Assert.Equal(expected, result.Value?.PhoneNumber);
    }

    private static IntegrationCustomer CreateIntegrationCustomer(bool hasContactDetails = true, Dictionary<string, string>? form = null)
    {
        return new()
        {
            PersonalDetails = new PersonalDetailsResponse
            {
                FirstName = "Anna",
                SurName = "Andersson",
                Address = "Parkgatan 2, 411 24 Gothenburg"
            },
            ContactDetails = hasContactDetails
                ? new ContactDetailsResponse
                {
                    Emails = [new EmailResponse { EmailAddress = "anna@example.com", Preferred = true }],
                    PhoneNumbers = [new PhonenumberResponse { Number = "070-234 56 78", Preferred = true }]
                }
                : null,
            KycForm = form ?? new() { ["tax_country"] = "SE", ["annual_income"] = "420000" }
        };
    }

    private class FakeCustomerRepository : ICustomerRepository
    {
        public List<Customer> Customers { get; } = [];
        public Customer? Stored { get; set; }

        public Task<Customer?> GetCustomerAsync(string ssn, CancellationToken cancellationToken)
        {
            return Task.FromResult(Customers.FirstOrDefault(c => c.Ssn == ssn));
        }

        public Task<Customer> AddCustomer(Customer customer, CancellationToken cancellationToken)
        {
            var stored = Stored ?? customer;
            Customers.Add(stored);
            return Task.FromResult(stored);
        }
    }

    private class FakeIntegrationService : IIntegrationService
    {
        public IntegrationCustomer? Customer { get; set; }
        public ResultStatus FailureStatus { get; set; } = ResultStatus.NotFound;

        public int Count { get; private set; }

        public Task<Result<IntegrationCustomer>> GetIntegrationCustomer(string ssn, CancellationToken cancellationToken)
        {
            Count++;
            var status = Customer is null ? FailureStatus : ResultStatus.Success;
            return Task.FromResult(new Result<IntegrationCustomer>(status, Customer));
        }
    }
}
