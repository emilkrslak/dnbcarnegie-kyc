using KYC.Business.Interfaces;
using KYC.Common.Dto;
using KYC.Common.Integration;
using KYC.Common.Results;
using KYC.Database.Entities;
using KYC.Database.Interfaces;
using Microsoft.Extensions.Logging;

namespace KYC.Business.Services;

public class CustomerService(ICustomerRepository repository, IIntegrationService integrationService, ILogger<CustomerService> logger) : ICustomerService
{
    public async Task<Result<CustomerDto>> GetCustomer(string ssn, CancellationToken cancellationToken)
    {
        var dbCustomer = await repository.GetCustomerAsync(ssn, cancellationToken);
        if (dbCustomer is not null)
        {
            logger.LogInformation("Saved customer returned");
            return new Result<CustomerDto>(ResultStatus.Success, dbCustomer.ToDto());
        }

        logger.LogInformation("Customer not saved, contacting integration API");

        var integrationResult = await integrationService.GetIntegrationCustomer(ssn, cancellationToken);
        if (integrationResult.Value is null)
        {
            logger.LogInformation("No customer from integration API: {Status}", integrationResult.Status);
            return new Result<CustomerDto>(integrationResult.Status);
        }

        var savedCustomer = await repository.AddCustomer(ToEntity(ssn, integrationResult.Value), cancellationToken);
        logger.LogInformation("Saved new customer to database");

        return new Result<CustomerDto>(ResultStatus.Success, savedCustomer.ToDto());
    }


    private Customer ToEntity(string ssn, IntegrationCustomer source)
    {
        var contact = source.ContactDetails;
        var form = source.KycForm;

        // If none are preferred, use FirstOrDefault
        var primaryEmail = contact?.Emails.FirstOrDefault(e => e.Preferred) ?? contact?.Emails.FirstOrDefault();
        var primaryPhone = contact?.PhoneNumbers.FirstOrDefault(p => p.Preferred) ?? contact?.PhoneNumbers.FirstOrDefault();

        return new Customer
        {
            Ssn = ssn,
            FirstName = source.PersonalDetails.FirstName,
            LastName = source.PersonalDetails.SurName,
            Address = source.PersonalDetails.Address,
            Email = primaryEmail?.EmailAddress,
            PhoneNumber = primaryPhone?.Number,
            TaxCountry = form.GetValueOrDefault("tax_country"),
            // annual_income is stored as a string, need more data to find out how to normalize
            Income = int.TryParse(form.GetValueOrDefault("annual_income"), out var income) ? income : null,
            CreatedUtc = DateTime.UtcNow
        };
    }
}
