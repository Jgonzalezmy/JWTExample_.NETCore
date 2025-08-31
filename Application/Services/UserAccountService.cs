using JWTExample_.NETCore.Domain.Abstractions;
using JWTExample_.NETCore.Domain.DTOs;

namespace JWTExample_.NETCore.Application.Services
{
    public class UserAccountService : IUserAccountService
    {
        private readonly IJSONTokenWebService _jSONTokenWebService;
        public UserAccountService(IJSONTokenWebService jSONTokenWebService)
        {
            _jSONTokenWebService = jSONTokenWebService;
        }

        public AuthenticateResponse Authentication(AuthenticateRequest authenticateRequest)
        {
            if (IsUserAuthenticated(authenticateRequest))
                return _jSONTokenWebService.GenerateJSONWebToken(authenticateRequest);

            return new AuthenticateResponse(string.Empty, 0); // return empty token
        }

        private bool IsUserAuthenticated(AuthenticateRequest authenticateRequest)
        {
            //Here you can check the user from the database and verify the password
            if (authenticateRequest.Email == "admin" && authenticateRequest.Password == "admin")
                return true;

            return false;
        }
    }
}
