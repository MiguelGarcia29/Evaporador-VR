using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RefractometroController : MonoBehaviour
{
    [Header("Referencias")]
    public DissolutionController dissolutionController;
    public Button botonMedir;

    [Header("Pizarra general")]
    public PizarraGeneralEvaporador pizarraGeneral;

    [Header("Textos")]
    public TMP_Text textoResultado;
    public TMP_Text textoMensaje;

    [Header("Checklist")]
    public ChecklistManager checklistManager;

    void Start()
    {
        if (botonMedir != null)
            botonMedir.onClick.AddListener(Medir);

        LimpiarTextos();

        if (pizarraGeneral != null)
        {
            pizarraGeneral.SetFaseProceso("Refractómetro preparado para medir concentración");
            pizarraGeneral.SetConcentracionAzucar(0f);
        }
    }

    void OnDestroy()
    {
        if (botonMedir != null)
            botonMedir.onClick.RemoveListener(Medir);
    }

    public void Medir()
    {
        if (dissolutionController == null)
        {
            Mostrar("", "No hay disolución conectada");

            if (pizarraGeneral != null)
                pizarraGeneral.SetFaseProceso("Error: no hay disolución conectada al refractómetro");

            return;
        }

        if (!dissolutionController.MezclaLista)
        {
            Mostrar("", "Primero mezcla la disolución");

            if (pizarraGeneral != null)
                pizarraGeneral.SetFaseProceso("Esperando mezcla de la disolución azucarada");

            return;
        }

        string resultado = $"{dissolutionController.ConcentracionGL:F1} g/L";
        string mensaje;

        if (dissolutionController.DisolucionCorrecta()){
            mensaje = "Mezcla correcta";
            ChecklistManager.Instance.MarcarPaso(9);
        }
        else if (dissolutionController.ConcentracionGL < dissolutionController.concentracionObjetivoGL)
            mensaje = "Le falta azúcar";
        else
            mensaje = "Le sobra azúcar";

        Mostrar(resultado, mensaje);

        if (pizarraGeneral != null)
        {
            pizarraGeneral.SetConcentracionAzucar(dissolutionController.ConcentracionGL);
            pizarraGeneral.SetFaseProceso("Concentración de azúcar medida por refractometría: " + mensaje);
        }
    }

    void Mostrar(string resultado, string mensaje)
    {
        if (textoResultado != null)
            textoResultado.text = resultado;

        if (textoMensaje != null)
            textoMensaje.text = mensaje;

        Debug.Log($"[Refractómetro] {resultado} | {mensaje}");
    }

    void LimpiarTextos()
    {
        if (textoResultado != null)
            textoResultado.text = "";

        if (textoMensaje != null)
            textoMensaje.text = "";
    }
}