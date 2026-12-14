using UnityEngine;

public class PlayerReferenceManager : MonoBehaviour, IPlayerReferenceManager
{
    private Transform _playerReference;

    public Transform GetTransform()
    {
        return _playerReference;
    }

    public void SetTransform(Transform transform)
    {
        _playerReference = transform;
    }
}
