namespace Domain.Common;

public enum ErrorType
{
    Failure = 0,
    Validation = 1,
    NotFound = 2,
    Unauthorized = 3,
    BadRequest = 5,
    Conflict = 6,
    Forbidden = 7,
    TooManyRequests = 8
}
