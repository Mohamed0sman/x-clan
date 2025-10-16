using System.Threading.Tasks;
using Core.Entities;
using Core.Interfaces;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IRepository<User> _repo;

        public UserService(IRepository<User> repo)
        {
            _repo = repo;
        }

        public Task<User?> GetByIdAsync(int id)
        {
            return _repo.GetByIdAsync(id);
        }
    }
}
