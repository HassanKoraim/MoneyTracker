using MediatR;
using MoneyTracker.Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoneyTracker.Application.Auth.Commands.GenerateRefreshToken
{
    public record GenerateRefreshTokenCommand : IRequest<RefreshToken>
    {
    }
}
