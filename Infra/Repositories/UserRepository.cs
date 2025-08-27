using Domain.Entities;
using Domain.Interfaces;

namespace Infra.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context) { }
       
    }
}