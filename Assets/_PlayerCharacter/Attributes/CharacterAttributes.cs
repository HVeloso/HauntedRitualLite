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

    private List<IEffect> _effects; // Tá errado isso aqui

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
    }

    public void RegisterEffect(IEffect effect)
    {
        _effects.Add(effect);
    }

    public void UnRegisterEffect(IEffect effect)
    {
        if (_effects.Contains(effect))
            _effects.Remove(effect);
    }

    // TELL, DON'T ASK. — Think about it.
}
