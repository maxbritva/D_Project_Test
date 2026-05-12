using Mirror;
using VContainer;

namespace Network
{
    public class GameNetworkManager : NetworkManager
    {
        private INetworkMessageService _networkMessageService;

        [Inject]
        public void Construct(INetworkMessageService networkMessageService)
        {
            _networkMessageService = networkMessageService;
        }

        public override void OnStartServer()
        {
            _networkMessageService?.StartServer();
            base.OnStartServer();
        }

        public override void OnStopServer()
        {
            _networkMessageService?.StopServer();
            base.OnStopServer();
        }

        public override void OnStartClient()
        {
            _networkMessageService?.StartClient();
            base.OnStartClient();
        }

        public override void OnStopClient()
        {
            _networkMessageService?.StopClient();
            base.OnStopClient();
        }

        public override void OnClientConnect()
        {
            base.OnClientConnect();
            _networkMessageService?.Subscribe();
        }
    }
}
