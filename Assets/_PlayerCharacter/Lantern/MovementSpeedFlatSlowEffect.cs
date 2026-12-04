using UnityEngine;

public class MovementSpeedFlatSlowEffect : IAttributeModifier
{
    private readonly float _slowValue;

    public MovementSpeedFlatSlowEffect(float slowValue)
    {
        _slowValue = Mathf.Abs(slowValue);
    }

    public float ApplyModification(float value)
    {
        return Mathf.Max(0f, value - _slowValue);
    }
}
