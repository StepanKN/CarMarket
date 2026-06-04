using CarMarket.DataAccess.Context;
using CarMarket.Domains.Entities.User;
using CarMarket.Domains.Models.User;
using CarMarket.BusinessLogic.Structure;

namespace CarMarket.BusinessLogic.Core.Auth
{
    public class RegisterActions
    {
        internal (bool isValid, string message) ValidateRegisterData(UserRegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.UserName))
                return (false, "Username is required.");

            if (string.IsNullOrWhiteSpace(dto.Email))
                return (false, "Email is required.");

            if (string.IsNullOrWhiteSpace(dto.Password))
                return (false, "Password is required.");

            using var db = new UserContext();

            if (db.Users.Any(u => u.Email == dto.Email))
                return (false, "Email is already registered.");

            if (db.Users.Any(u => u.UserName == dto.UserName))
                return (false, "Username is already taken.");

            return (true, string.Empty);
        }

        internal UserData CreateUserEntity(UserRegisterDto dto)
        {
            return new UserData
            {
                UserName = dto.UserName,
                Email = dto.Email,
                Password = PasswordHasher.Hash(dto.Password),
                Phone = dto.Phone,
                RegisteredOn = DateTime.UtcNow,
                LastLogin = DateTime.UtcNow,
                IsActive = true,
                Role = UserRole.User
            };
        }

        internal int PersistUser(UserData user)
        {
            using var db = new UserContext();
            db.Users.Add(user);
            db.SaveChanges();
            return user.Id;
        }
    }
}
