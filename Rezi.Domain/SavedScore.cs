namespace Rezi.Domain;

// A score a user saved to follow ("My scores"). Belongs to exactly one user.
public class SavedScore
{
    public int Id { get; set; }
    public required string UserId { get; set; }
    public required string Label { get; set; }
    public int Score { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
