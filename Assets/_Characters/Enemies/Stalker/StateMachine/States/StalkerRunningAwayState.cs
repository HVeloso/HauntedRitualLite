using System.Collections;
using UnityEngine;

public class StalkerRunningAwayState : IGhostState
{
    // Context
    private readonly StalkerStateMachine _stateMachine;

    // Parameters
    private readonly StalkerRunningAwayParameters _runningAwayParameters;

    // Attributes
    private readonly IAttribute _movementSpeed;
    private readonly Coroutine _runningAwayCoroutine;

    // Physics
    private readonly Rigidbody2D _ghostRigidbody2D;
    private readonly Transform _ghostTransform;
    private readonly Transform _playerTransform;

    // Initialization
    public StalkerRunningAwayState(StalkerStateMachine context)
    {
        // Context & Parameters
        _stateMachine = context;
        _runningAwayParameters = _stateMachine.RunningAwayParameters;

        // Attributes
        _movementSpeed = context.GhostAttributes.MovementSpeed;

        // Physics
        _ghostRigidbody2D = context.GhostRigidbody2D;
        _ghostTransform = context.GhostTransform;
        _playerTransform = context.PlayerTransform;

        // Behaviour
        _runningAwayCoroutine = context.StartCoroutine(RunningAway());
    }

    // Interface Functions
    public void FixedUpdate() { }

    public void ChangeState()
    {
        _stateMachine.StopCoroutine(_runningAwayCoroutine);
        _stateMachine.SetState(new StalkerPredictChasingState(_stateMachine));
    }

    // Movement Functions
    private Vector2 GetRunningAwayDirection() 
    {
        Vector2 direction = _ghostTransform.position - _playerTransform.position;
        return direction.normalized;
    }
    
    // Behaviour
    private IEnumerator RunningAway()
    {
        Vector2 direction = GetRunningAwayDirection();
        float totalSpeed = _movementSpeed.Value * _runningAwayParameters.AdditionalSpeed;

        _ghostRigidbody2D.linearVelocity = direction * totalSpeed;

        yield return new WaitForSeconds(_runningAwayParameters.RunningDuration);
        ChangeState();
    }
}
