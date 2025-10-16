using System.Threading.Tasks;
using Core.Entities;
using Core.Interfaces;

namespace Application.Services
{
    public class ExamService : IExamService
    {
        private readonly IRepository<Exam> _repo;

        public ExamService(IRepository<Exam> repo)
        {
            _repo = repo;
        }

        public Task<Exam?> GetByIdAsync(int id)
        {
            return _repo.GetByIdAsync(id);
        }
    }
}
