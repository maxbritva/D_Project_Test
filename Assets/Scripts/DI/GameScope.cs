using Network;
using VContainer;
using VContainer.Unity;

namespace DI
{
    public class GameScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<NetworkMessageService>(Lifetime.Singleton)
                .As<INetworkMessageService>();
        }
    }
}
