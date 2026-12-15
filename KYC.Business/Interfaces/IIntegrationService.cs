using KYC.Common.Integration;
using KYC.Common.Results;

namespace KYC.Business.Interfaces;

public interface IIntegrationService
{
    Task<Result<IntegrationCustomer>> GetIntegrationCustomer(string ssn, CancellationToken cancellationToken);
}
