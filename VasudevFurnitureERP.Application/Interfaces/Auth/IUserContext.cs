namespace VasudevFurnitureERP.Application.Interfaces.Auth;

public interface IUserContext
{
    long GetUserId();
    string GetUserName();
    string GetUserRole();
}
