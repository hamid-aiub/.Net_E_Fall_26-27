
using Tier_E.DAL.Model;

namespace Tier_E.DAL.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetUsers();

        Task CreateUser(User user);

    }
}
