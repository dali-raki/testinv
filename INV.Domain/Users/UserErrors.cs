using Ids.Shared.ErrorHandling;

namespace INV.Domain.Users;

public static class UserErrors
{
    public static Error IdAlreadyExists => Error.Conflict("UserError.IdAlreadyExists", "Cet identifiant est déjà utilisé");
    public static Error EmailAlreadyExists => Error.Conflict("UserError.EmailAlreadyExists", "Cet email est déjà utilisé");
    public static Error CreatetUserFailed => Error.Failure("UserError.CreatetUserFailed", "Echec de la création de l'utilisateur");
    public static Error UserNotFound => Error.NotFound("UserError.UserNotFound", "Utilisateur introuvable");
    public static Error UpdateUserFailed => Error.Failure("UserError.UpdateUserFailed", "Echec de la mise à jour de l'utilisateur");
    public static Error LockUserFailed => Error.Failure("UserError.LockUserFailed", "Echec du verrouillage de l'utilisateur");
    public static Error ActivateUserFailed => Error.Failure("UserError.ActivateUserFailed", "Echec de l'activation de l'utilisateur");
    public static Error IncrementLoginAttemptsFailed => Error.Failure("UserError.IncrementLoginAttemptsFailed", "Echec de l'incrémentation des tentatives de connexion");
    public static Error ResetLoginAttemptsFailed => Error.Failure("UserError.ResetLoginAttemptsFailed", "Echec de la réinitialisation des tentatives de connexion");
    public static Error SetPasswordFailed => Error.Failure("UserError.SetPasswordFailed", "Echec de la mise à jour du mot de passe");
    public static Error DeleteUserFailed => Error.Failure("UserError.DeleteUserFailed", "Echec de la suppression de l'utilisateur");
}