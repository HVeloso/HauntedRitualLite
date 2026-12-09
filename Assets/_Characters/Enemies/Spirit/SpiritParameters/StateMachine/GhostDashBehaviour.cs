using System.Collections;
using UnityEngine;

public class GhostDashBehaviour : IGhostState
{
    // Context
    private readonly GhostStateMachine _stateMachine;

    // Parameters
    private readonly SpiritDashParameters _dashParameters;

    // Dash Parameters
    private readonly Coroutine _dashCoroutine;
    private Vector3 _targetPosition;

    // Physics
    private readonly Rigidbody2D _ghostRigidbody2D;
    private readonly Transform _ghostTransform;
    private readonly Transform _playerTransform;

    // Constructor
    public GhostDashBehaviour(GhostStateMachine context)
    {
        // Context & Parameters
        _stateMachine = context;
        _dashParameters = context.DashParameters;

        // Physics
        _ghostRigidbody2D = context.GhostRigidbody2D;
        _ghostTransform = context.GhostTransform;
        _playerTransform = context.PlayerTransform;

        // Dash Parameters
        _targetPosition = _playerTransform.position;

        // Behaviour
        _dashCoroutine = _stateMachine.StartCoroutine(DashBehaviour());
    }

    // Interface Functions
    public void FixedUpdate() { }

    public void ChangeState()
    {
        _stateMachine.StopCoroutine(_dashCoroutine);
        _stateMachine.SetState(new GhostDeccelerationBehaviour(_stateMachine));
    }

    // Dash Functions
    private IEnumerator DashBehaviour()
    {
        _ghostRigidbody2D.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(_dashParameters.PrepareTime);

        StartDash();
        yield return new WaitForSeconds(_dashParameters.DashDuration);

        ChangeState();
    }

    private void StartDash()
    {
        Vector2 dashDirection = _targetPosition - _ghostTransform.position;
        _ghostRigidbody2D.linearVelocity = dashDirection * _dashParameters.DashSpeed;
    }
}
