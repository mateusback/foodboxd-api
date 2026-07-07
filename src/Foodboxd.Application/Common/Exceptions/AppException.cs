namespace Foodboxd.Application.Common.Exceptions;

public class AppException(string message, string errorCode, int statusCode = 400) : Exception(message)
{
    public string ErrorCode { get; } = errorCode;
    public int StatusCode { get; } = statusCode;
}

public class NotFoundException(string message)
    : AppException(message, "not_found", 404);

public class ConflictException(string message, object? extensions = null)
    : AppException(message, "conflict", 409)
{
    public object? Extensions { get; } = extensions;
}

public class ForbiddenException(string message)
    : AppException(message, "forbidden", 403);

public class UnauthorizedException(string message)
    : AppException(message, "unauthorized", 401);
