using UnityEngine;

public class GhostIdleBehaviour : IGhostState
{
    private const float IDLE_TIME = 1f;
    private readonly GhostStateMachine _stateMachine;
    private float _timer;

    public GhostIdleBehaviour(GhostStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
        _timer = IDLE_TIME;
    }

    public void FixedUpdate()
    {
        _timer -= Time.fixedDeltaTime;
        if (_timer <= 0)
            ChangeState();
    }

    public void ChangeState()
    {
        _stateMachine.SetState(new GhostFollowBehaviour(_stateMachine));
    }
}
