using Reflex.Attributes;
using UnityEngine;

[DefaultExecutionOrder(-1)]
public class PlayerReferenceBootstrapper : MonoBehaviour
{
    [SerializeField] private Transform _playerTransform;

    [Inject]
    private void Constructor(IPlayerReferenceManager referenceManager)
    {
        referenceManager.SetTransform(_playerTransform);
    }
}
