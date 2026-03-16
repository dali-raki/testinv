using Ids.Shared.ErrorHandling;
using INV.App.Historys;
using INV.Domain.Historys;
using INV.Repositorie.Historys;
using Microsoft.Extensions.Logging;

namespace INV.Core.Historys;

public class HistoryService(IHistoryStorage historyStorage, ILogger<HistoryService> logger)
    : IHistoryService
{
    public async ValueTask Add(IHistory history)
    {
        var insertedRows = await historyStorage.InsertHistory(history);
        if (insertedRows == 0)
            throw new Exception("Echec de l'enregistrement de l'historique");
    }

    public async ValueTask<Result<List<History>>> GetHistory(string reference, string referenceType)
    {
        try
        {
            var history = await historyStorage.SelectHistory(reference, referenceType);
            return Result.Success(history);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, exception.Message);
            return Error.Exception(exception);
        }
    }
}