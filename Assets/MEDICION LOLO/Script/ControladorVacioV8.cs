using UnityEngine;
using TMPro;
using System.Globalization;

public class ControladorVacioV8 : MonoBehaviour
{
    [Header("Texto porcentaje V8")]
    public TMP_Text txtPorcentajeV8;

    [Header("Pizarra")]
    public PizarraGeneralEvaporador pizarraGeneral;

    [Header("Valores Torr")]
    public float torrMinimo = 100f;
    public float torrMaximo = 760f;

    void Update()
    {
        ActualizarPresion();
    }

    void ActualizarPresion()
    {
        float porcentaje = LeerPorcentaje();

        float presionActual =
            Mathf.Lerp(torrMinimo, torrMaximo, porcentaje);

        if (pizarraGeneral != null)
        {
            pizarraGeneral.SetPresionVacio(presionActual);
        }
    }

    float LeerPorcentaje()
    {
        if (txtPorcentajeV8 == null)
            return 0f;

        string texto = txtPorcentajeV8.text;

        texto = texto.Replace("%", "");
        texto = texto.Replace(",", ".");
        texto = texto.Trim();

        float valor;

        if (float.TryParse(
            texto,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out valor))
        {
            return Mathf.Clamp01(valor / 100f);
        }

        return 0f;
    }
}