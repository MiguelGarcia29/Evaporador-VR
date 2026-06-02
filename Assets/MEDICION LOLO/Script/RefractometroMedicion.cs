using UnityEngine;
using TMPro;

public class RefractometroMedicion : MonoBehaviour
{
    [Header("Pizarra")]
    public PizarraGeneralEvaporador pizarraGeneral;

    [Header("Datos")]
    public VaciadoLiquido vaciadoConcentrado;

    [Header("UI")]
    public TMP_Text textoResultado;
    public GameObject botonMedir;

    [Header("Configuración")]
    public float volumenMinimoParaMedir = 0.2f;
    public float concentracionResultado = 35f;

    private bool muestraDisponible = false;

    void Update()
    {
        ComprobarMuestra();
    }

    void ComprobarMuestra()
    {
        if (vaciadoConcentrado == null) return;

        muestraDisponible = vaciadoConcentrado.volumenActual >= volumenMinimoParaMedir;

        if (botonMedir != null)
        {
            botonMedir.SetActive(muestraDisponible);
        }
    }

    public void Medir()
    {
        if (!muestraDisponible)
        {
            if (textoResultado != null)
                textoResultado.text = "No hay muestra suficiente";

            return;
        }

        if (textoResultado != null)
            textoResultado.text = concentracionResultado.ToString("F1") + " °Brix";

        if (pizarraGeneral != null)
        {
            pizarraGeneral.SetConcentracionAzucar(concentracionResultado);
            pizarraGeneral.SetFaseProceso("Concentrado analizado por refractometría");
        }

        ChecklistManager.Instance.MarcarPaso(22);
    }
}