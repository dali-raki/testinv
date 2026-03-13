namespace INV.Api.CodeTemplate;

public sealed class User : IUser
{
    public Guid Id { get; init; }
    public string Email { get; init; }
    public UserProfile Profile { get; init; }
    public int LoginAttempts { get; set; }
    public bool PasswordChanged { get; set; }
    public DateTime CreationDate { get; set; }
    public UserStatus Status { get; set; }
}