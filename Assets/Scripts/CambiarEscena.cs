using UnityEngine;
using UnityEngine.SceneManagement; // Esto nos permite saltar de escena

public class CambiarEscena : MonoBehaviour
{
    // Esta casilla aparecerá en el Inspector para arrastrar el Canvas
    public GameObject miCanvasFinJuego;

    void Start()
    {
        // Al empezar la partida, nos aseguramos de que esté oculto
        if (miCanvasFinJuego != null)
        {
            miCanvasFinJuego.SetActive(false);
        }
    }

    // Llama a esta función desde el script de tu último paso del juego
    public void ActivarCanvasFinal()
    {
        if (miCanvasFinJuego != null)
        {
            miCanvasFinJuego.SetActive(true);
        }
    }
    
    // Esta función la llamará el botón al pulsarla
    public void IrAlQuiz()
    {
        // Cambia "EscenaDelQuiz" por el nombre exacto de tu escena de preguntas
        SceneManager.LoadScene("Clase"); 
    }
}