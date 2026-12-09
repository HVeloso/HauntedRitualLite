using UnityEngine;

public class GhostDashBehaviour : IGhostState
{
    // Context
    private readonly GhostStateMachine _stateMachine;

    // Parameters
    private readonly SpiritGhostDashParameters _dashParameters;
    private float _timer;

    // Physics
    private readonly Rigidbody2D _ghostRigidbody2D;
    private readonly Transform _ghostTransform;
    private readonly Transform _playerTransform;

    // Constructor
    public GhostDashBehaviour(GhostStateMachine context)
    {
        _stateMachine = context;
        _dashParameters = context.DashParameters;
        _timer = _dashParameters.DashDuration;

        _ghostRigidbody2D = context.GhostRigidbody2D;
        _ghostTransform = context.GhostTransform;
        _playerTransform = context.PlayerTransform;

        StartGhostDash();
    }

    // Interface Functions
    public void FixedUpdate()
    {
        _timer -= Time.fixedDeltaTime;
        if (_timer <= 0)
            ChangeState();
    }

    public void ChangeState()
    {
        _stateMachine.SetState(new GhostDeccelerationBehaviour(_stateMachine));
    }

    // Dash Functions
    private void StartGhostDash()
    {
        Vector2 dashDirection = 
            _playerTransform.position - _ghostTransform.position;

        _ghostRigidbody2D.linearVelocity = dashDirection * _dashParameters.DashSpeed;
    }
}