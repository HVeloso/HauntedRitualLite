public class LanternFocusEffect : IEffect
{
    private readonly LanternFocusModifierValues _lanternFocusModifier;
    private readonly CharacterAttributes _modifierTarget;

    private readonly IAttributeModifier _damageModifier;
    private readonly IAttributeModifier _attackSpeedModifier;
    private readonly IAttributeModifier _movementSpeedModifier;

    public LanternFocusEffect(LanternFocusModifierValues lanternFocusModifier, CharacterAttributes target)
    {
        _lanternFocusModifier = lanternFocusModifier;
        _modifierTarget = target;

        _damageModifier = new AttributePercentageModifier(lanternFocusModifier.DamagePercentageModifier);
        _attackSpeedModifier = new AttributeFlatModifier(lanternFocusModifier.AttackSpeedFlatModifier);
        _movementSpeedModifier = new AttributeFlatModifier(lanternFocusModifier.MovementSpeedFlatModifier);
    }

    public void StartEffect()
    {
        _modifierTarget.Damage.RegisterMod(_damageModifier);
        _modifierTarget.AttackSpeed.RegisterMod(_attackSpeedModifier);
        _modifierTarget.MovementSpeed.RegisterMod(_movementSpeedModifier);
    }

    public void StopEffect()
    {
        _modifierTarget.Damage.UnregisterMod(_damageModifier);
        _modifierTarget.AttackSpeed.UnregisterMod(_attackSpeedModifier);
        _modifierTarget.MovementSpeed.UnregisterMod(_movementSpeedModifier);
    }
}
