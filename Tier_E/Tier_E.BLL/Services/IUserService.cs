using Tier_E.DAL.Model;

namespace Tier_E.BLL.Services
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetUsers();
        Task CreateUser(User user);
    }
}
