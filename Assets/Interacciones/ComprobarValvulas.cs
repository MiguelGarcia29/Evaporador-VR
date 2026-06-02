using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class ComprobarValvulas : MonoBehaviour
{
    [System.Serializable]
    public struct CondicionValvula
    {
        public int indiceDelPaso;

        [Range(0f, 100f)]
        public float porcentajeRequerido;
    }
    

    [Header("Configuración de Pasos")]
    public List<CondicionValvula> condicionesPasos;
    [Header("Control de vaciado")]
    public VaciadoLiquido vaciadoLiquido;
    public bool estaValvulaControlaVaciado = false;
    [Header("Componentes Requeridos")]
    public ChecklistManager checklistManager;
    public TextMeshPro indicador;

    [Header("Control de temperatura / vapor")]
    public ControladorTemperatura controladorTemperatura;
    public bool estaValvulaControlaVapor = true;

    [Header("Estado de la Válvula")]
    public float porcentajeAperturaActual = 0f;

    [SerializeField]
    private float margenError = 1f;

    private bool inicializado = false;
    private float ultimoPorcentaje = -999f;

    void Start()
    {
        if (checklistManager == null)
        {
            checklistManager = ChecklistManager.Instance;
        }

        Invoke(nameof(ActivarComprobacion), 0.2f);
    }

    void ActivarComprobacion()
    {
        inicializado = true;
    }

    void Update()
    {
        if (!inicializado) return;

        ActualizarPorcentajeDesdeTexto();

        if (Mathf.Approximately(porcentajeAperturaActual, ultimoPorcentaje))
            return;

        ultimoPorcentaje = porcentajeAperturaActual;

        ActualizarSistemaVapor();
        ActualizarSistemaVaciado();
        if (checklistManager == null) return;

        int pasoActualIndice = checklistManager.pasoActual;

        CondicionValvula condicionActiva =
            condicionesPasos.Find(c => c.indiceDelPaso == pasoActualIndice);

        if (!condicionExiste(condicionActiva, pasoActualIndice))
            return;

        if (Mathf.Abs(porcentajeAperturaActual - condicionActiva.porcentajeRequerido) <= margenError)
        {
            Debug.Log($"Paso {pasoActualIndice} completado automáticamente.");
            checklistManager.MarcarPaso(pasoActualIndice);
        }
    }

    void ActualizarPorcentajeDesdeTexto()
    {
        if (indicador == null || string.IsNullOrEmpty(indicador.text))
            return;

        string textoLimpio = indicador.text.Replace("%", "").Trim();
        textoLimpio = textoLimpio.Replace(",", ".");

        if (float.TryParse(
            textoLimpio,
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture,
            out float resultado))
        {
            porcentajeAperturaActual = Mathf.Clamp(resultado, 0f, 100f);
        }
    }

    void ActualizarSistemaVapor()
    {
        if (!estaValvulaControlaVapor) return;
        if (controladorTemperatura == null) return;

        if (porcentajeAperturaActual > 0f)
        {
            controladorTemperatura.ActivarVapor();
        }
        else
        {
            controladorTemperatura.DesactivarVapor();
        }
    }   
    void ActualizarSistemaVaciado()
    {
        if (!estaValvulaControlaVaciado) return;
        if (vaciadoLiquido == null) return;

        if (porcentajeAperturaActual > 0f)
        {
            vaciadoLiquido.AbrirValvula();
        }
        else
        {
            vaciadoLiquido.CerrarValvula();
        }
    }

    bool condicionExiste(CondicionValvula condicion, int paso)
    {
        return condicionesPasos.Exists(c => c.indiceDelPaso == paso);
    }
}