using System.Threading.Tasks;
using Core.Entities;
using Core.Interfaces;

namespace Application.Services
{
    public class CertificateService : ICertificateService
    {
        private readonly IRepository<Certificate> _repo;

        public CertificateService(IRepository<Certificate> repo)
        {
            _repo = repo;
        }

        public Task<Certificate?> GetByIdAsync(int id)
        {
            return _repo.GetByIdAsync(id);
        }
    }
}
