using KYC.Business.Interfaces;
using KYC.Common.Validation;
using Microsoft.AspNetCore.Mvc;

namespace KYC.Api.Controllers;

[Route("kyc-data")]
[ApiController]
public class KycController(ICustomerService customerService) : ControllerBase
{
    [HttpGet("{ssn}")]
    public async Task<IActionResult> GetCustomer(string ssn, CancellationToken cancellationToken = default)
    {
        if (!SsnValidator.TryValidate(ssn, out string safeSsn))
        {
            return BadRequest(new { error = "Invalid SSN, expected format: yyyyMMdd-XXXX" });
        }

        var customer = await customerService.GetCustomer(safeSsn, cancellationToken);
        if (customer is null)
        {
            return NotFound(new { error = "Customer data not found for the provided SSN." });
        }

        return Ok(customer);
    }
}
