using UnityEngine;

[CreateAssetMenu(fileName = "SpiritDashParameters",
    menuName = "ScriptableObject/Enemies/Spirit/SpiritDashParameters")]
public class SpiritDashParameters : ScriptableObject
{
    [Header("Dash Parameters")]
    [SerializeField, Min(0f)] private float _prepareTime;
    [Space]
    [SerializeField, Min(0f)] private float _rangeToDash;
    [Space]
    [SerializeField, Min(0f)] private float _dashDuration;
    [SerializeField, Min(0f)] private float _dashSpeed;

#if UNITY_EDITOR
    [Space] // Colocar em ReadOnly depois
    [SerializeField] private float _dashLenght;
#endif

    // Properties
    public float PrepareTime => _prepareTime;
    public float DashDuration => _dashDuration;
    public float DashSpeed => _dashSpeed;
    public float RangeToDash => _rangeToDash;

#if UNITY_EDITOR
    // Debug
    private void OnValidate()
    {
        _dashLenght = _dashSpeed * _dashDuration;
    }
#endif
}
