using TFEntity;

namespace HMS_App.Services
{
    public interface IHMS_Service
    {
        Task<MySession> GetSessionValueAsync();
    }
}
