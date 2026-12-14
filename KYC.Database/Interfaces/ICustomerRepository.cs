using KYC.Database.Entities;

namespace KYC.Database.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetCustomerAsync(string ssn, CancellationToken cancellationToken);

    Task<Customer> AddCustomer(Customer customer, CancellationToken cancellationToken);
}
