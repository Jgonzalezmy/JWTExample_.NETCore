namespace JWTExample_.NETCore.Domain.DTOs
{
    public record AuthenticateResponse(string AccessToken, int ExpiresIn);

}
