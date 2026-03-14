namespace INV.Api.CodeTemplate;

public interface IHistoryService
{
    ValueTask Add(IHistory history);

    ValueTask<Result<List<History>>> GetHistory(string reference, string referenceType);
}