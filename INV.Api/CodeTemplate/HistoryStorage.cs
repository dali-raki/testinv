namespace INV.Api.CodeTemplate;

public class HistoryStorage(IConfiguration configuration) : IHistoryStorage
{
    private readonly string connectionString =
        configuration.GetConnectionString("users") ?? throw new("Chaine de connexion introuvable");

    private const string insertHistoryCommand =
        "INSERT history.LOGS (Reference, ReferenceType, Operation, Date, OperatedBy) " +
        "VALUES (@aReference, @aReferenceType, @aOperation, @aDate, @aOperatedBy)";

    private const string selectHistoryQuery =
        "SELECT Id, Reference, ReferenceType, Operation, Date, OperatedBy " +
        "FROM history.LOGS WHERE Reference = @aReference AND ReferenceType = @aReferenceType " +
        "ORDER BY Date DESC";

    private static History createFromDataRow(DataRow row) => new History(
        row["Id"].AsLong(),
        row["Reference"].AsString(),
        row["ReferenceType"].AsString(),
        row["Operation"].AsString(),
        row["Date"].AsDateTime(),
        row["OperatedBy"] == DBNull.Value ? null : row["OperatedBy"].AsGuid());

    private static List<History> createList(DataTable dataTable) =>
        (from DataRow row in dataTable.Rows select createFromDataRow(row)).ToList();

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