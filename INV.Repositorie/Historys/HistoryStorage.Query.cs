using System;
using System.Collections.Generic;
using System.Text;

namespace INV.Repositorie.Historys;

public partial class HistoryStorage
{
    private const string insertHistoryCommand =
        "INSERT history.LOGS (Reference, ReferenceType, Operation, Date, OperatedBy) " +
        "VALUES (@aReference, @aReferenceType, @aOperation, @aDate, @aOperatedBy)";

    private const string selectHistoryQuery =
        "SELECT Id, Reference, ReferenceType, Operation, Date, OperatedBy " +
        "FROM history.LOGS WHERE Reference = @aReference AND ReferenceType = @aReferenceType " +
        "ORDER BY Date DESC";
}
