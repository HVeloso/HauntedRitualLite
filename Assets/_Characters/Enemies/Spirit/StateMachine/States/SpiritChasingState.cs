using UnityEngine;

public class SpiritChasingState : IGhostState
{
    // Parameters
    // ESSA PARTE AQUI !!!!!!!!
    private readonly SpiritDashParameters _dashParameters;

    // Context
    private readonly SpiritStateMachine _stateMachine;

    // Composition
    private readonly VariableVelocityTool _velocityTool;
    private readonly GhostPhysicsHandler _physicHandler;

    // Initialization
    public SpiritChasingState(SpiritStateMachine context)
    {
        // Parameters
        // ESSA PARTE AQUI !!!!!!!!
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

        // ESSA PARTE AQUI !!!!!!!!
        if (_physicHandler.IsDistanceLowerThan(_dashParameters.RangeToDash))
            ChangeState();
    }

    public void ChangeState()
    {
        // ESSA PARTE AQUI !!!!!!!!
        _stateMachine.SetState(new SpiritDashState(_stateMachine));
    }
}
