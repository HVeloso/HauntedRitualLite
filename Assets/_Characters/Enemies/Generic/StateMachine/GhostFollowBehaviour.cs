using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GhostFollowBehaviour : IGhostState
{
    // Context
    private readonly GhostStateMachine _stateMachine;

    // Attributes
    private readonly IAttribute _movementSpeed;
    private readonly IAttribute _attackRange;

    // Physics
    private readonly Rigidbody2D _ghostRigidbody2D;
    private readonly Transform _ghostTransform;
    private readonly Transform _playerTransform;

    // Constructor
    public GhostFollowBehaviour(GhostStateMachine context)
    {
        _stateMachine = context;

        _movementSpeed = context.GhostAttributes.MovementSpeed;
        _attackRange = context.GhostAttributes.AttackRange;

        _ghostRigidbody2D = context.GhostRigidbody2D;
        _ghostTransform = context.GhostTransform;
        _playerTransform = context.PlayerTransform;
    }

    // Interface Functions
    public void FixedUpdate()
    {
        UpdateGhostVelocity();

        if (CheckPlayerProximity())
            ChangeState();
    }

    public void ChangeState()
    {
        _stateMachine.SetState(new GhostDashBehaviour(_stateMachine));
    }

    // Movement Functions
    private void UpdateGhostVelocity()
    {
        Vector2 direction = GetMovementDirection();
        _ghostRigidbody2D.linearVelocity = GetMovementVelocity(direction);
    }

    private Vector2 GetMovementDirection()
    {
        Vector2 direction = _playerTransform.position - _ghostTransform.position;
        return direction.normalized;
    }

    private Vector2 GetMovementVelocity(Vector2 direction)
    {
        return direction * _movementSpeed.Value;
    }

    // Proximity Check
    private bool CheckPlayerProximity()
    {
        float distance = Vector3.Distance(_ghostTransform.position, _playerTransform.position);
        return distance <= _attackRange.Value;
    }
}
