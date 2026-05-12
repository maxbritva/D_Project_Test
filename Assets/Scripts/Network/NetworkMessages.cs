using Mirror;

namespace Network
{
    public struct SubscribeHelloMessage : NetworkMessage {}

    public struct HelloMessage : NetworkMessage
    {
        public string Text;
    }
}
