public class AttributeFlatModifier : IAttributeModifier
{
    private readonly float _value;

    public AttributeFlatModifier(float value)
    {
        _value = value;
    }

    public float ApplyModification(float value)
    {
        return value + _value;
    }
}
