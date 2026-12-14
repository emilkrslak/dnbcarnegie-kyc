namespace KYC.Common.Integration;

public class IntegrationCustomer
{
    public required PersonalDetailsResponse PersonalDetails { get; set; }

    public ContactDetailsResponse? ContactDetails { get; set; }

    public Dictionary<string, string> KycForm { get; set; } = [];
}
