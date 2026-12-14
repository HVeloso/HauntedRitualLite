using UnityEngine;

public class StalkerChasingState : IGhostState
{
    // Context
    private readonly StalkerStateMachine _stateMachine;

    // Parameters
    private readonly StalkerChasingParameters _chasingParameters;
    private readonly StalkerDashParameters _dashParameters;

    // Attributes
    private readonly IAttribute _movementSpeed;
    
    // Physics
    private readonly Rigidbody2D _ghostRigidbody2D;
    private readonly Transform _ghostTransform;
    private readonly Transform _playerTransform;
    
    // Initialization
    public StalkerChasingState(StalkerStateMachine context)
    {
        // Context & Parameters
        _stateMachine = context;
        _chasingParameters = _stateMachine.ChasingParameters;
        _dashParameters = _stateMachine.DashParameters;

        // Attributes
        _movementSpeed = context.GhostAttributes.MovementSpeed;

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

        float distance = Vector3.Distance(_ghostTransform.position, _playerTransform.position);

        if (CheckPlayerIsTooFar(distance))
            _stateMachine.SetState(new StalkerPredictChasingState(_stateMachine));

        if (CheckPlayerIsTooClose(distance))
            // Atacar -> Correr
            _stateMachine.SetState(new StalkerDashState(_stateMachine));
    }

    public void ChangeState() { }

    // Proximity Check
    private bool CheckPlayerIsTooFar(float distance)
    {
        return distance >= _chasingParameters.PlayerFarDistance;
    }

    private bool CheckPlayerIsTooClose(float distance)
    {
        return distance <= _dashParameters.RangeToDash;
    }

    // Movement Functions
    private Vector2 GetVelocityDirection()
    {
        Vector2 direction = _playerTransform.position - _ghostTransform.position;
        return direction.normalized;
    }
}
