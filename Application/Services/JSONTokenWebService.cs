using JWTExample_.NETCore.Domain.Abstractions;
using JWTExample_.NETCore.Domain.DTOs;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JWTExample_.NETCore.Application.Services
{
    public class JSONTokenWebService : IJSONTokenWebService
    {
        private readonly IConfiguration _configuration;
        public JSONTokenWebService(IConfiguration configuration)
        {
            this._configuration = configuration;
        }

        public AuthenticateResponse GenerateJSONWebToken(AuthenticateRequest request)
        {
            // Implement JWT generation logic here
            var secretKey = _configuration["JSONWebTokenConfig:SecretKey"];
            var tokenValidityMins = Convert.ToInt16(_configuration["JSONWebTokenConfig:TokenValidityMins"]);
            var tokenExpiryTimeSpam = DateTime.UtcNow.AddMinutes(tokenValidityMins);

            // Get Claims you want to add in the JWT token  
            var claims = new List<Claim>()
            {
                new Claim("userName", "admin"),
                new Claim("userFullName","Roberto Gómez Bolaños"),
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = tokenExpiryTimeSpam,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!)), SecurityAlgorithms.HmacSha256)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var securityTtoken = tokenHandler.CreateToken(tokenDescriptor);
            var accessToken = tokenHandler.WriteToken(securityTtoken);


            return new AuthenticateResponse(
                AccessToken: accessToken,
                ExpiresIn: (int)tokenExpiryTimeSpam.Subtract(DateTime.UtcNow).TotalSeconds
                );
        }
    }
}
