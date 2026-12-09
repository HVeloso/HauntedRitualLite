using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-1)]
public class CharacterAttributes : MonoBehaviour
{
    [SerializeField] private CharacterAttributesData _attributesData;

    public IAttribute Health { get; private set; }
    public IAttribute MovementSpeed { get; private set; }
    public IAttribute Damage { get; private set; }
    public IAttribute AttackSpeed { get; private set; }
    public IAttribute AttackRange { get; private set; }

    private Dictionary<Type, IEffect> _effects;

    private void Awake()
    {
        InitializeAttributes();
    }

    public void InitializeAttributes()
    {
        _effects = new();

        Health = new StandartNumericAttribute(_attributesData.Health);
        MovementSpeed = new StandartNumericAttribute(_attributesData.MovementSpeed);
        Damage = new StandartNumericAttribute(_attributesData.Damage);
        AttackSpeed = new StandartNumericAttribute(_attributesData.AttackSpeed);
        AttackRange = new StandartNumericAttribute(_attributesData.AttackRange);
    }

    public void RegisterEffect(IEffect effect)
    {
        _effects.Add(effect.GetType(), effect);
        effect.StartEffect();
    }

    public void UnregisterEffect(Type effectType)
    {
        if (!_effects.ContainsKey(effectType)) return;

        _effects[effectType].StopEffect();
        _effects.Remove(effectType);
    }

    // TELL, DON'T ASK. — Think about it.
}
