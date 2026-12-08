using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MoneyTracker.Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MoneyTracker.Application.Auth.Commands.CreateToken
{
    public class CreateTokenCommandHandler: IRequestHandler<CreateTokenCommand, string>
    {
        private readonly IConfiguration _config;
        public CreateTokenCommandHandler(IConfiguration config)
        {
            _config = config;
        }
        public async Task<string> Handle(CreateTokenCommand request, CancellationToken cancellationToken)
        {
            var Claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, request.user.Email),
                new Claim(ClaimTypes.NameIdentifier, request.user.Id),
                new Claim(ClaimTypes.Role, request.user.Role.ToString())
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["AppSettings:Token"]!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);
            var tokenDescriptor = new JwtSecurityToken
                (
                    issuer: _config["AppSettings:Issuer"],
                    audience: _config["AppSettings:Audience"],
                    claims: Claims,
                    expires: DateTime.UtcNow.AddMinutes(1),
                    signingCredentials: creds
                );
            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }
    }
}
