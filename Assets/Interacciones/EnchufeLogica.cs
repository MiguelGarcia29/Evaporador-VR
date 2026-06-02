using UnityEngine;
using Oculus.Interaction; // Si usas el SDK de Meta

public class EnchufeLogica : MonoBehaviour
{
    [Header("Configuración")]
    public Transform puntoDeEncaje; // Arrastra aquí el SocketPoint
    public string tagObjetivo = "Conexion";

    public AudioClip sonidoDeSalto;

    [Header("Checklist")]
    public ChecklistManager checklistManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(tagObjetivo))
        {
            Enchufar(other.gameObject);
        }
    }

    void Enchufar(GameObject bola)
    {
        // 1. Forzar a que la mano suelte la bola
        // Si usas el SDK de Meta (OVR/Interaction SDK):
        var grabbable = bola.GetComponent<Grabbable>();
        if (grabbable != null) 
        {
            grabbable.enabled = false; // Al desactivarlo, la mano la suelta automáticamente
        }

        var ray = bola.GetComponentInChildren<RayInteractable>();
        if(ray != null)
        {
            ray.enabled=false;
        }

        // 2. Quitar físicas para que no rebote ni se caiga
        Rigidbody rb = bola.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true; // Se vuelve un objeto estático
            rb.linearVelocity = Vector3.zero;
        }

        // 3. Posicionar la bola exactamente en el centro
        bola.transform.position = puntoDeEncaje.position;
        bola.transform.rotation = puntoDeEncaje.rotation;

        // 4. Hacerla hija de la caja (opcional, por si la caja se mueve)
        bola.transform.SetParent(puntoDeEncaje);

        Debug.Log("Bola conectada con éxito.");

        ChecklistManager.Instance.MarcarPaso(1);
    }
}