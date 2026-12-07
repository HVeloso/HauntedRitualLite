using UnityEngine;

public class LanternLightFocusedAnimation : MonoBehaviour
{
    [Header("Animation Parameters")]
    [SerializeField] private Transform _lanternLight;
    [SerializeField, Min(0f)] private float _animationDuration;

    [Header("Unfocused Parameters")]
    [SerializeField] private Vector2 _unfocusedScale;

    [Header("Focused Parameters")]
    [SerializeField] private Vector2 _focusedScale;

    // Animation
    private Vector2 _initialScale;
    private Vector2 _targetScale;

    private float _interpolation = 1f;

    // MonoBehaviour
    private void Start()
    {
        _targetScale = _unfocusedScale;
        UpdateLanternScale(_targetScale);
    }

    private void Update()
    {
        if (_interpolation > 1f) return;
        _interpolation += Time.deltaTime / _animationDuration;

        Vector2 scale = Vector2.Lerp(
            _initialScale,
            _targetScale,
            _interpolation);

        UpdateLanternScale(scale);
    }
    
    // Scale Functions
    public void SetAnimationAsUnfocused()
    {
        _initialScale = _focusedScale;
        _targetScale = _unfocusedScale;
        _interpolation = 0f;
    }

    public void SetAnimationAsFocused()
    {
        _initialScale = _unfocusedScale;
        _targetScale = _focusedScale;
        _interpolation = 0f;
    }

    private void UpdateLanternScale(Vector2 scale)
    {
        _lanternLight.localScale = scale;
    }
}
