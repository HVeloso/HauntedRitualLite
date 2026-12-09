using UnityEngine;

public class GhostDeccelerationBehaviour : IGhostState
{
    // Context
    private readonly GhostStateMachine _stateMachine;

    // Parameters
    private readonly SpiritGhostDeccelerationParameters _deccelerationParameters;
    private readonly float _deccelerationRate;
    private readonly Vector2 _movementDirection;
    private float _currentSpeed;

    // Physics
    private readonly Rigidbody2D _ghostRigidbody2D;

    // Constructor
    public GhostDeccelerationBehaviour(GhostStateMachine context)
    {
        _stateMachine = context;
        _deccelerationParameters = context.DeccelerationParameters;

        _ghostRigidbody2D = context.GhostRigidbody2D;
        _movementDirection = _ghostRigidbody2D.linearVelocity.normalized;
        _currentSpeed = context.GhostAttributes.MovementSpeed.Value;

        _deccelerationRate = CalculateDecceleration();
    }

    // Interface Functions
    public void FixedUpdate()
    {
        DecreaseSpeed();
        _ghostRigidbody2D.linearVelocity = _movementDirection * _currentSpeed;

        if (_currentSpeed  <= 0) ChangeState();
    }

    public void ChangeState()
    {
        _stateMachine.SetState(new GhostFollowBehaviour(_stateMachine));
    }

    // Decceleration Function
    private void DecreaseSpeed()
    {
        _currentSpeed -= Time.fixedDeltaTime * _deccelerationRate;
        _currentSpeed = Mathf.Max(_currentSpeed, 0f);
    }

    private float CalculateDecceleration()
    {
        return _currentSpeed / _deccelerationParameters.DeccelerationDuration;
    }
}
