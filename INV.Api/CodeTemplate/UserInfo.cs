namespace INV.Api.CodeTemplate;

public sealed class UserInfo
{
    public Guid Id { get; init; }
    public string Email { get; init; }
    public UserProfile Profile { get; init; }
    public bool PasswordChanged { get; init; }
    public DateTime CreationDate { get; init; }
    public UserStatus Status { get; init; }

    internal UserInfo(
        Guid id,
        string email,
        UserProfile profile,
        bool passwordChanged,
        DateTime creationDate,
        UserStatus status)
    {
        Id = id;
        Email = email;
        Profile = profile;
        Status = status;
        CreationDate = creationDate;
        PasswordChanged = passwordChanged;
    }
}