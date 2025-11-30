namespace IPGet.Exceptions;

/// <summary>
/// Base exception for IPGet API errors
/// </summary>
public class IPGetException : Exception
{
    public string? ErrorCode { get; }
    public int? StatusCode { get; }

    public IPGetException(string message) : base(message) { }

    public IPGetException(string message, Exception innerException) 
        : base(message, innerException) { }

    public IPGetException(string message, string errorCode, int? statusCode = null) 
        : base(message)
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }
}

/// <summary>
/// Exception thrown when authentication fails
/// </summary>
public class IPGetAuthenticationException : IPGetException
{
    public IPGetAuthenticationException(string message, string errorCode) 
        : base(message, errorCode, 401) { }
}

/// <summary>
/// Exception thrown when API credits are insufficient
/// </summary>
public class IPGetInsufficientCreditsException : IPGetException
{
    public IPGetInsufficientCreditsException(string message) 
        : base(message, "INSUFFICIENT_CREDITS", 402) { }
}

/// <summary>
/// Exception thrown for invalid requests
/// </summary>
public class IPGetValidationException : IPGetException
{
    public IPGetValidationException(string message, string errorCode) 
        : base(message, errorCode, 400) { }
}

/// <summary>
/// Exception thrown when rate limits are exceeded
/// </summary>
public class IPGetRateLimitException : IPGetException
{
    public IPGetRateLimitException(string message) 
        : base(message, "RATE_LIMIT_EXCEEDED", 429) { }
}