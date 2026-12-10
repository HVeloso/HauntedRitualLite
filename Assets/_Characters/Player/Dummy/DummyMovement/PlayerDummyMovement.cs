using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterAttributes))]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerDummyMovement : MonoBehaviour
{
    [SerializeField] private Transform _lanternPivot;
    [Space]
    [SerializeField] private List<Transform> _walkPositions;
    private int _walkCount = 0;

    private CharacterAttributes _attributes;
    private Rigidbody2D _rigidbody2D;
    private Vector2 _targetPosition;

    private void Awake()
    {
        _attributes = GetComponent<CharacterAttributes>();
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        UpdateWalkPosition();
    }

    private void Update()
    {
        if (CheckTargetPosition())
            UpdateWalkPosition();
    }

    private void UpdateWalkPosition()
    {
        _targetPosition = _walkPositions[_walkCount].position;
        Vector2 direction = (_targetPosition - (Vector2)transform.position).normalized;

        _rigidbody2D.linearVelocity = direction * _attributes.MovementSpeed.Value;
        PointLantern();

        _walkCount++;
        if (_walkCount >= _walkPositions.Count)
            _walkCount = 0;
    }

    private bool CheckTargetPosition()
    {
        float distance = Vector3.Distance(_targetPosition, transform.position);
        return distance <= 0.3f;
    }

    private void PointLantern()
    {
        Vector2 direction = _targetPosition - (Vector2)transform.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        _lanternPivot.rotation = Quaternion.Euler(0f, 0f, angle + 90f);
    }
}
