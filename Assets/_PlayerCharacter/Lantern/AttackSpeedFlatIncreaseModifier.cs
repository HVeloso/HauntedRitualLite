using UnityEngine;

public class AttackSpeedFlatIncreaseModifier : IAttributeModifier
{
    private readonly float _attackSpeedValue;

    public AttackSpeedFlatIncreaseModifier(float attackSpeedValue)
    {
        _attackSpeedValue = Mathf.Abs(attackSpeedValue);
    }

    public float ApplyModification(float value)
    {
        return Mathf.Max(0f, value - _attackSpeedValue);
    }
}
