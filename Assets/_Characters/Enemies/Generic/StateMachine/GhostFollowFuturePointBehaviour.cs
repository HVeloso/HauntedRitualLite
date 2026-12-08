using UnityEngine;

public class GhostFollowFuturePointBehaviour : GhostFollowBehaviour
{
    [Space]
    [SerializeField] private float _futurePointDistance;

    protected override Vector3 GetTargetPosition()
    {
        Vector3 futurePointPosition = GetTargetMovementDirection() * _futurePointDistance;
        return _target.position + futurePointPosition;
    }

    protected Vector3 GetTargetMovementDirection()
    {
        return _target.right;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(_target.position, 0.1f);
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(_target.position, GetTargetPosition());
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(GetTargetPosition(), 0.1f);
    }
}
