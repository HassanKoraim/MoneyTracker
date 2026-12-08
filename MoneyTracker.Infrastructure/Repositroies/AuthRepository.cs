using Microsoft.EntityFrameworkCore;
using MoneyTracker.Application.RepositoryContracts;
using MoneyTracker.Domain.Entities;
using MoneyTracker.Domain.Entities.Identity;
using MoneyTracker.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoneyTracker.Infrastructure.Repositroies
{
    public class AuthRepository : Repository<User>, IAuthRepository
    {
        private readonly ApplicationDbContext _context;
        public AuthRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<User> Update(User user)
        {
            var userFromDb = await Get(c => c.Id == user.Id);
            userFromDb.RefreshTokens = user.RefreshTokens;
            await _context.SaveChangesAsync();
            return user;
        }

    }
}
