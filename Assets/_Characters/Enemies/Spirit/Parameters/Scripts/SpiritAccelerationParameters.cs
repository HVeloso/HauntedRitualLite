
using UnityEngine;

[CreateAssetMenu(fileName = "SpiritAccelerationParameters",
    menuName = "ScriptableObject/Enemies/Spirit/SpiritAccelerationParameters")]
public class SpiritAccelerationParameters : ScriptableObject
{
    [Header("Acceleration Parameters")]
    [SerializeField, Min(0f)] private float _accelerationDuration;
    
    // Properties
    public float AccelerationDuration => _accelerationDuration;
}
