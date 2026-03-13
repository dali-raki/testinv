namespace INV.Api.CodeTemplate;

public interface IUser
{
    Guid Id { get; }
    string Email { get; }
    UserProfile Profile { get; }
    int LoginAttempts { get; }
    UserStatus Status { get; }
}