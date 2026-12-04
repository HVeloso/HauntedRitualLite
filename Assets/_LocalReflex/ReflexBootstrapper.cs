using UnityEngine;
using Reflex.Core;

public class ReflexBootstrapper : MonoBehaviour, IInstaller
{
    [SerializeField] private PlayerInputManager _playerInputs;

    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterFactory<IPlayerInputManager>(
            container => _playerInputs,
            Reflex.Enums.Lifetime.Singleton,
            Reflex.Enums.Resolution.Lazy);
    }
}
