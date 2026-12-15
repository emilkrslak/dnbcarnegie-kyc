using KYC.Common.Dto;
using KYC.Common.Results;

namespace KYC.Business.Interfaces;

public interface ICustomerService
{
    Task<Result<CustomerDto>> GetCustomer(string ssn, CancellationToken cancellationToken);
}
