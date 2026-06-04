using CarMarket.BusinessLogic.Core.Auth;
using CarMarket.BusinessLogic.Interface;
using CarMarket.Domains.Models.Base;
using CarMarket.Domains.Models.User;

namespace CarMarket.BusinessLogic.Functions.Auth
{
    public class AuthFlow : AuthActions, IAuthActions
    {
        public ResponceAction LoginActionFlow(UserAuthDto auth)
        {
            var user = ValidateLoginExecution(auth);
            if (user == null)
                return new ResponceAction
                {
                    IsSuccess = false,
                    Message = "Invalid username/email or password."
                };

            var token = GenerateUserToken(user);
            return new ResponceAction
            {
                IsSuccess = true,
                Message = token,
                Id = user.Id
            };
        }
    }
}
