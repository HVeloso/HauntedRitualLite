using UnityEngine;

public class GhostDashBehaviour : IGhostState
{
    private const float DASH_DURATION = 0.8f;
    private const float DASH_SPEED = 3f;
    
    private readonly GhostStateMachine _stateMachine;
    private float _timer;

    public GhostDashBehaviour(GhostStateMachine context)
    {
        _stateMachine = context;

        _timer = DASH_DURATION;
        StartGhostDash();
    }

    public void FixedUpdate()
    {
        _timer -= Time.fixedDeltaTime;
        if (_timer <= 0)
            ChangeState();
    }

    public void ChangeState()
    {
        _stateMachine.GhostRigidbody2D.linearVelocity = Vector2.zero;
        _stateMachine.SetState(new GhostIdleBehaviour(_stateMachine));
    }

    private void StartGhostDash()
    {
        Vector2 dashDirection = 
            _stateMachine.TargetTransform.position - _stateMachine.GhostTransform.position;

        _stateMachine.GhostRigidbody2D.linearVelocity = dashDirection * DASH_SPEED;
    }
}