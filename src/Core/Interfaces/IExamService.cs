using System.Threading.Tasks;
using Core.Entities;

namespace Core.Interfaces
{
    public interface IExamService
    {
        Task<Exam?> GetByIdAsync(int id);
    }
}
