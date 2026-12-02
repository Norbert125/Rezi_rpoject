namespace Rezi.Domain;

// The domain errors. The API turns each one into a ProblemDetails response:
// DomainValidationException → 400, NotFoundException → 404, ConflictException → 409.
public class DomainValidationException(string message) : Exception(message);

public class NotFoundException(string message) : Exception(message);

public class ConflictException(string message) : Exception(message);
