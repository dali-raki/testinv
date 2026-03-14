namespace INV.Repositorie.Tokens;

public partial class TokenStorage
{
    const string insertTokenCommand = @"
     insert into RefreshToken(Id,UserId,Token,ExpiryDate,IsRevoked,CreateAt,ReplacedByToken)
     values(@aId,@aUserId,@aToken,@aExpiryDate,@aIsRevoked,@aCreateAt,@aReplacedByToken)";

    const string updateTokenCommand = @"
     update RefreshToken set Token = @aToken , ExpiryDate = @aExpiryDate,
     IsRevoked = @aIsRevoked,CreateAt = @aCreateAt,ReplacedByToken = @aReplacedByToken
     WHERE Id = @aId";

    const string selectByToken = @"
     select * from RefreshToken WHERE Token = @aToken";
}
