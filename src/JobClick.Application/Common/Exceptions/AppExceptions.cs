namespace JobClick.Application.Common.Exceptions;

/// <summary>Base for expected, mappable application errors (translated to HTTP by the middleware).</summary>
public abstract class AppException : Exception
{
    public abstract int StatusCode { get; }
    public abstract string Code { get; }
    protected AppException(string message) : base(message) { }
}

/// <summary>400 — input failed validation; carries field-level errors.</summary>
public class ValidationException : AppException
{
    public override int StatusCode => 400;
    public override string Code => "VALIDATION_ERROR";
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException(IDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.") => Errors = errors;
}

/// <summary>404 — resource not found.</summary>
public class NotFoundException : AppException
{
    public override int StatusCode => 404;
    public override string Code => "NOT_FOUND";
    public NotFoundException(string message) : base(message) { }
    public NotFoundException(string entity, object key) : base($"{entity} '{key}' was not found.") { }
}

/// <summary>409 — conflict with current state (e.g. duplicate email, plan limit reached).</summary>
public class ConflictException : AppException
{
    public override int StatusCode => 409;
    public override string Code => "CONFLICT";
    public ConflictException(string message) : base(message) { }
}

/// <summary>401 — authentication failed / invalid credentials or token.</summary>
public class AuthException : AppException
{
    public override int StatusCode => 401;
    public override string Code => "UNAUTHORIZED";
    public AuthException(string message) : base(message) { }
}

/// <summary>422 — a business rule was violated.</summary>
public class BusinessRuleException : AppException
{
    public override int StatusCode => 422;
    public override string Code => "BUSINESS_RULE";
    public BusinessRuleException(string message) : base(message) { }
}
