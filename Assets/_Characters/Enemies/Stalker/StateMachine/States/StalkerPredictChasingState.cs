using UnityEngine;

public class StalkerPredictChasingState : IGhostState
{
    // Context
    private readonly StalkerStateMachine _stateMachine;

    // Attributes
    private readonly IAttribute _movementSpeed;
    private readonly IAttribute _attackRange;

    // Physics
    private readonly Rigidbody2D _ghostRigidbody2D;
    private readonly Transform _ghostTransform;
    private readonly Transform _playerTransform;
    private Vector3 _playerPreviousPosition;

    // Initialization
    public StalkerPredictChasingState(StalkerStateMachine context)
    {
        // Context & Parameters
        _stateMachine = context;

        // Attributes
        _movementSpeed = context.GhostAttributes.MovementSpeed;
        _attackRange = context.GhostAttributes.AttackRange;

        // Physics
        _ghostRigidbody2D = context.GhostRigidbody2D;
        _ghostTransform = context.GhostTransform;
        _playerTransform = context.PlayerTransform;

        _playerPreviousPosition = _playerTransform.position;
    }
    
    // Interface Functions
    public void FixedUpdate()
    {
        Vector2 targetPosition = GetPredictionPosition();
        Vector2 direction = GetVelocityDirection(targetPosition);

        _ghostRigidbody2D.linearVelocity = direction * _movementSpeed.Value;

        if (CheckPlayerProximity(targetPosition))
            ChangeState();
    }

    public void ChangeState()
    {
        _stateMachine.SetState(new StalkerChasingState(_stateMachine));
    }

    // Proximity Check
    private bool CheckPlayerProximity(Vector2 predictionPoint)
    {
        float playerDistance = Vector3.Distance(_playerTransform.position, _ghostTransform.position);
        bool isPlayerTooClose = playerDistance <= 2;

        float predictionPointDistance = Vector3.Distance(predictionPoint, _ghostTransform.position);
        bool isPredictionTooClose = predictionPointDistance <= 1f;

        return isPlayerTooClose || isPredictionTooClose;
    }

    // Movement Functions
    private Vector2 GetPredictionPosition()
    {
        Vector2 targetMoveDirection = (_playerTransform.position - _playerPreviousPosition).normalized;
        _playerPreviousPosition = _playerTransform.position;

        return (Vector2)_playerTransform.position + (targetMoveDirection * _attackRange.Value);
    }

    private Vector2 GetVelocityDirection(Vector2 targetPosition)
    {
        Vector2 direction = targetPosition - (Vector2)_ghostTransform.position;
        return direction.normalized;
    }
}
