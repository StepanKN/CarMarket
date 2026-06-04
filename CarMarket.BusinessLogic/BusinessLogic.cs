using CarMarket.BusinessLogic.Functions.Auth;
using CarMarket.BusinessLogic.Functions.Car;
using CarMarket.BusinessLogic.Functions.User;
using CarMarket.BusinessLogic.Interface;

namespace CarMarket.BusinessLogic
{
    public class BusinessLogic
    {
        public IAuthActions GetAuthActions() => new AuthFlow();
        public IRegisterActions GetRegisterActions() => new RegisterFlow();
        public ICarActions GetCarActions() => new CarFlow();
        public IUserActions GetUserActions() => new UserFlow();
    }
}
