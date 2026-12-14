using UnityEngine;

public class GhostPhysicsHandler
{
    private readonly Rigidbody2D _ghostRigidbody2D;
    private readonly Transform _playerTransform;

    public Rigidbody2D GhostRigidbody2D => _ghostRigidbody2D;
    public Transform PlayerTransform => _playerTransform;

    public GhostPhysicsHandler(Rigidbody2D ghostRigidbody2D, Transform playerTransform)
    {
        _ghostRigidbody2D = ghostRigidbody2D;
        //_ghostTransform = ghostTransform;
        _playerTransform = playerTransform;
    }

    public bool IsDistanceLowerThan(float distanceToCheck)
    {
        return GetPlayerDistance() < distanceToCheck;
    }

    public float GetPlayerDistance()
    {
        return Vector3.Distance(_playerTransform.position, _ghostRigidbody2D.position);
    }

    public Vector2 DirectionToPlayer()
    {
        return ((Vector2)_playerTransform.position - _ghostRigidbody2D.position).normalized;
    }
    
    public Vector2 DirectionToGhost()
    {
        return (_ghostRigidbody2D.position - (Vector2)_playerTransform.position).normalized;
    }

    public void SetVelocity(Vector2 velocity)
    {
        _ghostRigidbody2D.linearVelocity = velocity;
    }
}
