using UnityEngine;
using Reflex.Core;

public class ReflexFactoryBootstrapper : MonoBehaviour, IInstaller
{
    [SerializeField] private PlayerInputManager _playerInputs;
    [SerializeField] private PlayerReferenceManager _playerReference;

    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterFactory<IPlayerInputManager>(
            container => _playerInputs,
            Reflex.Enums.Lifetime.Singleton,
            Reflex.Enums.Resolution.Lazy);

        containerBuilder.RegisterFactory<IPlayerReferenceManager>(
            container => _playerReference,
            Reflex.Enums.Lifetime.Singleton,
            Reflex.Enums.Resolution.Lazy);
    }
}
