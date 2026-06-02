using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SliderValueText : MonoBehaviour
{
    [Header("Referencias")]
    public Slider slider;
    public TMP_Text valueText;

    [Header("Configuración")]
    public string label = "Agua";
    public string unit = "ml";
    public float maxValue = 500f;

    void Start()
    {
        if (slider != null)
        {
            slider.minValue = 0f;
            slider.maxValue = maxValue;
            slider.onValueChanged.AddListener(UpdateText);
            UpdateText(slider.value);
        }
    }

    void OnDestroy()
    {
        if (slider != null)
            slider.onValueChanged.RemoveListener(UpdateText);
    }

    void UpdateText(float value)
    {
        if (valueText != null)
            valueText.text = $"{label}: {value:F0} {unit}";
    }
}
