using System.Threading.Tasks;
using Core.Entities;

namespace Core.Interfaces
{
    public interface IUserService
    {
        Task<User?> GetByIdAsync(int id);
    }
}
