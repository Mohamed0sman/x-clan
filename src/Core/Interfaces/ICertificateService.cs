using System.Threading.Tasks;
using Core.Entities;

namespace Core.Interfaces
{
    public interface ICertificateService
    {
        Task<Certificate?> GetByIdAsync(int id);
    }
}
