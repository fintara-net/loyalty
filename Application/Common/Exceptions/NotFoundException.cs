namespace Rara.Loyalty.Application.Common.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string name, object key)
        : base($"{name} ({key}) was not found.") { }
}

public class ValidationAppException : Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationAppException(IDictionary<string, string[]> errors)
        : base()
    {
        Errors = errors;
    }
}

public class AuthenticationFailedException : Exception
{
    public AuthenticationFailedException(string message)
        : base(message) { }
}

public class ForbiddenAccessException : Exception
{
    public ForbiddenAccessException(string message = "You Do Not Have Permission")
        : base() { }
}
