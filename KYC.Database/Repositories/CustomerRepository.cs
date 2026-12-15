using KYC.Database.Entities;
using KYC.Database.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KYC.Database.Repositories;

public class CustomerRepository(ApplicationDbContext context, ILogger<CustomerRepository> logger) : ICustomerRepository
{
    public Task<Customer?> GetCustomerAsync(string ssn, CancellationToken cancellationToken)
    {
        return context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Ssn == ssn, cancellationToken);
    }

    public async Task<Customer> AddCustomer(Customer customer, CancellationToken cancellationToken)
    {
        context.Customers.Add(customer);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return customer;
        }
        catch (DbUpdateException)
        {
            // Remove from pending changes
            context.Entry(customer).State = EntityState.Detached;

            var existing = await GetCustomerAsync(customer.Ssn, cancellationToken);
            if (existing is null)
            {
                // Failed for other reason than duplicate
                throw;
            }

            logger.LogInformation("Customer was already stored by a concurrent request");
            return existing;
        }
    }
}
