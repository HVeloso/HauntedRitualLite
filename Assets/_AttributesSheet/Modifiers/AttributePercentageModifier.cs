public class AttributePercentageModifier : IAttributeModifier
{
    private readonly float _percentage;

    public AttributePercentageModifier(float percentage)
    {
        _percentage = percentage;
    }

    public float ApplyModification(float value)
    {
        return value * (1f + _percentage);
    }
}
