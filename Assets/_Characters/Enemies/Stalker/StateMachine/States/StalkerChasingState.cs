using UnityEngine;

public class StalkerChasingState : IGhostState
{
    // Context
    private readonly StalkerStateMachine _stateMachine;

    // Attributes
    private readonly IAttribute _movementSpeed;
    private readonly IAttribute _attackRange;

    // Physics
    private readonly Rigidbody2D _ghostRigidbody2D;
    private readonly Transform _ghostTransform;
    private readonly Transform _playerTransform;
    
    // Initialization
    public StalkerChasingState(StalkerStateMachine context)
    {
        // Context & Parameters
        _stateMachine = context;
        
        // Attributes
        _movementSpeed = context.GhostAttributes.MovementSpeed;
        _attackRange = context.GhostAttributes.AttackRange;

        // Physics
        _ghostRigidbody2D = context.GhostRigidbody2D;
        _ghostTransform = context.GhostTransform;
        _playerTransform = context.PlayerTransform;
    }

    // Interface Functions
    public void FixedUpdate()
    {
        Vector2 direction = GetVelocityDirection();
        _ghostRigidbody2D.linearVelocity = direction * _movementSpeed.Value;

        if (CheckPlayerIsTooFar())
            _stateMachine.SetState(new StalkerPredictChasingState(_stateMachine));

        if (CheckPlayerIsTooClose())
            _stateMachine.SetState(new StalkerRunningAwayState(_stateMachine));
    }

    public void ChangeState() { }

    // Proximity Check
    private bool CheckPlayerIsTooClose()
    {
        float distance = Vector3.Distance(_ghostTransform.position, _playerTransform.position);
        return distance <= 0.2f;
    }

    private bool CheckPlayerIsTooFar()
    {
        float distance = Vector3.Distance(_ghostTransform.position, _playerTransform.position);
        return distance >= (_attackRange.Value * 3f);
    }

    // Movement Functions
    private Vector2 GetVelocityDirection()
    {
        Vector2 direction = _playerTransform.position - _ghostTransform.position;
        return direction.normalized;
    }
}
