using Tier_E.DAL.Model;
using Tier_E.DAL.Repositories;

namespace Tier_E.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }
        public async Task<IEnumerable<User>> GetUsers()
        {
            return await _repo.GetUsers();
        }

        public async Task CreateUser(User user)
        {
            await _repo.CreateUser(user);
        }

    }
}
