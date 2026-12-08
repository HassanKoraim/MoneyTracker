using MediatR;
using MoneyTracker.Application.Auth.Commands.CreateToken;
using MoneyTracker.Application.Auth.Commands.GenerateRefreshToken;
using MoneyTracker.Application.DTOs.UserDTOs;
using MoneyTracker.Application.RepositoryContracts;
using MoneyTracker.Domain.Entities.Identity;
using OfficeOpenXml.FormulaParsing.LexicalAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MoneyTracker.Application.Auth.Commands.RefreshTokenAsync
{
    public class RefreshTokenAsyncCommandHandler : IRequestHandler<RefreshTokenAsyncCommand,AuthUserResponseDTO>
    {
        private readonly IAuthRepository _userRepo;
        private readonly IMediator _mediator;
        public RefreshTokenAsyncCommandHandler(IAuthRepository userRepo, IMediator mediator)
        {
            _userRepo = userRepo;
            _mediator = mediator;
        }

        public async Task<AuthUserResponseDTO> Handle(RefreshTokenAsyncCommand request, CancellationToken cancellationToken)
        {
            var authModel = new AuthUserResponseDTO();
            var userFromDb = await _userRepo.Get(u => u.RefreshTokens.Any(r => r.Token == request.token));
            if (userFromDb == null)
            {
                authModel.message = "Invalid Token";
                return authModel;
            }
            var refreshToken = userFromDb.RefreshTokens.Single(t => t.Token == request.token);
            if (!refreshToken.IsActive)
            {
                //authModel.IsAuthenticated = false;
                authModel.message = "Inactive Token";
                return authModel;
            }
            refreshToken.RevokedOn = DateTime.UtcNow;
            var newRefreshToken = await _mediator.Send( new GenerateRefreshTokenCommand());
            userFromDb.RefreshTokens.Add(newRefreshToken);
            await _userRepo.Update(userFromDb);

            authModel.IsAuthenticated = true;
            authModel.Token = await _mediator.Send(new CreateTokenCommand(userFromDb));
            authModel.RefreshToken = newRefreshToken.Token;
            authModel.Email = userFromDb.Email;
            authModel.UserName = userFromDb.UserName;
            authModel.RefreshTokenExpiration = newRefreshToken.ExpiresOn;
            return authModel;
        }


    }
}
