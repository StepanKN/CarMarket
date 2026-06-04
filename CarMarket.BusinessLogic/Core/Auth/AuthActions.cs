using CarMarket.DataAccess.Context;
using CarMarket.Domains.Entities.User;
using CarMarket.Domains.Models.User;
using CarMarket.BusinessLogic.Structure;

namespace CarMarket.BusinessLogic.Core.Auth
{
    public class AuthActions
    {
        internal UserData? ValidateLoginExecution(UserAuthDto data)
        {
            var hashedPassword = PasswordHasher.Hash(data.Password);

            using var db = new UserContext();
            return db.Users.FirstOrDefault(u =>
                (u.UserName == data.Login || u.Email == data.Login) &&
                u.Password == hashedPassword &&
                u.IsActive);
        }

        internal string GenerateUserToken(UserData user)
        {
            var tokenService = new TokenService();
            return tokenService.GenerateToken(user.Id, user.UserName, user.Role.ToString());
        }
    }
}
