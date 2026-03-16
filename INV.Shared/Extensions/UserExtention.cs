using System.Security.Claims;

namespace INV.Shared.Extensions;

public static class UserExtention
{
    public static string Id(this ClaimsPrincipal user) =>
        user != null && user.HasClaim(c => c.Type == "UserId") ?
            user.Claims.First(c => c.Type == "UserId").Value :
            "";

    public static string Email(this ClaimsPrincipal user) =>
        user != null && user.HasClaim(c => c.Type == "UserId") ?
            user.Claims.First(c => c.Type == "UserId").Value :
            "";

    public static string Name(this ClaimsPrincipal user) =>
        user != null && user.HasClaim(c => c.Type == ClaimTypes.Name) ?
            user.Claims.First(c => c.Type == ClaimTypes.Name).Value :
            "";

    public static string Staff(this ClaimsPrincipal user) =>
        user != null && user.HasClaim(c => c.Type == "Staff") ?
            user.Claims.First(c => c.Type == "Staff").Value :
            "";

    public static string PIC(this ClaimsPrincipal user) =>
        user != null && user.HasClaim(c => c.Type == "PIC") ?
            user.Claims.First(c => c.Type == "PIC").Value :
            "";

    public static string NodeCode(this ClaimsPrincipal user) =>
        user != null && user.HasClaim(c => c.Type == "NodeCode") ?
            user.Claims.First(c => c.Type == "NodeCode").Value :
            "";

    public static string NodeName(this ClaimsPrincipal user) =>
        user != null && user.HasClaim(c => c.Type == "NodeName") ?
            user.Claims.First(c => c.Type == "NodeName").Value :
            "";

    public static string Profile(this ClaimsPrincipal user)
    {
        if (user == null)
            return string.Empty;

        if (user.IsInRole("MainManager"))
            return "MainManager";
        if (user.IsInRole("ViceRecteurRelex"))
            return "MainManager";
        if (user.IsInRole("ErasmusOfficierManager"))
            return "ErasmusOfficierManager";

        if (user.IsInRole("MobiliteMainManager"))
            return "MobiliteMainManager";

        if (user.IsInRole("Admin"))
            return "Admin";
        if (user.IsInRole("Intern"))
            return "Intern";
        if (user.IsInRole("Partner"))
            return "Partner";
        if (user.IsInRole("Erasmus"))
            return "Erasmus";
        if (user.IsInRole("Mobilite"))
            return "Mobilite";
        if (user.IsInRole("Organisation"))
            return "Organisation";

        return string.Empty;
    }
}