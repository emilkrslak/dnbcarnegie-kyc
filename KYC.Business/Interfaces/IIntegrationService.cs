using KYC.Common.Integration;

namespace KYC.Business.Interfaces;

public interface IIntegrationService
{
    Task<IntegrationCustomer?> GetIntegrationCustomer(string ssn, CancellationToken cancellationToken);
}
