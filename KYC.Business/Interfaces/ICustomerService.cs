using KYC.Common.Dto;

namespace KYC.Business.Interfaces;

public interface ICustomerService
{
    Task<CustomerDto?> GetCustomer(string ssn, CancellationToken cancellationToken);
}
