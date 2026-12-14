using UnityEngine;

[CreateAssetMenu(fileName = "LanternFocusModifierValues", menuName = "ScriptableObject/Attributes/Modifiers/LanternFocusModifierValues")]
public class LanternFocusModifierValues : ScriptableObject
{
    [SerializeField] private float _damagePercentageModifier;
    [SerializeField] private float _attackSpeedFlatModifier;
    [SerializeField] private float _movementSpeedFlatModifier;

    public float DamagePercentageModifier => _damagePercentageModifier;
    public float AttackSpeedFlatModifier => _attackSpeedFlatModifier;
    public float MovementSpeedFlatModifier => _movementSpeedFlatModifier;
}
