using CarMarket.BusinessLogic.Core.Auth;
using CarMarket.BusinessLogic.Interface;
using CarMarket.Domains.Models.Base;
using CarMarket.Domains.Models.User;

namespace CarMarket.BusinessLogic.Functions.Auth
{
    public class RegisterFlow : RegisterActions, IRegisterActions
    {
        public ResponceAction RegisterActionFlow(UserRegisterDto dto)
        {
            var (isValid, message) = ValidateRegisterData(dto);
            if (!isValid)
                return new ResponceAction { IsSuccess = false, Message = message };

            var user = CreateUserEntity(dto);
            var id = PersistUser(user);

            return new ResponceAction
            {
                IsSuccess = true,
                Message = "Registration successful.",
                Id = id
            };
        }
    }
}
