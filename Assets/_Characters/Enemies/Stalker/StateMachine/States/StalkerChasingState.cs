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
    private readonly GhostPhysicsHandler _physicHandler;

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
        _physicHandler = context.PhysicsHandler;
    }

    // Interface Functions
    public void FixedUpdate()
    {
        Vector2 direction = _physicHandler.DirectionToPlayer();
        _physicHandler.SetVelocity(direction * _movementSpeed.Value);

        float distance = _physicHandler.GetPlayerDistance();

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
}
