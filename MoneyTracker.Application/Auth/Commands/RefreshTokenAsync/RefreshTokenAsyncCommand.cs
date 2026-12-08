using MediatR;
using MoneyTracker.Application.DTOs.UserDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoneyTracker.Application.Auth.Commands.RefreshTokenAsync
{
    public record RefreshTokenAsyncCommand(string token) : IRequest<AuthUserResponseDTO>
    {

    }
}
