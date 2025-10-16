using System.Threading.Tasks;
using Core.Entities;

namespace Core.Interfaces
{
    public interface ICourseService
    {
        Task<Course?> GetByIdAsync(int id);
    }
}
