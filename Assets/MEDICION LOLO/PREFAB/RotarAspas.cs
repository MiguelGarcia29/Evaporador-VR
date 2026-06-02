using UnityEngine;

public class RotarAspas : MonoBehaviour
{
    [Header("Configuración de Giro")]
    [Tooltip("Velocidad de rotación en grados por segundo")]
    public float velocidad = 300f;

    [Tooltip("Eje sobre el que va a girar. Por defecto usa el eje Z (forward)")]
    public Vector3 ejeRotacion = Vector3.forward;

    void Update()
    {
        // Girar de forma constante e independiente de los fotogramas (FPS)
        transform.Rotate(ejeRotacion * velocidad * Time.deltaTime);
    }
}