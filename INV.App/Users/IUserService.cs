using Ids.Shared.ErrorHandling;
using INV.Domain.Users;

namespace INV.App.Users;

public interface IUserService
{
    ValueTask<Result> CreateUser(IUser user);

    ValueTask<Result> UpdateUser(IUser user);

    ValueTask<Result> LockUser(Guid id);

    ValueTask<Result> ActivateUser(Guid id);

    ValueTask<Result> IncrementLoginAttempts(Guid id);

    ValueTask<Result> ResetLoginAttempts(Guid id);

    ValueTask<Result> SetPassword(Guid id, string password);

    ValueTask<Result> DeleteUser(Guid id);

    ValueTask<Result<UserInfo>> GetUser(Guid id);

    ValueTask<Result<UserInfo>> GetUserByEmail(string email);

    ValueTask<Result<IEnumerable<UserInfo>>> GetAllUsers();

    ValueTask<Result<string>> GetPassword(Guid id);
}