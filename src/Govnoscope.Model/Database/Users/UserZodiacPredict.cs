namespace Govnoscope.Model.Database.Users;

public sealed class UserZodiacPredict : UserPredict
{
    public ZodiacSign ZodiacSign { get; protected set; }
    public string ZodiacPrediction { get; protected set; }
}