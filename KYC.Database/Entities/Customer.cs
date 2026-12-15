using KYC.Common.Dto;

namespace KYC.Database.Entities;

public class Customer
{
    public int Id { get; set; }

    public string Ssn { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public string? TaxCountry { get; set; }

    public int? Income { get; set; }

    public DateTime CreatedUtc { get; set; }

    public CustomerDto ToDto() => new()
    {
        Ssn = Ssn,
        FirstName = FirstName,
        LastName = LastName,
        Address = Address,
        PhoneNumber = PhoneNumber,
        Email = Email,
        TaxCountry = TaxCountry,
        Income = Income
    };
}
