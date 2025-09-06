namespace Govnoscope.Model.Database.Users;

public abstract class UserPredict
{
    public string Id { get; protected set; }
    public string UserId { get; protected set; }
    public string CreatedKey { get; protected set; }
    public DateTime CreatedAt { get; protected set; }
}