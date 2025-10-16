using System.Threading.Tasks;
using Core.Interfaces;

namespace Infrastructure.Firebase
{
    public class FirebaseAuthService : IFirebaseService
    {
        public Task<string> SendNotificationAsync(string title, string body, string topic)
        {
            // placeholder implementation
            return Task.FromResult("not-implemented");
        }
    }
}
