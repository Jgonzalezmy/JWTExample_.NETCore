using JWTExample_.NETCore.Domain.DTOs;

namespace JWTExample_.NETCore.Domain.Abstractions
{
    public interface IUserAccountService
    {
        AuthenticateResponse Authentication(AuthenticateRequest authenticateRequest);
    }
}
