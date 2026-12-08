using MediatR;
using MoneyTracker.Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoneyTracker.Application.Auth.Commands.CreateToken
{
    public record CreateTokenCommand(User user) : IRequest<string>
    {
    }
}
