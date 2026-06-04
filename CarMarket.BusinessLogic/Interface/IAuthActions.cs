using CarMarket.Domains.Models.Base;
using CarMarket.Domains.Models.User;

namespace CarMarket.BusinessLogic.Interface
{
    public interface IAuthActions
    {
        ResponceAction LoginActionFlow(UserAuthDto auth);
    }
}
