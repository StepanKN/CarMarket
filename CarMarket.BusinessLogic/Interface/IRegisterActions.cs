using CarMarket.Domains.Models.Base;
using CarMarket.Domains.Models.User;

namespace CarMarket.BusinessLogic.Interface
{
    public interface IRegisterActions
    {
        ResponceAction RegisterActionFlow(UserRegisterDto dto);
    }
}
