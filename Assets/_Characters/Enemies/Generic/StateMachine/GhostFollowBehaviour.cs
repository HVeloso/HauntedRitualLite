using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GhostFollowBehaviour : IGhostState
{
    private const float ATTACK_RANGE = 2.5f;

    private readonly GhostStateMachine _stateMachine;

    public GhostFollowBehaviour(GhostStateMachine context)
    {
        _stateMachine = context;
    }

    public void FixedUpdate()
    {
        UpdateGhostVelocity();

        if (CheckPlayerProximity())
            ChangeState();
    }

    private void UpdateGhostVelocity()
    {
        Vector2 direction = GetMovementDirection();
        Vector2 velocity = GetMovementVelocity(direction);

        _stateMachine.GhostRigidbody2D.linearVelocity = velocity;
    }

    private Vector2 GetMovementDirection()
    {
        Vector2 direction = 
            _stateMachine.TargetTransform.position - _stateMachine.GhostTransform.position;

        return direction.normalized;
    }

    private Vector2 GetMovementVelocity(Vector2 direction)
    {
        return direction * _stateMachine.GhostAttributes.MovementSpeed.Value;
    }

    private bool CheckPlayerProximity()
    {
        float distance = Vector3.Distance(
            _stateMachine.GhostTransform.position,
            _stateMachine.TargetTransform.position);

        return distance <= ATTACK_RANGE;
    }

    public void ChangeState()
    {
        _stateMachine.SetState(new GhostDashBehaviour(_stateMachine));
    }

    /* UMA PORRA DE PONTOS EM TODOS OS LUGARES!!!!!!!!!!!
     * DIMINUIR A QUANTIDADE DE PONTOS POR LINHA.
     */
}
