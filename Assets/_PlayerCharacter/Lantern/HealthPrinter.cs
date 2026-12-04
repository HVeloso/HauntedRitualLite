using UnityEngine;
using TMPro;

public class HealthPrinter : MonoBehaviour
{
    [SerializeField] private CharacterAttributes _attributes;
    [SerializeField] private TextMeshPro _textMesh;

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
        if (value < 0f)
            _attributes.Health.IncreaseValue(3f);

        _textMesh.text = value.ToString();
    }
}
