using INV.Domain.Historys;
using INV.Shared.Extensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace INV.Repositorie.Historys;

public partial class HistoryStorage
{
    private static History createFromDataRow(DataRow row) => new History(
    row["Id"].AsLong(),
    row["Reference"].AsString(),
    row["ReferenceType"].AsString(),
    row["Operation"].AsString(),
    row["Date"].AsDateTime(),
    row["OperatedBy"] == DBNull.Value ? null : row["OperatedBy"].AsGuid());

    private static List<History> createList(DataTable dataTable) =>
        (from DataRow row in dataTable.Rows select createFromDataRow(row)).ToList();
}
