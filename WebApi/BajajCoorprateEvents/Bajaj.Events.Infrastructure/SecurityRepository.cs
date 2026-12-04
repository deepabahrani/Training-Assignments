using Bajaj.Events.Application.Contracts;
using Bajaj.Events.Dal;
using Bajaj.Events.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Events.Infrastructure
{
    public class SecurityRepository(BajajEventsDbContext _dbContext) : ISecurityRepository
    {

        public async Task<User> AuthenticateCredentials(string userName)
        {

            //var loggedInUser = from authUser in dbContext.Users
            //                   where authUser.UserName == userName
            //                   select authUser;


            //return await loggedInUser.SingleOrDefaultAsync();

            return await _dbContext.Users.Include(x => x.role).FirstOrDefaultAsync(u=>u.UserName== userName);
        }
    }
}
