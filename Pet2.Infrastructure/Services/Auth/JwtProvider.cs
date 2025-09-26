using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Pet2.Domain.Models;
using Pet2.UseCase.Auth;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Infrastructure.Services.Auth
{
    public class JwtProvider : IJwtProvider
    {
        private readonly JwtOptions jwtOptions;
        public JwtProvider(IOptions<JwtOptions> options)
        {
            jwtOptions = options.Value;
        }
        public string GenerateToken(User user)
        {
            Claim[] claims = new Claim[] {
                new Claim("userId", user.Id.ToString()),
                new Claim("userEmail", user.Email.ToString()) 
            };

            var signingCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                signingCredentials: signingCredentials,
                //expires: DateTime.UtcNow.AddMinutes(jwtOptions.ExpiresMinutes)
                expires: DateTime.UtcNow.AddHours(jwtOptions.ExpiresHours)
                );
            var tokenValue = new JwtSecurityTokenHandler().WriteToken(token);
            return tokenValue;
        }
    }
}
