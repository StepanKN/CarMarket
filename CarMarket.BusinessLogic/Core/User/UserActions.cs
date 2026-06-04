using CarMarket.DataAccess.Context;
using CarMarket.Domains.Entities.User;
using CarMarket.Domains.Models.User;
using Microsoft.EntityFrameworkCore;

namespace CarMarket.BusinessLogic.Core.User
{
    public class UserActions
    {
        internal List<UserDto> FetchAllUsers()
        {
            using var db = new UserContext();
            return db.Users
                .OrderBy(u => u.Id)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    Email = u.Email,
                    Phone = u.Phone,
                    Role = u.Role.ToString(),
                    IsActive = u.IsActive,
                    RegisteredOn = u.RegisteredOn
                })
                .ToList();
        }

        internal bool UpdateUserRole(int id, string role)
        {
            if (!Enum.TryParse<UserRole>(role, ignoreCase: true, out var parsedRole))
                return false;

            using var db = new UserContext();
            var user = db.Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return false;

            user.Role = parsedRole;
            db.Entry(user).State = EntityState.Modified;
            db.SaveChanges();
            return true;
        }
    }
}
