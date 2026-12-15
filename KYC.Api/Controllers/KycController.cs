using KYC.Business.Interfaces;
using KYC.Common.Dto;
using KYC.Common.Results;
using KYC.Common.Validation;
using Microsoft.AspNetCore.Mvc;

namespace KYC.Api.Controllers;

[Route("kyc-data")]
[ApiController]
[ProducesErrorResponseType(typeof(void))]
public class KycController(ICustomerService customerService) : ControllerBase
{
    [HttpGet("{ssn}")]
    [ProducesResponseType<CustomerDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetCustomer(string ssn, CancellationToken cancellationToken = default)
    {
        if (!SsnValidator.TryValidate(ssn, out string safeSsn))
        {
            return BadRequest(new { error = "Invalid SSN, expected format: yyyyMMdd-XXXX" });
        }

        var result = await customerService.GetCustomer(safeSsn, cancellationToken);

        switch (result.Status)
        {
            case ResultStatus.Success:
                return Ok(result.Value);

            case ResultStatus.NotFound:
                return NotFound(new { error = "Customer data not found for the provided SSN." });

            case ResultStatus.InvalidSsn:
                return BadRequest(new { error = "The provided SSN is invalid." });

            case ResultStatus.Unavailable:
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new { error = "The customer data service is currently unavailable. Please try again later." });

            default:
                throw new InvalidOperationException($"Unhandled result status: {result.Status}");
        }
    }
}
