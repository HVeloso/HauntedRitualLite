using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class LanternLightDamage : MonoBehaviour
{
    [SerializeField] private string _targetTag;
    [Space]
    [SerializeField, Min(0f)] private CharacterAttributes _playerAttributes;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag(_targetTag)) return;

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        
    }
}
