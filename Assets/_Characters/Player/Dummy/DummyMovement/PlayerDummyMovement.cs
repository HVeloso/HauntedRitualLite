using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterAttributes))]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerDummyMovement : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _aimSpeed;
    [SerializeField] private Transform _lanternPivot;
    [Space]
    [SerializeField] private List<Transform> _walkPositions;
    private int _walkCount = 0;
    private Quaternion _targetRotation = Quaternion.identity;
    private float _interpolation = 1f;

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

        UpdateLanternAimPoint();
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
        _targetRotation = Quaternion.Euler(0f, 0f, angle + 90f);
        _interpolation = 0f;
    }

    private void UpdateLanternAimPoint()
    {
        if (_interpolation >= 1f) return;
        _interpolation += Time.deltaTime * _aimSpeed;

        _lanternPivot.rotation = Quaternion.Lerp(
            _lanternPivot.rotation,
            _targetRotation,
            _interpolation);
    }
}
