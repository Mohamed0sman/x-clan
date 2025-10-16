using System.Threading.Tasks;

namespace Core.Interfaces
{
    public interface IFirebaseService
    {
        Task<string> SendNotificationAsync(string title, string body, string topic);
    }
}
