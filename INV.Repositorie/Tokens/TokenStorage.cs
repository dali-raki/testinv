using Ids.SqlData;
using INV.Domain.Tokens;
using INV.Repositorie.Shared.DbConnection;
using System.Data;
namespace INV.Repositorie.Tokens;

public partial class TokenStorage : ITokenStorage
{
    private readonly string connectionString = ConnectionStringHelper.ConnectionString;

    public async Task<bool> InsertRefreshToken(RefreshToken token)
    {
        return await new SqlQuery(insertTokenCommand, connectionString)
                .AddParameters(
                 ("@aId", token.Id), ("@aUserId", token.UserId),
                 ("@aToken", token.Token), ("@aExpiryDate", token.ExpiryDate),
                 ("@aIsRevoked", token.IsRevoked), ("@aCreateAt", token.CreatedAt),
                 ("@aReplacedByToken", token.ReplacedByToken))
                .ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> UpdateRefreshToken(RefreshToken token)
    {
        return await new SqlQuery(updateTokenCommand, connectionString)
            .AddParameters(
                ("@aId", token.Id),
                ("@aToken", token.Token),
                ("@aExpiryDate", token.ExpiryDate),
                ("@aIsRevoked", token.IsRevoked),
                ("@aCreateAt", token.CreatedAt),
                ("@aReplacedByToken", token.ReplacedByToken))
            .ExecuteNonQueryAsync() > 0;
    }

    public async Task<RefreshToken?> SelectRefreshTokenByToken(string token)
    {
        DataTable dt = await new SqlQuery(selectByToken,connectionString)
            .AddParameters(("@aToken", token))
            .ExecuteDataTableAsync();

        if (dt.Rows.Count == 0)
            return null;

        return fromDataRow(dt.Rows[0]);
    }
}
