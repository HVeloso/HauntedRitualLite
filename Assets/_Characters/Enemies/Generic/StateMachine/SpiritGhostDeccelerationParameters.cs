using UnityEngine;

[CreateAssetMenu(fileName = "SpiritGhostDeccelerationParameters",
    menuName = "ScriptableObject/Enemies/Spirit/DeccelerationParameters")]
public class SpiritGhostDeccelerationParameters : ScriptableObject
{
    [Header("Decceleration Parameters")]
    [SerializeField, Min(0f)] private float _deccelerationDuration;

    // Properties
    public float DeccelerationDuration => _deccelerationDuration;
}
