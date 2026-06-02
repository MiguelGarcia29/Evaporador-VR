using UnityEngine;
using TMPro;
using System.Collections.Generic; // Requerido para usar List

public class DetectorLlenado : MonoBehaviour
{
    [System.Serializable]
    public struct CondicionLlenado
    {
        public int iteracionObjetivo;   // 0 para el primer cubo, 1 para el segundo, etc.
        public int indiceDelPaso;       // Qué número de paso en el Checklist se va a marcar
        public Material materialA_Aplicar; // El material que se pondrá en esta iteración
    }

    [Header("Configuración de Pasos Dinámicos")]
    public List<CondicionLlenado> condicionesLlenado;

    [Header("Variables de Control")]
    public int cantidadAgua = 0;
    public TextMeshPro indicador;

    [Range(0f, 1f)] public float volumenEfecto = 1f;
    public AudioClip audioEfecto;

    [Header("Checklist")]
    public ChecklistManager checklistManager;

    [HideInInspector] public int llenado = 0; // Rastrea cuántas iteraciones exitosas se han hecho
    private Renderer miRenderer;

    void Awake()
    {
        miRenderer = GetComponent<Renderer>();
    }

    void Start()
    {
        if (checklistManager == null)
        {
            checklistManager = ChecklistManager.Instance;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other == null) return;

        // Comprobamos el Tag
        if (other.CompareTag("CuboAgua"))
        {
            Debug.Log($"[DetectorLlenado] ¡Cubo detectado! Procesando iteración actual de llenado: {llenado}");

            // 1. Buscamos de forma segura el índice de la condición para evitar fallos de Structs vacíos
            int indiceConfiguracion = condicionesLlenado.FindIndex(c => c.iteracionObjetivo == llenado);

            // Si no existe esa iteración configurada en el Inspector, avisamos del error
            if (indiceConfiguracion == -1)
            {
                Debug.LogError($"[DetectorLlenado] Error: No tienes configurada la iteración {llenado} en la lista 'Condiciones Llenado' del Inspector.");
                return;
            }

            CondicionLlenado condicionActual = condicionesLlenado[indiceConfiguracion];

            // 2. Comprobamos la seguridad del orden de la Checklist
            if (checklistManager != null)
            {
                // Si el paso actual del juego NO coincide con el que exige esta iteración de agua, congelamos el proceso
                if (checklistManager.pasoActual != condicionActual.indiceDelPaso)
                {
                    Debug.LogWarning($"[LLENADO CANCELADO] Cubo rechazado. El cubo ({other.name}) exige estar en el Paso {condicionActual.indiceDelPaso}, pero la Checklist de tu juego ya va por el Paso {checklistManager.pasoActual}.");
                    return; // <-- Aquí es donde se te estaba frenando el código
                }
            }

            // 3. Si todo está en orden, ejecutamos el llenado de agua
            cantidadAgua = 100;
            actualizarIndicador();

            // Desactivamos el objeto en VR para evitar bugs de agarre antes de destruirlo
            other.gameObject.SetActive(false);

            if (AudioManager.instancia != null && audioEfecto != null)
            {
                AudioManager.instancia.ReproducirSonido(audioEfecto, volumenEfecto);
            }

            // Destruimos el cubo de agua gastado
            Destroy(other.gameObject);

            // 4. Aplicamos los efectos visuales y avanzamos el juego
            if (miRenderer != null && condicionActual.materialA_Aplicar != null)
            {
                miRenderer.material = condicionActual.materialA_Aplicar;
            }
            
            if (checklistManager != null)
            {
                checklistManager.MarcarPaso(condicionActual.indiceDelPaso);
            }

            Debug.Log($"[DetectorLlenado] ¡Éxito! Iteración {llenado} completada. Siguiente iteración esperada: {llenado + 1}");
            
            // Avanzamos al siguiente cubo
            llenado++;
        }
    }

    public void actualizarIndicador()
    {
        if (indicador != null)
        {
            indicador.SetText("" + cantidadAgua);
        }
    }

    public void CambiarVolumen(float nuevoVolumen)
    {
        volumenEfecto = nuevoVolumen;
    }
}