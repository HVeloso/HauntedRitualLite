using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PlayerDummyTeleport : MonoBehaviour
{
    [SerializeField] private string _enemyTag;
    [Space]
    [SerializeField] private Vector2 _teleportAnchor;
    [SerializeField, Min(0f)] private float _teleportRange;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!collision.CompareTag(_enemyTag)) return;
        Teleport();
    }

    private void Teleport()
    {
        Vector2 teleportTarget = _teleportAnchor;
        teleportTarget.x += Random.Range(-_teleportRange, _teleportRange);
        teleportTarget.y += Random.Range(-_teleportRange, _teleportRange);

        transform.position = teleportTarget;
    }
}
