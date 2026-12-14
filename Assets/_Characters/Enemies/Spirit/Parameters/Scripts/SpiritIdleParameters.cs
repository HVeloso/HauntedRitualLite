using UnityEngine;

[CreateAssetMenu(fileName = "SpiritIdleParameters",
    menuName = "ScriptableObject/Enemies/Spirit/SpiritIdleParameters")]
public class SpiritIdleParameters : ScriptableObject
{
    [Header("Decceleration Parameters")]
    [SerializeField, Min(0f)] private float _idleDuration;
    [SerializeField, Min(0f)] private float _deccelerationDuration;

    // Properties
    public float IdleDuration => _idleDuration;
    public float DeccelerationDuration => _deccelerationDuration;
}
