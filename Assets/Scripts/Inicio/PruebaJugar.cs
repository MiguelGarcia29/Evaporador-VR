using UnityEngine;
using UnityEngine.SceneManagement;

public class PruebaJugar : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void soltarLog()
    {
        Debug.Log("PULSADO BOTON JUGAR");
    }

    public void CargarEscena(string nombreEscena)
    {
        // Esto buscará la escena por su nombre y la cargará
        SceneManager.LoadScene(nombreEscena);
    }
}
