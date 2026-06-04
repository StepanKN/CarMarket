using CarMarket.BusinessLogic.Core.User;
using CarMarket.BusinessLogic.Interface;
using CarMarket.Domains.Models.Base;
using CarMarket.Domains.Models.User;

namespace CarMarket.BusinessLogic.Functions.User
{
    public class UserFlow : UserActions, IUserActions
    {
        public List<UserDto> GetAllUsers()
        {
            return FetchAllUsers();
        }

        public ResponceMsg ChangeUserRole(int id, UserRoleDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Role))
                return new ResponceMsg { IsSuccess = false, Message = "Role is required." };

            var updated = UpdateUserRole(id, dto.Role);
            return updated
                ? new ResponceMsg { IsSuccess = true, Message = "User role updated successfully." }
                : new ResponceMsg { IsSuccess = false, Message = "User not found or invalid role." };
        }
    }
}
