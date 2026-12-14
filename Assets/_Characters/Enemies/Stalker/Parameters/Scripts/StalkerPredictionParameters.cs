using UnityEngine;

[CreateAssetMenu(fileName = "StalkerPredictionParameters",
    menuName = "ScriptableObject/Enemies/Stalker/StalkerPredictionParameters")]
public class StalkerPredictionParameters : ScriptableObject
{
    [Header("Prediction Parameters")]
    [SerializeField, Min(0f)] private float _additionalSpeed;
    [Space]
    [SerializeField, Min(0f)] private float _predictionRange;
    [Space]
    [SerializeField, Min(0f)] private float _predictionProximity;
    [SerializeField, Min(0f)] private float _playerProximity;

    // Properties
    public float AdditionalSpeed => _additionalSpeed;
    public float PredictionRange => _predictionRange;
    public float PredictionProximity => _predictionProximity;
    public float PlayerProximity => _playerProximity;
}
