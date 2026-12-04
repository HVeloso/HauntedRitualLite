using UnityEngine;
using Reflex.Attributes;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterAttributes))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Rigidbody2D _playerBody;

    // Character Attributes
    private CharacterAttributes _playerAttributes;

    // Movement Input
    private PlayerInputActions _playerInput;
    private Vector2 _inputDirection = Vector2.zero;

    [Inject]
    private void Constructor(IPlayerInputManager inputManager)
    {
        _playerInput = inputManager.PlayerInputs;
    }

    private void Awake()
    {
        _playerAttributes = GetComponent<CharacterAttributes>();
    }

    private void OnEnable()
    {
        _playerInput.Player.Move.performed += OnMove;
        _playerInput.Player.Move.canceled += OnMove;

        _playerAttributes.MovementSpeed.ValueChanged += SetPlayerVelocity;
    }

    private void OnDisable()
    {
        _playerInput.Player.Move.performed -= OnMove;
        _playerInput.Player.Move.canceled -= OnMove;

        _playerAttributes.MovementSpeed.ValueChanged -= SetPlayerVelocity;
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        _inputDirection = context.ReadValue<Vector2>();
        SetPlayerVelocity(_playerAttributes.MovementSpeed.Value);
    }

    private void SetPlayerVelocity(float value)
    {
        _playerBody.linearVelocity = _inputDirection * value;
    }
}
