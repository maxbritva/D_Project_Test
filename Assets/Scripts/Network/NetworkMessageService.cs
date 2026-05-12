using Mirror;
using UnityEngine;

namespace Network
{
    public sealed class NetworkMessageService : INetworkMessageService
    {
        private const string HelloReplyText = "Hello Client!";

        public void StartServer()
        {
            NetworkServer.ReplaceHandler<SubscribeHelloMessage>(OnSubscribeHelloMessage, false);
        }

        public void StopServer()
        {
            NetworkServer.UnregisterHandler<SubscribeHelloMessage>();
        }

        public void StartClient()
        {
            NetworkClient.ReplaceHandler<HelloMessage>(OnHelloMessage, false);
        }

        public void StopClient()
        {
            NetworkClient.UnregisterHandler<HelloMessage>();
        }
        
        public void Subscribe()
        {
            NetworkClient.Send(new SubscribeHelloMessage());
        }
        
        private void OnSubscribeHelloMessage(NetworkConnectionToClient connection, SubscribeHelloMessage _)
        {
            connection.Send(new HelloMessage { Text = HelloReplyText });
        }
        
        private static void OnHelloMessage(HelloMessage message)
        {
            Debug.Log(message.Text);
        }
    }
}
