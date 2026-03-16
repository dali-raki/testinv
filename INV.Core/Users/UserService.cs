using Ids.Shared.ErrorHandling;
using INV.App.Historys;
using INV.App.Users;
using INV.Domain.Historys;
using INV.Domain.Users;
using INV.Repositorie.Users;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;
using System.Transactions;

namespace INV.Core.Users;

public class UserService(
    IUserStorage userStorage,
    IHistoryService historyService,
    ILogger<UserService> logger) : IUserService
{
    private static readonly Regex emailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static Result validateUser(IUser user)
    {
        List<Error> errors = [];

        if (user.Id == Guid.Empty)
            errors.Add(Error.Validation("Id utilisateur non valide"));
        if (string.IsNullOrWhiteSpace(user.Email) || !emailRegex.IsMatch(user.Email))
            errors.Add(Error.Validation("Email non valide"));

        return errors.Any()
            ? Result.Failure(errors)
            : Result.Success();
    }

    private async ValueTask logHistory(string reference, string operation) =>
        await historyService.Add(new HistoryEntry(reference, ReferenceTypes.User, operation, null));

    private async ValueTask<Result<int>> getLoginAttempts(Guid id)
    {
        var attempts = await userStorage.SelectLoginAttempts(id);
        return attempts is null
            ? UserErrors.UserNotFound
            : Result.Success(attempts.Value);
    }

    public async ValueTask<Result> CreateUser(IUser user)
    {
        var validationResult = validateUser(user);
        if (validationResult.IsFailure)
            return validationResult;

        if (await userStorage.UserExists(user.Id))
            return UserErrors.IdAlreadyExists;
        if (await userStorage.EmailExists(user.Email))
            return UserErrors.EmailAlreadyExists;

        using TransactionScope scope = new(TransactionScopeAsyncFlowOption.Enabled);
        try
        {
            var insertedRows = await userStorage.InsertUser(user);
            if (insertedRows == 0)
                return UserErrors.CreatetUserFailed;

            await logHistory(user.Id.ToString(), UserOperations.Create);

            scope.Complete();
            return Result.Success();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, exception.Message);
            return Error.Exception(exception);
        }
    }

    public async ValueTask<Result> UpdateUser(IUser user)
    {
        var validationResult = validateUser(user);
        if (validationResult.IsFailure)
            return validationResult;

        if (await userStorage.UserExists(user.Id) == false)
            return UserErrors.UserNotFound;

        if (await userStorage.EmailExistsForOtherUser(user.Email, user.Id))
            return UserErrors.EmailAlreadyExists;

        using TransactionScope scope = new(TransactionScopeAsyncFlowOption.Enabled);
        try
        {
            var updatedRows = await userStorage.UpdateUser(user);
            if (updatedRows == 0)
                return UserErrors.UpdateUserFailed;

            await logHistory(user.Id.ToString(), UserOperations.Update);

            scope.Complete();
            return Result.Success();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, exception.Message);
            return Error.Exception(exception);
        }
    }

    private async ValueTask<Result> updateUserStatus(Guid id, UserStatus status, Error error, string operation)
    {
        using TransactionScope scope = new(TransactionScopeAsyncFlowOption.Enabled);
        try
        {
            var updatedRows = await userStorage.UpdateStatus(id, status);
            if (updatedRows == 0) return error;

            await logHistory(id.ToString(), operation);

            scope.Complete();
            return Result.Success();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, exception.Message);
            return Error.Exception(exception);
        }
    }

    public async ValueTask<Result> LockUser(Guid id) =>
        await updateUserStatus(id, UserStatus.Locked,
            UserErrors.LockUserFailed,
            UserOperations.Lock);

    public async ValueTask<Result> ActivateUser(Guid id) =>
        await updateUserStatus(id, UserStatus.Active,
            UserErrors.ActivateUserFailed,
            UserOperations.Activate);

    public async ValueTask<Result> IncrementLoginAttempts(Guid id)
    {
        var attemptsResult = await getLoginAttempts(id);
        if (attemptsResult.IsFailure)
            return attemptsResult;

        using TransactionScope scope = new(TransactionScopeAsyncFlowOption.Enabled);
        try
        {
            var updatedRows = await userStorage.UpdateLoginAttempts(id, attemptsResult.Value + 1);
            if (updatedRows == 0)
                return UserErrors.IncrementLoginAttemptsFailed;

            await logHistory(id.ToString(), UserOperations.IncrementLoginAttempts);

            scope.Complete();
            return Result.Success();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, exception.Message);
            return Error.Exception(exception);
        }
    }

    public async ValueTask<Result> ResetLoginAttempts(Guid id)
    {
        if (await userStorage.UserExistsAndActive(id) == false)
            return UserErrors.UserNotFound;

        using TransactionScope scope = new(TransactionScopeAsyncFlowOption.Enabled);
        try
        {
            var updatedRows = await userStorage.UpdateLoginAttempts(id, 0);
            if (updatedRows == 0)
                return UserErrors.ResetLoginAttemptsFailed;

            await logHistory(id.ToString(), UserOperations.ResetLoginAttempts);

            scope.Complete();
            return Result.Success();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, exception.Message);
            return Error.Exception(exception);
        }
    }

    public async ValueTask<Result> SetPassword(Guid id, string password)
    {
        using TransactionScope scope = new(TransactionScopeAsyncFlowOption.Enabled);
        try
        {
            var updatedRows = await userStorage.SetPassword(id, password);
            if (updatedRows == 0)
                return UserErrors.SetPasswordFailed;

            await logHistory(id.ToString(), UserOperations.SetPassword);

            scope.Complete();
            return Result.Success();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, exception.Message);
            return Error.Exception(exception);
        }
    }

    public async ValueTask<Result> DeleteUser(Guid id)
    {
        using TransactionScope scope = new(TransactionScopeAsyncFlowOption.Enabled);
        try
        {
            var deletedRows = await userStorage.DeleteUser(id);
            if (deletedRows == 0)
                return UserErrors.DeleteUserFailed;

            await logHistory(id.ToString(), UserOperations.Delete);

            scope.Complete();
            return Result.Success();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, exception.Message);
            return Error.Exception(exception);
        }
    }

    public async ValueTask<Result<UserInfo>> GetUser(Guid id)
    {
        try
        {
            var user = await userStorage.SelectUserById(id);
            return user is null
                ? UserErrors.UserNotFound
                : Result.Success(user);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, exception.Message);
            return Error.Exception(exception);
        }
    }

    public async ValueTask<Result<UserInfo>> GetUserByEmail(string email)
    {
        try
        {
            var user = await userStorage.SelectUserByEmail(email);
            return user is null
                ? UserErrors.UserNotFound
                : Result.Success(user);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, exception.Message);
            return Error.Exception(exception);
        }
    }

    public async ValueTask<Result<IEnumerable<UserInfo>>> GetAllUsers()
    {
        try
        {
            var users = await userStorage.SelectAllUsers();
            return Result.Success(users);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, exception.Message);
            return Error.Exception(exception);
        }
    }

    public async ValueTask<Result<string>> GetPassword(Guid id)
    {
        try
        {
            return await userStorage.SelectPassword(id);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, exception.Message);
            return Error.Exception(exception);
        }
    }
}