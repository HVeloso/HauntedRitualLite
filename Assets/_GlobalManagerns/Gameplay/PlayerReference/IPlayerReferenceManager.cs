using UnityEngine;

public interface IPlayerReferenceManager
{
    public Transform GetTransform();
    public void SetTransform(Transform transform);
}
