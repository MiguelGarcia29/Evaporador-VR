using UnityEngine;

public class ControladorCanvasFinal : MonoBehaviour
{
    [Header("Arrastra aquí el objeto PANEL hijo del Canvas")]
    public GameObject panelContenido;

    public ChecklistManager checklistManager;

    void Start()
    {
        // Al empezar el juego, el panel se vuelve invisible automáticamente
        if (panelContenido != null)
        {
            panelContenido.SetActive(false);
        }
        else
        {
            Debug.LogWarning("¡Oye! Olvidaste arrastrar el Panel al script en el Inspector.");
        }

        if (checklistManager == null)
        {
            checklistManager = ChecklistManager.Instance;
        }
    }

    void FixedUpdate()
    {

        if (ChecklistManager.Instance.pasoActual == 22)
        {
            MostrarCanvasFinal();
        }
    }

    // Esta es la función pública que llamaremos desde tu último paso del juego
    public void MostrarCanvasFinal()
    {
        if (panelContenido != null)
        {
            panelContenido.SetActive(true);
        }
    }
}