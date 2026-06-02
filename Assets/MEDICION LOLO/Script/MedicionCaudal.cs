using UnityEngine;
using TMPro;
using System.Globalization;
using System.Collections.Generic; // Requerido para usar List

public class MedicionCaudal : MonoBehaviour
{
    [System.Serializable]
    public struct CondicionPasoMedicion
    {
        public int indiceDelPaso; // El número de índice en el Checklist (0, 1, 2...)
    }

    [Header("Configuración de Checklist")]
    public ChecklistManager checklistManager;
    public List<CondicionPasoMedicion> pasosAlPararMedicion; // Lista de pasos que se completan al dar "Parar"

    [Header("Pizarra general")]
    public PizarraGeneralEvaporador pizarraGeneral;

    [Header("Válvula V1 - alimentación")]
    public TMP_Text txtPorcentajeValvulaV1;

    [Range(0f, 1f)]
    public float aperturaV1 = 0f;

    [Header("Caudal del rotámetro")]
    public float caudalMin = 5f;
    public float caudalMax = 50f;

    [Header("Rotámetro")]
    public Transform flotador;
    public float alturaMin = -0.8f;
    public float alturaMax = 0.2f;

    [Header("Agua recogida")]
    public Transform agua;
    public float volumenMaxLitros = 5f;
    public float escalaAguaMinY = 0.01f;
    public float escalaAguaMaxY = 1f;

    [Header("UI")]
    public TMP_Text txtRotametro;
    public TMP_Text txtTiempo;
    public TMP_Text txtVolumen;
    public TMP_Text txtResultado;
    public TMP_Text txtEstado;

    private bool midiendo = false;
    private float tiempo = 0f;
    private float volumen = 0f;
    private float caudalAbsoluto = 0f;

    void Start()
    {
        // Si no se arrastró el manager en el inspector, buscamos la instancia activa
        if (checklistManager == null)
        {
            checklistManager = ChecklistManager.Instance;
        }

        ReiniciarTodo();
    }

    void Update()
    {
        float caudalActual = ObtenerCaudalActual();

        MoverFlotador(caudalActual);

        if (midiendo && caudalActual > 0f)
        {
            tiempo += Time.deltaTime;

            float litrosPorSegundo = caudalActual / 3600f;
            volumen += litrosPorSegundo * Time.deltaTime;
            volumen = Mathf.Clamp(volumen, 0f, volumenMaxLitros);

            ActualizarAgua();
        }

        ActualizarUI(caudalActual);
        ActualizarPizarra(caudalActual);
    }

    float ObtenerCaudalActual()
    {
        aperturaV1 = LeerPorcentaje(txtPorcentajeValvulaV1);

        if (aperturaV1 <= 0.01f)
            return 0f;

        return Mathf.Lerp(caudalMin, caudalMax, aperturaV1);
    }

    float LeerPorcentaje(TMP_Text textoTMP)
    {
        if (textoTMP == null)
            return 0f;

        string texto = textoTMP.text;
        texto = texto.Replace("%", "");
        texto = texto.Replace(" ", "");
        texto = texto.Replace(",", ".");

        float porcentaje;

        if (float.TryParse(
            texto,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out porcentaje
        ))
        {
            return Mathf.Clamp01(porcentaje / 100f);
        }

        return 0f;
    }

    void MoverFlotador(float caudal)
    {
        if (flotador == null)
            return;

        float t = 0f;

        if (caudal > 0f)
            t = Mathf.InverseLerp(caudalMin, caudalMax, caudal);

        Vector3 pos = flotador.localPosition;
        float objetivoY = Mathf.Lerp(alturaMin, alturaMax, t);

        pos.y = Mathf.Lerp(pos.y, objetivoY, Time.deltaTime * 3f);
        flotador.localPosition = pos;
    }

    void ActualizarAgua()
    {
        if (agua == null)
            return;

        if (!agua.gameObject.activeSelf)
            agua.gameObject.SetActive(true);

        float t = volumen / volumenMaxLitros;

        Vector3 escala = agua.localScale;
        escala.y = Mathf.Lerp(escalaAguaMinY, escalaAguaMaxY, t);
        agua.localScale = escala;

        Vector3 pos = agua.localPosition;
        pos.y = escala.y / 2f;
        agua.localPosition = pos;
    }

    void ReiniciarAgua()
    {
        if (agua == null)
            return;

        Vector3 escala = agua.localScale;
        escala.y = escalaAguaMinY;
        agua.localScale = escala;

        Vector3 pos = agua.localPosition;
        pos.y = escalaAguaMinY / 2f;
        agua.localPosition = pos;

        agua.gameObject.SetActive(false);
    }

    void ActualizarUI(float caudalActual)
    {
        if (txtRotametro != null)
            txtRotametro.text = "Rotámetro: " + caudalActual.ToString("F1") + " L/h";

        if (txtTiempo != null)
            txtTiempo.text = "Tiempo: " + tiempo.ToString("F1") + " s";

        if (txtVolumen != null)
            txtVolumen.text = "Volumen: " + volumen.ToString("F2") + " L";

        if (txtResultado != null)
            txtResultado.text = "Caudal absoluto: " + caudalAbsoluto.ToString("F1") + " L/h";

        if (txtEstado != null && !midiendo)
        {
            if (caudalActual <= 0f)
                txtEstado.text = "Estado: Esperando";
            else
                txtEstado.text = "Estado: V1 abierta, caudal regulado";
        }
    }

    void ActualizarPizarra(float caudalActual)
    {
        if (pizarraGeneral == null)
            return;

        pizarraGeneral.SetCaudalAlimentacion(caudalActual);
        pizarraGeneral.SetVolumenRecogido(volumen);
        pizarraGeneral.SetCaudalAbsoluto(caudalAbsoluto);

        if (midiendo)
            pizarraGeneral.SetFaseProceso("Midiendo volumen recogido para calcular caudal absoluto");
        else if (caudalActual > 0f)
            pizarraGeneral.SetFaseProceso("Caudal regulado mediante V1 y medido en rotámetro");
        else
            pizarraGeneral.SetFaseProceso("Pre-arranque del evaporador");
    }

    public void IniciarMedicion()
    {
        tiempo = 0f;
        volumen = 0f;
        caudalAbsoluto = 0f;
        midiendo = true;

        ReiniciarAgua();

        if (txtEstado != null)
            txtEstado.text = "Estado: Midiendo...";

        if (pizarraGeneral != null)
        {
            pizarraGeneral.SetFaseProceso("Midiendo volumen de agua recogido en un tiempo determinado");
            pizarraGeneral.SetVolumenRecogido(0f);
            pizarraGeneral.SetCaudalAbsoluto(0f);
        }
    }

    public void PararMedicion()
    {
        midiendo = false;

        if (tiempo > 0f)
            caudalAbsoluto = (volumen / tiempo) * 3600f;

        if (txtEstado != null)
            txtEstado.text = "Estado: Medición completada";

        if (pizarraGeneral != null)
        {
            pizarraGeneral.SetCaudalAbsoluto(caudalAbsoluto);
            pizarraGeneral.SetVolumenRecogido(volumen);
            pizarraGeneral.SetFaseProceso("Caudal calculado por método absoluto");
        }

        // ========================================================
        // COMPROBACIÓN DE PASOS DE CHECKLIST AL PARAR MEDICIÓN
        // ========================================================
        if (checklistManager != null)
        {
            int pasoActualIndice = checklistManager.pasoActual;

            // Buscamos si el paso en el que va el juego coincide con alguno asignado en el Inspector
            CondicionPasoMedicion condicionEncontrada = pasosAlPararMedicion.Find(p => p.indiceDelPaso == pasoActualIndice);

            // Si coincide, se tacha de la lista
            if (condicionEncontrada.indiceDelPaso == pasoActualIndice)
            {
                checklistManager.MarcarPaso(pasoActualIndice);
            }
        }
    }

    public void ReiniciarTodo()
    {
        tiempo = 0f;
        volumen = 0f;
        caudalAbsoluto = 0f;
        midiendo = false;

        if (flotador != null)
        {
            Vector3 pos = flotador.localPosition;
            pos.y = alturaMin;
            flotador.localPosition = pos;
        }

        ReiniciarAgua();

        if (txtEstado != null)
            txtEstado.text = "Estado: Esperando";

        if (pizarraGeneral != null)
        {
            pizarraGeneral.SetFaseProceso("Pre-arranque del evaporador");
            pizarraGeneral.SetCaudalAlimentacion(0f);
            pizarraGeneral.SetVolumenRecogido(0f);
            pizarraGeneral.SetCaudalAbsoluto(0f);
        }
    }
}