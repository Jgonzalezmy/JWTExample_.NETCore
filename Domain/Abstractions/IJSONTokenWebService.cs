using JWTExample_.NETCore.Domain.DTOs;

namespace JWTExample_.NETCore.Domain.Abstractions
{
    public interface IJSONTokenWebService
    {
        AuthenticateResponse GenerateJSONWebToken(AuthenticateRequest request);
    }
}
