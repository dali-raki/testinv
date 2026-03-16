using Ids.SqlData;
using INV.Domain.Users;
using INV.Repositorie.Shared.DbConnection;
using INV.Shared.Extensions;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace INV.Repositorie.Users;


public partial class UserStorage: IUserStorage
{
    private readonly string connectionString = ConnectionStringHelper.ConnectionString;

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

    public async ValueTask<string> SelectPassword(Guid id)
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

