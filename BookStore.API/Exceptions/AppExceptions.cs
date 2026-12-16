namespace BookStore.API.Exceptions;

// أساس كل الأخطاء "المتوقعة" في منطق العمل. الـ GlobalExceptionHandler بيحوّلها لـ ProblemDetails بالـ Status المناسب.
public abstract class AppException : Exception
{
    protected AppException(string message, int statusCode, string title) : base(message)
    {
        StatusCode = statusCode;
        Title = title;
    }

    public int StatusCode { get; }
    public string Title { get; }
}

public class NotFoundException : AppException
{
    public NotFoundException(string message)
        : base(message, StatusCodes.Status404NotFound, "Resource not found") { }
}

public class BadRequestException : AppException
{
    public BadRequestException(string message)
        : base(message, StatusCodes.Status400BadRequest, "Bad request") { }
}

public class ConflictException : AppException
{
    public ConflictException(string message)
        : base(message, StatusCodes.Status409Conflict, "Conflict") { }
}
