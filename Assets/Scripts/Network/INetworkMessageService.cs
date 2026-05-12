
namespace Network
{
    public interface INetworkMessageService
    {
        void StartServer();
        void StopServer();
        void StartClient();
        void StopClient();

        void Subscribe();
    }
}
