using UnityEngine;

public class DamagePercentageIncreaseModifier : IAttributeModifier
{
    private readonly float _percentageValue;

    public DamagePercentageIncreaseModifier(float percentageValue)
    {
        _percentageValue = Mathf.Abs(percentageValue);
    }

    public float ApplyModification(float value)
    {
        return value * (1f + _percentageValue);
    }
}
