using System.Transactions;

namespace INV.Shared.Extensions;

public static class ScopeExtension
{
    public static TransactionScope GetScope()
    {
        return new TransactionScope(
                    TransactionScopeOption.Required,
                    new TransactionOptions
                    {
                        IsolationLevel = IsolationLevel.ReadCommitted,
                        Timeout = TimeSpan.FromMinutes(5)
                    },
                    TransactionScopeAsyncFlowOption.Enabled);
    }
}
