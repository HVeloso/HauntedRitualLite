using UnityEngine;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(CharacterAttributes))]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerDummyTeleport : MonoBehaviour
{
    [SerializeField] private string _enemyTag;
    [Space]
    [SerializeField] private bool _allowMovement;
    [Space]
    [SerializeField] private Vector2 _teleportAnchor;
    [SerializeField, Min(0f)] private float _teleportRange;

    private CharacterAttributes _attributes;
    private Rigidbody2D _rigidbody2D;
    private Vector2 _targetPosition;

    private void Awake()
    {
        _attributes = GetComponent<CharacterAttributes>();
        _rigidbody2D = GetComponent<Rigidbody2D>();
        UpdateTargetPosition();
    }

    private void Update()
    {
        float distance = Vector3.Distance(transform.position, Vector2.zero);
        if (distance <= 0.5f || distance >= 8f) UpdateTargetPosition();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!collision.CompareTag(_enemyTag)) return;
        Teleport();
        UpdateTargetPosition();
    }

    private void Teleport()
    {
        Vector2 teleportTarget = _teleportAnchor;
        teleportTarget.x += Random.Range(-_teleportRange, _teleportRange);
        teleportTarget.y += Random.Range(-_teleportRange, _teleportRange);

        transform.position = teleportTarget;
    }

    private void UpdateTargetPosition()
    {
        if (!_allowMovement) return;

        Vector2 teleportTarget = _teleportAnchor;
        teleportTarget.x += Random.Range(-_teleportRange, _teleportRange);
        teleportTarget.y += Random.Range(-_teleportRange, _teleportRange);

        _targetPosition = teleportTarget;
        _rigidbody2D.linearVelocity =
            (_targetPosition - (Vector2)transform.position).normalized * _attributes.MovementSpeed.Value;
    }
}
