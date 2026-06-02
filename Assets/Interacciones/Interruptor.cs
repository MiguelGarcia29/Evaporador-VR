using UnityEngine;
using System.Collections.Generic; // Requerido para usar List

// Obligamos a que el objeto tenga un MeshRenderer para no dar errores
[RequireComponent(typeof(MeshRenderer))]
public class CuboInterruptorColor : MonoBehaviour
{
    [System.Serializable]
    public struct CondicionPasoInterruptor
    {
        public int indiceDelPaso;   // El número de índice en el Checklist (0, 1, 2...)
        public bool estadoRequerido; // ¿Debe estar en true o en false para completar el paso?
    }

    private MeshRenderer meshRenderer;

    [Header("Configuración de Checklist")]
    public ChecklistManager checklistManager;
    public List<CondicionPasoInterruptor> condicionesPasos;

    [Header("Configuración de Materiales")]
    public Material materialTrue;
    public Material materialFalse;

    public bool estado = false;

    [Range(0f, 1f)] public float volumenEfecto = 1f;
    public AudioClip audioEfecto;

    void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    void Start()
    {
        // Si no se asignó en el inspector, buscamos el manager
        if (checklistManager == null)
        {
            checklistManager = ChecklistManager.Instance;
        }

        // Aplicamos el material inicial según el estado por defecto
        ActualizarMaterial();
    }

    public void CambiarVolumen(float nuevoVolumen)
    {
        volumenEfecto = nuevoVolumen;
    }

    public void AlternarEstado()
    {
        estado = !estado;
        ActualizarMaterial();
        Debug.Log("Estado cambiado a: " + estado);

        if (AudioManager.instancia != null && audioEfecto != null)
        {
            AudioManager.instancia.ReproducirSonido(audioEfecto, volumenEfecto);
        }

        // ========================================================
        // COMPROBACIÓN DEL CHECKLIST
        // ========================================================
        if (checklistManager != null)
        {
            int pasoActualIndice = checklistManager.pasoActual;

            // Buscamos si el paso actual del juego tiene una condición en este interruptor
            CondicionPasoInterruptor condicionActiva = condicionesPasos.Find(p => p.indiceDelPaso == pasoActualIndice);

            // Si se encuentra la condición para el paso actual
            if (condicionActiva.indiceDelPaso == pasoActualIndice)
            {
                // Comprobamos si el estado actual del interruptor coincide con el que pide el paso
                if (estado == condicionActiva.estadoRequerido)
                {
                    checklistManager.MarcarPaso(pasoActualIndice);
                }
            }
        }
    }

    private void ActualizarMaterial()
    {
        if (meshRenderer == null) return;

        if (estado)
        {
            meshRenderer.material = materialTrue;
        }
        else
        {
            meshRenderer.material = materialFalse;
        }
    }
}