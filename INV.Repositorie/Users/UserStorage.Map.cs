using INV.Domain.Users;
using INV.Shared.Extensions;
using System.Data;

namespace INV.Repositorie.Users;

public partial class UserStorage
{
    private static UserInfo createInfoFromDataRow(DataRow row) => new UserInfo(
       row["Id"].AsGuid(),
       row["Email"].AsString(),
       (UserProfile)row["Profile"].AsInt(),
       row["PasswordChanged"].AsBool(),
       row["CreationDate"].AsDateTime(),
       (UserStatus)row["Status"].AsInt());

    private static IEnumerable<UserInfo> createInfoList(DataTable dataTable) =>
        from DataRow row in dataTable.Rows select createInfoFromDataRow(row);
}
