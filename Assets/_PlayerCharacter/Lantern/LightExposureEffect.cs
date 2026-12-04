using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class LightExposureEffect : IEffect
{
    private readonly CharacterAttributes _owner;
    private readonly CharacterAttributes _target;

    private Coroutine _lightExposure;

    public LightExposureEffect(CharacterAttributes owner, CharacterAttributes target)
    {
        _owner = owner;
        _target = target;
    }

    public void StartEffect()
    {
        _lightExposure = _owner.StartCoroutine(DealDamage());
    }

    public void StopEffect()
    {
        _owner.StopCoroutine(_lightExposure);
    }

    private IEnumerator DealDamage()
    {
        while (true)
        {
            yield return new WaitForSeconds(_owner.AttackSpeed.Value);
            
            float damage = _owner.Damage.Value;
            Debug.Log($"Dmg.: {damage}");

            _target.Health.DecreaseValue(damage);
        }
    }
}
