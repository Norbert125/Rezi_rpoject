namespace Rezi.Domain;

// Thrown when input breaks a rule. The API turns it into a 400 ProblemDetails response.
public class DomainValidationException(string message) : Exception(message);
