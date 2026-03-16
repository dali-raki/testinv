using INV.Domain.Historys;

namespace INV.Repositorie.Historys;

public interface IHistoryStorage
{
    ValueTask<int> InsertHistory(IHistory history);

    ValueTask<List<History>> SelectHistory(string reference, string referenceType);
}