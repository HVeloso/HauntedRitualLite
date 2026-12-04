using UnityEngine;

public class MovementSpeedFlatDecreaseModifier : IAttributeModifier
{
    private readonly float _slowValue;

    public MovementSpeedFlatDecreaseModifier(float slowValue)
    {
        _slowValue = Mathf.Abs(slowValue);
    }

    public float ApplyModification(float value)
    {
        return Mathf.Max(0f, value - _slowValue);
    }
}
