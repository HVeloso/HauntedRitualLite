using UnityEngine;
using Reflex.Attributes;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterAttributes))]
public class LanternFocus : MonoBehaviour
{
    [Header("Modifiers")]
    [SerializeField] private LanternFocusModifierValues _focusModifierValues;
    private IEffect _focusEffect;

    [Header("Lantern Animation")]
    [SerializeField] private LanternLightFocusedAnimation _lightFocusAnimation;

    // Character Attributes
    private CharacterAttributes _playerAttributes;

    // Player Input
    private PlayerInputActions _playerInput;

    [Inject]
    private void Constructor(IPlayerInputManager inputManager)
    {
        _playerInput = inputManager.PlayerInputs;
    }

    private void Awake()
    {
        _playerAttributes = GetComponent<CharacterAttributes>();
        _focusEffect = new LanternFocusEffect(_focusModifierValues, _playerAttributes);
    }

    private void OnEnable()
    {
        _playerInput.Player.Focus.started += OnFocus;
        _playerInput.Player.Focus.canceled += OnFocus;
    }

    private void OnDisable()
    {
        _playerInput.Player.Focus.started -= OnFocus;
        _playerInput.Player.Focus.canceled -= OnFocus;
    }

    private void OnFocus(InputAction.CallbackContext context)
    {
        if (context.ReadValueAsButton())
        {
            _playerAttributes.RegisterEffect(_focusEffect);
            _lightFocusAnimation.SetAnimationAsFocused();
        }
        else
        {
            _playerAttributes.UnregisterEffect(typeof(LanternFocusEffect));
            _lightFocusAnimation.SetAnimationAsUnfocused();
        }
    }
}
