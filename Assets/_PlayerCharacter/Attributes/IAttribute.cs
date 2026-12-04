using System;

public interface IAttribute
{
    public float Value { get; }
    public event Action<float> ValueChanged;

    public void IncreaseValue(float value);
    public void DecreaseValue(float value);

    public void RegisterMod(IAttributeModifier modifier);
    public void UnregisterMod(IAttributeModifier modifier);
}
