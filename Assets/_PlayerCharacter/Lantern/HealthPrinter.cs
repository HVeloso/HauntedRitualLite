using UnityEngine;
using TMPro;

public class HealthPrinter : MonoBehaviour
{
    [SerializeField] private CharacterAttributesData _attributesData;
    [SerializeField] private CharacterAttributes _attributes;
    [SerializeField] private TextMeshPro _textMesh;

    private void Awake()
    {
        _textMesh.text = _attributes.Health.Value.ToString("00.00");
    }

    private void OnEnable()
    {
        _attributes.Health.ValueChanged += OnValueChanged;
    }

    private void OnDisable()
    {
        _attributes.Health.ValueChanged -= OnValueChanged;
    }

    private void OnValueChanged(float value)
    {
        if (value <= 0f)
            _attributes.Health.IncreaseValue(_attributesData.Health);

        _textMesh.text = value.ToString("00.00");
    }
}
