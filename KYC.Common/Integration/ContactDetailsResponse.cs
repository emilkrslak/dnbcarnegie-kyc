namespace KYC.Common.Integration;

public class ContactDetailsResponse
{
    public List<AddressResponse> Addresses { get; set; } = [];

    public List<EmailResponse> Emails { get; set; } = [];

    public List<PhonenumberResponse> PhoneNumbers { get; set; } = [];
}

public class AddressResponse
{
    public string? Street { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? PostalCode { get; set; }

    public string? Country { get; set; }
}

public class EmailResponse
{
    public bool Preferred { get; set; }

    public string EmailAddress { get; set; } = string.Empty;
}

public class PhonenumberResponse
{
    public bool Preferred { get; set; }

    public string Number { get; set; } = string.Empty;
}