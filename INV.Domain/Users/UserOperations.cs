namespace INV.Domain.Users;

public static class UserOperations
{
    public const string Create = "User.Create";
    public const string Update = "User.Update";
    public const string Lock = "User.Lock";
    public const string Activate = "User.Activate";
    public const string Delete = "User.Delete";
    public const string SetPassword = "User.SetPassword";
    public const string ResetLoginAttempts = "User.ResetLoginAttempts";
    public const string IncrementLoginAttempts = "User.IncrementLoginAttempts";
    public const string AuthLoggedIn = "Auth.UserLoggedIn";
}