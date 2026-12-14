using UnityEngine;

[CreateAssetMenu(fileName = "StalkerRunningAwayParameters",
    menuName = "ScriptableObject/Enemies/Stalker/StalkerRunningAwayParameters")]
public class StalkerRunningAwayParameters : ScriptableObject
{
    [Header("Running Away Parameters")]
    [SerializeField, Min(0f)] private float _runningDuration;
    [SerializeField, Min(0f)] private float _additionalSpeed;

    // Properties
    public float RunningDuration => _runningDuration;
    public float AdditionalSpeed => _additionalSpeed;
}
