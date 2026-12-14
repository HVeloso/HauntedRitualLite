using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class LanternLightDamage : MonoBehaviour
{
    [SerializeField] private string _targetTag;
    [Space]
    [SerializeField] private CharacterAttributes _playerAttributes;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag(_targetTag)) return;
        if (!collision.TryGetComponent(out CharacterAttributes attributes)) return;

        IEffect lightExposure = new LightExposureEffect(_playerAttributes, attributes);
        attributes.RegisterEffect(lightExposure);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag(_targetTag)) return;
        if (!collision.TryGetComponent(out CharacterAttributes attributes)) return;

        attributes.UnregisterEffect(typeof(LightExposureEffect));
    }
}
