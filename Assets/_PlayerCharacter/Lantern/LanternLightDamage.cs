using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class LanternLightDamage : MonoBehaviour
{
    [SerializeField] private string _targetTag;
    [Space]
    [SerializeField, Min(0f)] private CharacterAttributes _playerAttributes;

    private readonly Dictionary<CharacterAttributes, IEffect> _affectedChars = new();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag(_targetTag)) return;
        if (!collision.TryGetComponent(out CharacterAttributes attributes)) return;

        IEffect lightExposure = new LightExposureEffect(_playerAttributes, attributes);
        _affectedChars[attributes] = lightExposure;

        attributes.RegisterEffect(lightExposure);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag(_targetTag)) return;
        if (!collision.TryGetComponent(out CharacterAttributes attributes)) return;

        if (!_affectedChars.ContainsKey(attributes)) return;
            
        attributes.UnregisterEffect(_affectedChars[attributes]);
        _affectedChars.Remove(attributes);
    }
}
