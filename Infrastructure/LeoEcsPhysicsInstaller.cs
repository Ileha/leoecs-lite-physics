using Zenject;

namespace LeoEcsPhysics
{
    public class LeoEcsPhysicsInstaller : Installer<LeoEcsPhysicsInstaller>
    {
        public override void InstallBindings()
        {
            Container
                .Bind<EcsPhysicsEvents>()
                .AsSingle();
        }
    }
}
