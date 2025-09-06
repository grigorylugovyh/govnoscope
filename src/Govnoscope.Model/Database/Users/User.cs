namespace Govnoscope.Model.Database.Users;

public sealed class User
{
    public string Id { get; protected set; }
    public string? ExternalId { get; protected set; }
    public ZodiacSign? ZodiacSign { get; protected set; }
    public UserSourceType SourceType { get; protected set; }
    public bool IsActive { get; protected set; }
    public DateTime CreatedAt { get; protected set; }
    public DateTime UpdatedAt { get; protected set; }
}