namespace KYC.Common.Integration;

public class FormResponse
{
    public List<FormItem> Items { get; set; } = [];
}

public class FormItem
{
    public string Key { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;
}