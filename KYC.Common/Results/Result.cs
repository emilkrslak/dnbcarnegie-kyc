namespace KYC.Common.Results;

public enum ResultStatus
{
    Success,
    NotFound,
    InvalidSsn,
    Unavailable
}

public record Result<T>(ResultStatus Status, T? Value = null) where T : class;
