using UnityEngine;

public class StalkerPredictChasingState : IGhostState
{
    // Context
    private readonly StalkerStateMachine _stateMachine;

    // Parameters
    private readonly StalkerPredictionParameters _predictionParameters;

    // Attributes
    private readonly IAttribute _movementSpeed;

    // Physics
    private readonly Rigidbody2D _ghostRigidbody2D;
    private readonly Transform _ghostTransform;
    private readonly Transform _playerTransform;

    // Movement
    private Vector3 _playerPreviousPosition;

    // Initialization
    public StalkerPredictChasingState(StalkerStateMachine context)
    {
        // Context & Parameters
        _stateMachine = context;

        // Parameters
        _predictionParameters = _stateMachine.PredictionParameters;

        // Attributes
        _movementSpeed = context.GhostAttributes.MovementSpeed;

        // Physics
        _ghostRigidbody2D = context.GhostRigidbody2D;
        _ghostTransform = context.GhostTransform;
        _playerTransform = context.PlayerTransform;

        // Movement
        _playerPreviousPosition = _playerTransform.position;
    }

    // Interface Functions
    public void FixedUpdate()
    {
        Vector2 targetPosition = GetPredictionPosition();
        Vector2 direction = GetVelocityDirection(targetPosition);

        float totalSpeed = _predictionParameters.AdditionalSpeed + _movementSpeed.Value;
        _ghostRigidbody2D.linearVelocity = totalSpeed * direction;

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
        bool isPlayerTooClose = playerDistance <= _predictionParameters.PlayerProximity;

        float predictionPointDistance = Vector3.Distance(predictionPoint, _ghostTransform.position);
        bool isPredictionTooClose = predictionPointDistance <= _predictionParameters.PredictionProximity;

        return isPlayerTooClose || isPredictionTooClose;
    }

    // Movement Functions
    private Vector2 GetPredictionPosition()
    {
        Vector2 targetMoveDirection = (_playerTransform.position - _playerPreviousPosition).normalized;
        _playerPreviousPosition = _playerTransform.position;

        return (Vector2)_playerTransform.position + (targetMoveDirection * _predictionParameters.PredictionRange);
    }

    private Vector2 GetVelocityDirection(Vector2 targetPosition)
    {
        Vector2 direction = targetPosition - (Vector2)_ghostTransform.position;
        return direction.normalized;
    }
}
