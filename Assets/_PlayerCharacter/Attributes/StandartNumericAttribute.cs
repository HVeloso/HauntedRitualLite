using System;
using System.Collections.Generic;
using UnityEngine;

public class StandartNumericAttribute : IAttribute
{
    private float _baseValue;
    private float _totalValue;
    public float Value
    {
        get { return _totalValue; }
        private set
        {
            _totalValue = value;
            ValueChanged?.Invoke(_totalValue);
        }
    }

    public event Action<float> ValueChanged;

    private readonly List<IAttributeModifier> _modifiers = new();

    public StandartNumericAttribute(float baseValue)
    {
        _baseValue = Mathf.Max(0f, baseValue);
        UpdateValue();
    }

    public void DecreaseValue(float value)
    {
        value = Mathf.Abs(value);

        _baseValue = Mathf.Max(0f, _baseValue - value);
        UpdateValue();
    }

    public void IncreaseValue(float value)
    {
        value = Mathf.Abs(value);

        _baseValue += value;
        UpdateValue();
    }

    public void RegisterMod(IAttributeModifier modifier)
    {
        _modifiers.Add(modifier);
        UpdateValue();
    }

    public void UnregisterMod(IAttributeModifier modifier)
    {
        if (!_modifiers.Contains(modifier)) return;

        _modifiers.Remove(modifier);
        UpdateValue();
    }

    private void UpdateValue()
    {
        float totalValue = _baseValue;

        _modifiers.ForEach(x => totalValue = x.ApplyModification(totalValue));
        totalValue = Mathf.Max(0f, totalValue);

        Value = totalValue;
    }
}
