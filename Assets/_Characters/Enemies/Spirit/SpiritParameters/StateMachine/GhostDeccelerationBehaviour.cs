using System.Collections;
using UnityEngine;

public class GhostDeccelerationBehaviour : IGhostState
{
    // Context
    private readonly GhostStateMachine _stateMachine;

    // Parameters
    private readonly SpiritIdleParameters _deccelerationParameters;

    // Attributes
    private readonly IAttribute _movementSpeed;

    // Physics
    private readonly Rigidbody2D _ghostRigidbody2D;

    // Composition
    private readonly VariableVelocityTool _velocityTool;

    // Decceleration Parameters
    private readonly Coroutine _deccelerationBehaviour;
    private readonly Vector2 _lastMovementDirection;

    // Constructor
    public GhostDeccelerationBehaviour(GhostStateMachine context)
    {
        // Context & Parameters
        _stateMachine = context;
        _deccelerationParameters = context.DeccelerationParameters;

        // Attributes
        _movementSpeed = context.GhostAttributes.MovementSpeed;

        // Physics
        _ghostRigidbody2D = context.GhostRigidbody2D;

        // Speed Parameters
        _lastMovementDirection = _ghostRigidbody2D.linearVelocity.normalized;

        // Composition
        _velocityTool = new(_movementSpeed, _movementSpeed.Value);
        _velocityTool.SetAccelerationRate(_deccelerationParameters.DeccelerationDuration, true);

        // Behaviour
        _deccelerationBehaviour = _stateMachine.StartCoroutine(DeccelerationBehaviour());
    }

    // Interface Functions
    public void FixedUpdate() { }

    public void ChangeState()
    {
        _stateMachine.StopCoroutine(_deccelerationBehaviour);
        _stateMachine.SetState(new SpiritChasingBehaviour(_stateMachine));
    }

    // Movement Functions
    private IEnumerator DeccelerationBehaviour()
    {
        while (_velocityTool.CurrentSpeed > 0f)
        {
            _ghostRigidbody2D.linearVelocity = _velocityTool.GetUpdatedVelocity(_lastMovementDirection);
            _velocityTool.UpdateSpeed();
            yield return null;
        }

        yield return new WaitForSeconds(_deccelerationParameters.IdleDuration);
        ChangeState();
    }
}
