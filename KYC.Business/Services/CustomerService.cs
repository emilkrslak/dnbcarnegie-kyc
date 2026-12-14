using KYC.Business.Interfaces;
using KYC.Common.Dto;
using KYC.Common.Integration;
using KYC.Database.Entities;
using KYC.Database.Interfaces;

namespace KYC.Business.Services;

public class CustomerService(ICustomerRepository repository, IIntegrationService integrationService) : ICustomerService
{
    public async Task<CustomerDto?> GetCustomer(string ssn, CancellationToken cancellationToken)
    {
        var dbCustomer = await repository.GetCustomerAsync(ssn, cancellationToken);
        if (dbCustomer is not null)
        {
            return dbCustomer.ToDto();
        }

        var integrationCustomer = await integrationService.GetIntegrationCustomer(ssn, cancellationToken);
        if (integrationCustomer is null)
        {
            return null;
        }

        var savedCustomer = await repository.AddCustomer(ToEntity(ssn, integrationCustomer), cancellationToken);
        return savedCustomer.ToDto();
    }


    private static Customer ToEntity(string ssn, IntegrationCustomer source)
    {
        var contact = source.ContactDetails;
        var form = source.KycForm;

        var primaryEmail = contact?.Emails.FirstOrDefault(e => e.Preferred) ?? contact?.Emails.FirstOrDefault();
        var primaryPhone = contact?.PhoneNumbers.FirstOrDefault(e => e.Preferred) ?? contact?.PhoneNumbers.FirstOrDefault();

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
