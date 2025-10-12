using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SevenOClock.AuthAPI.Application.Abstractions;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SevenOClock.AuthAPI.Infrastructure.Security
{
    public class JwtTokenService : ITokenService
    {
        private readonly string _issuer, _audience, _key;
        private readonly int _minutes;

        public JwtTokenService(IConfiguration cfg)
        {
            _issuer = cfg["Jwt:Issuer"]!;
            _audience = cfg["Jwt:Audience"]!;
            _key = cfg["Jwt:Key"]!;
            _minutes = int.Parse(cfg["Jwt:ExpiresMinutes"] ?? "60");
        }

        public string CreateJwt(Guid userId, string phone)
        {
            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.MobilePhone, phone)
        };

            var creds = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key)), SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(_issuer, _audience, claims, expires: DateTime.UtcNow.AddMinutes(_minutes), signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
