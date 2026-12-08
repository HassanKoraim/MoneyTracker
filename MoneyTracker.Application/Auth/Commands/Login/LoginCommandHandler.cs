using Humanizer;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MoneyTracker.Application.Auth.Commands.CreateToken;
using MoneyTracker.Application.Auth.Commands.GenerateRefreshToken;
using MoneyTracker.Application.DTOs.UserDTOs;
using MoneyTracker.Application.RepositoryContracts;
using MoneyTracker.Domain.Entities.Identity;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace MoneyTracker.Application.Auth.Commands.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthUserResponseDTO>
    {
        private readonly IAuthRepository _userRepo;
        private readonly IConfiguration _config;
        private readonly IMediator _mediator;
        public LoginCommandHandler(IAuthRepository userRepo, IConfiguration config, IMediator mediator)
        {
            _userRepo = userRepo;
            _config = config;
            _mediator = mediator;
        }
        public async Task<AuthUserResponseDTO> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            User? userFromDb = await _userRepo.Get(u => u.Email == request.loginDto.Email);
            if(userFromDb == null)
            {
                throw new ArgumentException("Email Can't be found");
            }
            if(new PasswordHasher<User>().VerifyHashedPassword(userFromDb, userFromDb.PasswordHash, request.loginDto.Password)
                == PasswordVerificationResult.Failed)
            {
                throw new ArgumentException("Password is in correct!");
            }
            AuthUserResponseDTO authUser = new AuthUserResponseDTO();

            authUser.Token = await _mediator.Send(new CreateTokenCommand(userFromDb));
            authUser.IsAuthenticated = true;
            authUser.Email = request.loginDto.Email;
            authUser.UserName = userFromDb.UserName;
            authUser.Roles = new List<string> { userFromDb.Role.ToString() };
            if (userFromDb.RefreshTokens.Any(t => t.IsActive))
            {
                var activeRefreshToken = userFromDb.RefreshTokens.FirstOrDefault(t => t.IsActive);
                authUser.RefreshToken = activeRefreshToken.Token;
                authUser.RefreshTokenExpiration = activeRefreshToken.ExpiresOn;
            }
            else
            {
                var refreshToken = await _mediator.Send( new GenerateRefreshTokenCommand());
                authUser.RefreshToken = refreshToken.Token;
                authUser.RefreshTokenExpiration = refreshToken.ExpiresOn;
                userFromDb.RefreshTokens.Add(refreshToken);
                await _userRepo.Update(userFromDb);
            }
            return authUser;
        }
      
       
    }
}
