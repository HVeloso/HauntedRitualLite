using UnityEngine;
using Reflex.Attributes;
using UnityEngine.InputSystem;

public class PlayerLanternAim : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _aimSpeed;
    [SerializeField] private Transform _lanternPivot;

    private Quaternion _targetRotation = Quaternion.identity;
    private float _interpolation = 1f;

    private PlayerInputActions _playerInput;

    [Inject]
    private void Constructor(IPlayerInputManager inputManager)
    {
        _playerInput = inputManager.PlayerInputs;
    }

    private void OnEnable()
    {
        _playerInput.Player.Look.performed += OnLook;
        _playerInput.Player.Look.canceled += OnLook;
    }

    private void OnDisable()
    {
        _playerInput.Player.Look.performed -= OnLook;
        _playerInput.Player.Look.canceled -= OnLook;
    }

    private void Update()
    {
        if (_interpolation >= 1f) return;
        _interpolation += Time.deltaTime * _aimSpeed;

        _lanternPivot.rotation = Quaternion.Lerp(
            _lanternPivot.rotation, 
            _targetRotation, 
            _interpolation);
    }

    private void OnLook(InputAction.CallbackContext context)
    {
        Vector2 direction = context.ReadValue<Vector2>();
        if (direction == Vector2.zero)
        {
            _interpolation = 1f;
            return;
        }

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        _targetRotation = Quaternion.Euler(0f, 0f, angle + 90f);
        _interpolation = 0f;
    }
}
