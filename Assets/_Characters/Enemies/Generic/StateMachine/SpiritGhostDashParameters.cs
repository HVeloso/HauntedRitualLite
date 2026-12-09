using UnityEngine;

[CreateAssetMenu(fileName = "SpiritGhostDashParameters",
    menuName = "ScriptableObject/Enemies/Spirit/SpiritGhostDashParameters")]
public class SpiritGhostDashParameters : ScriptableObject
{
    [Header("Dash Parameters")]
    [SerializeField, Min(0f)] private float _dashDuration;
    [SerializeField, Min(0f)] private float _dashSpeed;

    // Properties
    public float DashDuration => _dashDuration;
    public float DashSpeed => _dashSpeed;
}
