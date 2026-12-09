using UnityEngine;

[CreateAssetMenu(fileName = "CharacterAttributesData", menuName = "ScriptableObject/Attributes/CharacterAttributesData")]
public class CharacterAttributesData : ScriptableObject
{
    [SerializeField, Min(0f)] private float _health;
    [SerializeField, Min(0f)] private float _movementSpeed;
    [SerializeField, Min(0f)] private float _damage;
    [SerializeField, Min(0f)] private float _attackSpeed;
    [SerializeField, Min(0f)] private float _attackRange;

    public float Health => _health;
    public float MovementSpeed => _movementSpeed;
    public float Damage => _damage;
    public float AttackSpeed => _attackSpeed;
    public float AttackRange => _attackRange;
}
