using Ids.SqlData;
using INV.Domain.Historys;
using INV.Repositorie.Shared.DbConnection;
using INV.Shared.Extensions;
using System.Data;

namespace INV.Repositorie.Historys;

public partial class HistoryStorage: IHistoryStorage
{
    private readonly string connectionString = ConnectionStringHelper.ConnectionString;

    public async ValueTask<int> InsertHistory(IHistory history) =>
        await new SqlQuery(insertHistoryCommand, connectionString)
            .AddParameter("@aReference", history.Reference)
            .AddParameter("@aReferenceType", history.ReferenceType)
            .AddParameter("@aOperation", history.Operation)
            .AddParameter("@aDate", DateTime.Now)
            .AddParameter("@aOperatedBy", history.OperatedBy.HasValue ? history.OperatedBy.Value : DBNull.Value)
            .ExecuteNonQueryAsync();

    public async ValueTask<List<History>> SelectHistory(string reference, string referenceType)
    {
        var dt = await new SqlQuery(selectHistoryQuery, connectionString)
            .AddParameter("@aReference", reference)
            .AddParameter("@aReferenceType", referenceType)
            .ExecuteDataTableAsync();
        return createList(dt);
    }
}