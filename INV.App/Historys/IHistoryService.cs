using Ids.Shared.ErrorHandling;
using INV.Domain.Historys;

namespace INV.App.Historys;

public interface IHistoryService
{
    ValueTask Add(IHistory history);

    ValueTask<Result<List<History>>> GetHistory(string reference, string referenceType);
}