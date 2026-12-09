using UnityEngine;

[CreateAssetMenu(fileName = "SpiritDashParameters",
    menuName = "ScriptableObject/Enemies/Spirit/SpiritDashParameters")]
public class SpiritDashParameters : ScriptableObject
{
    [Header("Dash Parameters")]
    [SerializeField, Min(0f)] private float _prepareTime;
    [Space]
    [SerializeField, Min(0f)] private float _dashDuration;
    [SerializeField, Min(0f)] private float _dashSpeed;

    // Properties
    public float PrepareTime => _prepareTime;
    public float DashDuration => _dashDuration;
    public float DashSpeed => _dashSpeed;
}
