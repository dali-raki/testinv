using INV.Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace INV.Repositorie.Users;


public interface IUserStorage
{
    ValueTask<int> InsertUser(IUser user);

    ValueTask<int> UpdateUser(IUser user);

    ValueTask<int> UpdateStatus(Guid id, UserStatus status);

    ValueTask<int> UpdateLoginAttempts(Guid id, int attempts);

    ValueTask<UserInfo?> SelectUserById(Guid id);

    ValueTask<UserInfo?> SelectUserByEmail(string email);

    ValueTask<IEnumerable<UserInfo>> SelectAllUsers();

    ValueTask<int?> SelectLoginAttempts(Guid id);

    ValueTask<bool> UserExists(Guid id);

    ValueTask<bool> UserExistsAndActive(Guid id);

    ValueTask<bool> EmailExists(string email);

    ValueTask<bool> EmailExistsForOtherUser(string email, Guid id);

    ValueTask<int> SetPassword(Guid id, string password);

    ValueTask<string> SelectPassword(Guid id);

    ValueTask<int> DeleteUser(Guid id);
}
