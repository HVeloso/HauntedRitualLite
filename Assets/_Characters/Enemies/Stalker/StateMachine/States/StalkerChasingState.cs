using UnityEngine;

public class StalkerChasingState : IGhostState
{
    // Parameters
    // ESSA PARTE AQUI !!!!!!!!
    private readonly StalkerChasingParameters _chasingParameters;
    private readonly StalkerDashParameters _dashParameters;

    // Context
    // ESSA PARTE AQUI !!!!!!!!
    private readonly StalkerStateMachine _stateMachine;

    // Composition
    private readonly VariableVelocityTool _velocityTool;
    private readonly GhostPhysicsHandler _physicHandler;

    // Initialization
    public StalkerChasingState(StalkerStateMachine context)
    {
        // Parameters
        // ESSA PARTE AQUI !!!!!!!!
        _chasingParameters = context.ChasingParameters;
        _dashParameters = context.DashParameters;

        // Context
        _stateMachine = context;

        // Composition - Physics
        _physicHandler = context.PhysicsHandler;

        // Composition - Velocity
        _velocityTool = new(context.GhostAttributes.MovementSpeed, 0f);
        _velocityTool.SetAccelerationRate(context.AccelerationParameters.AccelerationDuration);
    }

    // Interface Functions
    public void FixedUpdate()
    {
        _velocityTool.UpdateSpeed();

        Vector2 direction = _physicHandler.DirectionToPlayer();
        _physicHandler.SetVelocity(_velocityTool.GetVelocity(direction));

        ChangeState();
    }

    public void ChangeState()
    {
        if (_physicHandler.IsDistanceLowerThan(_chasingParameters.PlayerFarDistance))
            _stateMachine.SetState(new StalkerPredictChasingState(_stateMachine));

        if (_physicHandler.IsDistanceLowerThan(_dashParameters.RangeToDash))
            // Atacar -> Correr
            _stateMachine.SetState(new StalkerDashState(_stateMachine));
    }
}
