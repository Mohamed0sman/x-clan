using System.Threading.Tasks;
using Core.Entities;
using Core.Interfaces;

namespace Application.Services
{
    public class CourseService : ICourseService
    {
        private readonly IRepository<Course> _repo;

        public CourseService(IRepository<Course> repo)
        {
            _repo = repo;
        }

        public Task<Course?> GetByIdAsync(int id)
        {
            return _repo.GetByIdAsync(id);
        }
    }
}
