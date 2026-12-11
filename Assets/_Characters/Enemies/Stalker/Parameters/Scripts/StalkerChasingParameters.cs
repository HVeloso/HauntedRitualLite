using UnityEngine;

[CreateAssetMenu(fileName = "StalkerChasingParameters",
    menuName = "ScriptableObject/Enemies/Stalker/StalkerChasingParameters")]
public class StalkerChasingParameters : ScriptableObject
{
    [Header("Chasing Parameters")]
    [SerializeField, Min(0f)] private float _playerCloseDistance;
    [SerializeField, Min(0f)] private float _playerFarDistance;

    // Properties
    public float PlayerCloseDistance => _playerCloseDistance;
    public float PlayerFarDistance => _playerFarDistance;
}
