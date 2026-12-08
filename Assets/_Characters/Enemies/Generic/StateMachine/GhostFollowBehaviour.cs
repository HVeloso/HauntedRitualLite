using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GhostFollowBehaviour : MonoBehaviour
{
    [SerializeField] protected Transform _target;
    [Space]
    [SerializeField, Min(0f)] protected float _acceleration;
    [Space]
    [SerializeField, Min(0f)] protected float _topSpeed;
    [SerializeField, Min(0f)] protected float _starterSpeed;

    protected Rigidbody2D _rigidbody;
    protected float _currentSpeed;

    protected void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _currentSpeed = _starterSpeed;
    }

    protected void FixedUpdate()
    {
        UpdateCurrentSpeed();
        UpdateGhostVelocity();
    }

    protected void UpdateCurrentSpeed()
    {
        if (Mathf.Approximately(_currentSpeed, _topSpeed)) return;

        _currentSpeed += _acceleration * Time.fixedDeltaTime;
        _currentSpeed = Mathf.Min(_currentSpeed, _topSpeed);
    }

    protected void UpdateGhostVelocity()
    {
        Vector2 direction = (GetTargetPosition() - transform.position).normalized;
        Vector2 velocity = direction * _currentSpeed;

        _rigidbody.linearVelocity = velocity;
    }

    protected virtual Vector3 GetTargetPosition()
    {
        return _target.position;
    }
}
