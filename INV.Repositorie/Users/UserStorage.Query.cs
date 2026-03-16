namespace INV.Repositorie.Users;

public partial class UserStorage
{
    private const string insertUserCommand =
        "INSERT users.USERS (Id, Email, Profile, CreationDate) " +
        "VALUES (@aId, @aEmail, @aProfile, @aCreationDate)";

    private const string updateUserCommand =
        "UPDATE users.USERS SET Email = @aEmail, Profile = @aProfile " +
        "WHERE Id = @aId";

    private const string updateStatusCommand =
        "UPDATE users.USERS SET Status = @aStatus WHERE Id = @aId";

    private const string updateLoginAttemptsCommand =
        "UPDATE users.USERS SET LoginAttempts = @aLoginAttempts WHERE Id = @aId";

    private const string selectUserQuery =
        "SELECT Id, Email, Profile, LoginAttempts, Status, CreationDate, PasswordChanged " +
        "FROM users.USERS WHERE Id = @aId AND Status <> -1";

    private const string selectUserByEmailQuery =
        "SELECT Id, Email, Profile, LoginAttempts, Status, CreationDate, PasswordChanged " +
        "FROM users.USERS WHERE Email = @aEmail AND Status <> -1";

    private const string selectAllUsersQuery =
        "SELECT Id, Email, Profile, LoginAttempts, Status, CreationDate, PasswordChanged " +
        "FROM users.USERS WHERE Status <> -1";

    private const string selectLoginAttemptsQuery =
        "SELECT LoginAttempts FROM users.USERS WHERE Id = @aId AND Status <> -1";

    private const string countUserByIdQuery =
        "SELECT COUNT(*) FROM users.USERS WHERE Id = @aId";

    private const string countActiveUserByIdQuery =
        "SELECT COUNT(*) FROM users.USERS WHERE Id = @aId AND Status <> -1";

    private const string countUserByEmailQuery =
        "SELECT COUNT(*) FROM users.USERS WHERE Email = @aEmail";

    private const string countUserByEmailExcludingIdQuery =
        "SELECT COUNT(*) FROM users.USERS WHERE Email = @aEmail AND Id <> @aId";

    private const string deleteUserCommand =
        "UPDATE users.USERS SET Status = -1 WHERE Id = @aId";

    private const string selectPasswordQuery =
        "SELECT Password FROM users.USERS WHERE Id = @aId";

    private const string updatePasswordCommand =
        "UPDATE users.USERS SET Password = @aPassword, PasswordChanged = 1 WHERE Id = @aId";
}
