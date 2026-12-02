namespace Rezi.Domain;

// The domain error hierarchy. Every rule broken inside the app throws one of these; the API turns
// each type into a ProblemDetails response (see Rezi.Api/DomainExceptionHandler.cs).
public abstract class DomainException(string message) : Exception(message);

public class DomainValidationException(string message) : DomainException(message);   // → 400 Bad Request

public class NotFoundException(string message) : DomainException(message);           // → 404 Not Found

public class ConflictException(string message) : DomainException(message);           // → 409 Conflict
