using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(RACDatabaseContext context) : base(context)
        {

        }

        public async Task<User> GetUserByApplicationUserIdAsync(string applicationUserId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.ApplicationUserId == applicationUserId);

            return user;
        }
    }
}
