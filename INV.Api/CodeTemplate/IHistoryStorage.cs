namespace INV.Api.CodeTemplate;

public interface IHistoryStorage
{
    ValueTask<int> InsertHistory(IHistory history);

    ValueTask<List<History>> SelectHistory(string reference, string referenceType);
}