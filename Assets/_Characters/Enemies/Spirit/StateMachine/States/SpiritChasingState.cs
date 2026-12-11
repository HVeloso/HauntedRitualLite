using UnityEngine;

public class SpiritChasingState : IGhostState
{
    // Context
    private readonly SpiritStateMachine _stateMachine;

    // Parameters
    private readonly SpiritAccelerationParameters _accelerationParameters;
    private readonly SpiritDashParameters _dashParameters;

    // Attributes
    private readonly IAttribute _movementSpeed;

    // Physics
    private readonly Rigidbody2D _ghostRigidbody2D;
    private readonly Transform _ghostTransform;
    private readonly Transform _playerTransform;

    // Composition
    private readonly VariableVelocityTool _velocityTool;

    // Initialization
    public SpiritChasingState(SpiritStateMachine context)
    {
        // Context & Parameters
        _stateMachine = context;
        _accelerationParameters = context.AccelerationParameters;
        _dashParameters = context.DashParameters;

        // Attributes
        _movementSpeed = context.GhostAttributes.MovementSpeed;

        // Physics
        _ghostRigidbody2D = context.GhostRigidbody2D;
        _ghostTransform = context.GhostTransform;
        _playerTransform = context.PlayerTransform;

        // Composition
        _velocityTool = new(_movementSpeed, 0f);
        _velocityTool.SetAccelerationRate(_accelerationParameters.AccelerationDuration);
    }

    // Interface Functions
    public void FixedUpdate()
    {
        _velocityTool.UpdateSpeed();

        Vector2 direction = GetVelocityDirection();
        _ghostRigidbody2D.linearVelocity = _velocityTool.GetUpdatedVelocity(direction);

        if (CheckPlayerProximity(_dashParameters.RangeToDash))
            ChangeState();
    }

    public void ChangeState()
    {
        _stateMachine.SetState(new SpiritDashState(_stateMachine));
    }

    // Proximity Check
    private bool CheckPlayerProximity(float range)
    {
        float distance = Vector3.Distance(_ghostTransform.position, _playerTransform.position);
        return distance <= range;
    }

    // Movement Functions
    private Vector2 GetVelocityDirection()
    {
        Vector2 direction = _playerTransform.position - _ghostTransform.position;
        return direction.normalized;
    }
}
