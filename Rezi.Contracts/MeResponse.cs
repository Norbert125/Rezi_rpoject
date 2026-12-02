namespace Rezi.Contracts;

// GET /api/v1/auth/me → who is logged in.
public record MeResponse(string Email, bool IsAdmin);
