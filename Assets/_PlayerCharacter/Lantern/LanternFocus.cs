using UnityEngine;
using Reflex.Attributes;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterAttributes))]
public class LanternFocus : MonoBehaviour
{
    [Header("Modifiers")]
    [SerializeField, Min(0f)] private float _damageBuffWhenFocus;
    [SerializeField, Min(0f)] private float _attackSpeedBuffWhenFocus;
    [SerializeField, Min(0f)] private float _slowWhenFocus;

    [Header("Animation Parameters")]
    [SerializeField] private Transform _lanternLight;
    [Space]
    [SerializeField, Min(0f)] private float _animationDuration;
    [SerializeField, Min(0f)] private float _largeWidth;
    [SerializeField, Min(0f)] private float _smallWidth;

    // Character Attributes
    private CharacterAttributes _playerAttributes;

    // Animation
    private float _initialWitdh;
    private float _targetWitdh;
    private float _interpolation = 1f;

    private PlayerInputActions _playerInput;

    private IAttributeModifier _damageModifier;
    private IAttributeModifier _attackSpeedModifier;
    private IAttributeModifier _slowModifier;

    [Inject]
    private void Constructor(IPlayerInputManager inputManager)
    {
        _playerInput = inputManager.PlayerInputs;
    }

    private void Awake()
    {
        _playerAttributes = GetComponent<CharacterAttributes>();

        _damageModifier = new DamagePercentageIncreaseModifier(_damageBuffWhenFocus);
        _attackSpeedModifier = new AttackSpeedFlatIncreaseModifier(_attackSpeedBuffWhenFocus);
        _slowModifier = new MovementSpeedFlatDecreaseModifier(_slowWhenFocus);
    }

    private void Start()
    {
        _targetWitdh = _largeWidth;
        UpdateLanternWidth(_targetWitdh);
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

    private void Update()
    {
        if (_interpolation > 1f) return;
        _interpolation += Time.deltaTime / _animationDuration;

        float scale = Mathf.Lerp(
            _initialWitdh,
            _targetWitdh,
            _interpolation);

        UpdateLanternWidth(scale);
    }

    private void OnFocus(InputAction.CallbackContext context)
    {
        if (context.ReadValueAsButton())
        {
            _playerAttributes.MovementSpeed.RegisterMod(_slowModifier);
            _playerAttributes.Damage.RegisterMod(_damageModifier);
            _playerAttributes.AttackSpeed.RegisterMod(_attackSpeedModifier);

            _initialWitdh = _largeWidth;
            _targetWitdh = _smallWidth;
        }
        else
        {
            _playerAttributes.MovementSpeed.UnregisterMod(_slowModifier);
            _playerAttributes.Damage.UnregisterMod(_damageModifier);
            _playerAttributes.AttackSpeed.UnregisterMod(_attackSpeedModifier);

            _initialWitdh = _smallWidth;
            _targetWitdh = _largeWidth;
        }

        _interpolation = 0f;
    }

    private void UpdateLanternWidth(float targetScale)
    {
        Vector3 scale = _lanternLight.localScale;
        scale.x = targetScale;

        _lanternLight.localScale = scale;
    }
}
