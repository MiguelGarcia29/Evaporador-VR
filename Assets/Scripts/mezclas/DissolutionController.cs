using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DissolutionController : MonoBehaviour
{
    [Header("Sliders")]
    public Slider sliderAgua;
    public Slider sliderAzucar;

    [Header("Textos")]
    public TMP_Text textoAgua;
    public TMP_Text textoAzucar;
    public TMP_Text textoConcentracion;

    [Header("Objetivo")]
    public float concentracionObjetivoGL = 100f;
    public float toleranciaGL = 5f;

    public float AguaMl { get; private set; }
    public float AzucarG { get; private set; }
    public float ConcentracionGL { get; private set; }
    public bool MezclaLista { get; private set; }

    void Start()
    {
        if (sliderAgua != null)
            sliderAgua.onValueChanged.AddListener(_ => ActualizarValores());

        if (sliderAzucar != null)
            sliderAzucar.onValueChanged.AddListener(_ => ActualizarValores());

        ActualizarValores();
    }

    public void ActualizarValores()
    {
        AguaMl = sliderAgua != null ? sliderAgua.value : 0f;
        AzucarG = sliderAzucar != null ? sliderAzucar.value : 0f;

        if (AguaMl > 0f)
            ConcentracionGL = AzucarG / (AguaMl / 1000f);
        else
            ConcentracionGL = 0f;

        MezclaLista = false;

        if (textoAgua != null)
            textoAgua.text = $"{AguaMl:F0} ml";

        if (textoAzucar != null)
            textoAzucar.text = $"{AzucarG:F0} g";

        if (textoConcentracion != null)
            textoConcentracion.text = $"{ConcentracionGL:F1} g/L";

        MezclaLista = false;
    }

    public void MarcarMezclaLista()
    {
        MezclaLista = true;
    }

    public bool DisolucionCorrecta()
    {
        float diferencia = Mathf.Abs(ConcentracionGL - concentracionObjetivoGL);
        return diferencia <= toleranciaGL;
    }

    public string GetResultadoTexto()
    {
        if (!MezclaLista)
            return "Primero mezcla la disolución";

        if (DisolucionCorrecta())
            return $"Correcta: {ConcentracionGL:F1} g/L";

        if (ConcentracionGL < concentracionObjetivoGL)
            return $"Concentración baja: {ConcentracionGL:F1} g/L";

        return $"Concentración alta: {ConcentracionGL:F1} g/L";
    }
}
