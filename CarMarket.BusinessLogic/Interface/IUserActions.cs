using CarMarket.Domains.Models.Base;
using CarMarket.Domains.Models.User;

namespace CarMarket.BusinessLogic.Interface
{
    public interface IUserActions
    {
        List<UserDto> GetAllUsers();
        ResponceMsg ChangeUserRole(int id, UserRoleDto dto);
    }
}
