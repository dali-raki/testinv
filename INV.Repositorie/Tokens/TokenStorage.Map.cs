using INV.Domain.Tokens;
using System.Data;

namespace INV.Repositorie.Tokens;

public partial class TokenStorage
{
    public static RefreshToken fromDataRow(DataRow row) =>
        new RefreshToken
        {
            Id = (Guid)row["Id"],
            UserId = (Guid)row["UserId"],
            Token = (string)row["Token"],
            ExpiryDate = (DateTime)row["ExpiryDate"],
            IsRevoked = (bool)row["IsRevoked"],
            CreatedAt = (DateTime)row["CreateAt"],
            ReplacedByToken = row["ReplacedByToken"]==DBNull.Value?null: (string)row["ReplacedByToken"]
        };
}
