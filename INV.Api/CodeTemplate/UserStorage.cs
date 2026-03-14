namespace INV.Api.CodeTemplate;

public class UserStorage(IConfiguration configuration) : IUserStorage
{
    private readonly string connectionString =
        configuration.GetConnectionString("users") ?? throw new("Chaine de connexion introuvable");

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

    private static UserInfo createInfoFromDataRow(DataRow row) => new UserInfo(
        row["Id"].AsGuid(),
        row["Email"].AsString(),
        (UserProfile)row["Profile"].AsInt(),
        row["PasswordChanged"].AsBool(),
        row["CreationDate"].AsDateTime(),
        (UserStatus)row["Status"].AsInt());

    private static IEnumerable<UserInfo> createInfoList(DataTable dataTable) =>
        from DataRow row in dataTable.Rows select createInfoFromDataRow(row);

    public async ValueTask<int> InsertUser(IUser user) =>
        await new SqlQuery(insertUserCommand, connectionString)
            .AddParameter("@aId", user.Id)
            .AddParameter("@aEmail", user.Email)
            .AddParameter("@aProfile", (int)user.Profile)
            .AddParameter("@aCreationDate", DateTime.Now)
            .ExecuteNonQueryAsync();

    public async ValueTask<int> UpdateUser(IUser user) =>
        await new SqlQuery(updateUserCommand, connectionString)
            .AddParameter("@aId", user.Id)
            .AddParameter("@aEmail", user.Email)
            .AddParameter("@aProfile", (int)user.Profile)
            .ExecuteNonQueryAsync();

    public async ValueTask<int> UpdateStatus(Guid id, UserStatus status) =>
        await new SqlQuery(updateStatusCommand, connectionString)
            .AddParameter("@aId", id)
            .AddParameter("@aStatus", (int)status)
            .ExecuteNonQueryAsync();

    public async ValueTask<int> UpdateLoginAttempts(Guid id, int attempts) =>
        await new SqlQuery(updateLoginAttemptsCommand, connectionString)
            .AddParameter("@aId", id)
            .AddParameter("@aLoginAttempts", attempts)
            .ExecuteNonQueryAsync();

    public async ValueTask<UserInfo?> SelectUserById(Guid id)
    {
        var dt = await new SqlQuery(selectUserQuery, connectionString)
            .AddParameter("@aId", id)
            .ExecuteDataTableAsync();
        return dt.Rows.Count == 0 ? null : createInfoFromDataRow(dt.Rows[0]);
    }

    public async ValueTask<UserInfo?> SelectUserByEmail(string email)
    {
        var dt = await new SqlQuery(selectUserByEmailQuery, connectionString)
            .AddParameter("@aEmail", email)
            .ExecuteDataTableAsync();
        return dt.Rows.Count == 0 ? null : createInfoFromDataRow(dt.Rows[0]);
    }

    public async ValueTask<IEnumerable<UserInfo>> SelectAllUsers()
    {
        var dt = await new SqlQuery(selectAllUsersQuery, connectionString)
            .ExecuteDataTableAsync();
        return createInfoList(dt);
    }

    public async ValueTask<int?> SelectLoginAttempts(Guid id)
    {
        var result = await new SqlQuery(selectLoginAttemptsQuery, connectionString)
            .AddParameter("@aId", id)
            .ExecuteScalarAsync();
        return result == null || result == DBNull.Value ? null : (int)result;
    }

    public async ValueTask<bool> UserExists(Guid id)
    {
        var count = await new SqlQuery(countUserByIdQuery, connectionString)
            .AddParameter("@aId", id)
            .ExecuteScalarAsync();
        return (int)(count ?? 0) > 0;
    }

    public async ValueTask<bool> UserExistsAndActive(Guid id)
    {
        var count = await new SqlQuery(countActiveUserByIdQuery, connectionString)
            .AddParameter("@aId", id)
            .ExecuteScalarAsync();
        return (int)(count ?? 0) > 0;
    }

    public async ValueTask<bool> EmailExists(string email)
    {
        var count = await new SqlQuery(countUserByEmailQuery, connectionString)
            .AddParameter("@aEmail", email)
            .ExecuteScalarAsync();
        return (int)(count ?? 0) > 0;
    }

    public async ValueTask<bool> EmailExistsForOtherUser(string email, Guid id)
    {
        var count = await new SqlQuery(countUserByEmailExcludingIdQuery, connectionString)
            .AddParameter("@aEmail", email)
            .AddParameter("@aId", id)
            .ExecuteScalarAsync();
        return (int)(count ?? 0) > 0;
    }

    public async ValueTask<int> SetPassword(Guid id, string password) =>
        await new SqlQuery(updatePasswordCommand, connectionString)
            .AddParameter("@aId", id)
            .AddParameter("@aPassword", password)
            .ExecuteNonQueryAsync();

    public async ValueTask<Result<string>> SelectPassword(Guid id)
    {
        return await new SqlQuery(selectPasswordQuery, connectionString)
            .AddParameter("@aId", id)
            .ExecuteScalarAsync("");
    }

    public async ValueTask<int> DeleteUser(Guid id) =>
        await new SqlQuery(deleteUserCommand, connectionString)
            .AddParameter("@aId", id)
            .ExecuteNonQueryAsync();
}