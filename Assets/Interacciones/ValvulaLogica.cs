using UnityEngine;
using TMPro;

public class ValvulaLogica : MonoBehaviour
{
    [Header("Referencias")]
    public TextMeshPro textDisplay;
    public GameObject valvula;

    // --- AUDIO ---
    [Header("Audio")]
    public AudioSource audioValvula; 
    [Range(0f, 1f)] public float volumenDeValvula = 1f; // Barra deslizante en el Inspector

    [Header("Configuración de Velocidad")]
    public float initialInterval = 0.2f;
    public float minInterval = 0.01f;
    public float acceleration = 0.9f;
    public float rotationSpeed = 90f;

    [Header("Estado")]
    public bool aumenta; // True = Sumar, False = Restar

    private float currentCount = 0f;
    private bool isPressed = false;
    private float timer = 0f;
    private float currentInterval;

    void Start()
    {
        ActualizarReferenciaDesdeTexto();
        currentInterval = initialInterval;
    }

    void ActualizarReferenciaDesdeTexto()
    {
        if (textDisplay != null)
        {
            string cleaned = textDisplay.text.Replace("%", "").Trim();
            float.TryParse(cleaned, out currentCount);
        }
    }

    void Update()
    {
        if (isPressed)
        {
            // Comprobamos si podemos seguir sumando o restando
            bool puedeOperar = aumenta ? (currentCount < 100) : (currentCount > 0);

            if (puedeOperar)
            {
                // --- AUDIO ---
                // Si tenemos AudioSource y NO está sonando, aplicamos el volumen del slider y reproducimos
                if (audioValvula != null && !audioValvula.isPlaying)
                {
                    audioValvula.volume = volumenDeValvula;
                    audioValvula.Play();
                }
                // -------------

                timer += Time.deltaTime;

                if (timer >= currentInterval)
                {
                    if (aumenta) currentCount++;
                    else currentCount--;

                    // Asegurar que no se pase de 0-100
                    currentCount = Mathf.Clamp(currentCount, 0, 100);

                    UpdateText();

                    // Aceleración
                    currentInterval = Mathf.Max(minInterval, currentInterval * acceleration);
                    timer = 0f;
                }

                // Rotación visual
                if (valvula != null)
                {
                    float factorAceleracion = initialInterval / currentInterval;
                    float dir = aumenta ? 1f : -1f;
                    valvula.transform.Rotate(0, 0, dir * (rotationSpeed * factorAceleracion) * Time.deltaTime);
                }
            }
            else
            {
                // --- AUDIO ---
                // Si ya no puede operar (llegó a 0 o 100) paramos el sonido
                if (audioValvula != null && audioValvula.isPlaying)
                {
                    audioValvula.Stop();
                }
            }
        }

        // Esto asegura que si mueves el slider MIENTRAS la válvula está sonando, el volumen cambie en tiempo real
        if (audioValvula != null && audioValvula.isPlaying)
        {
            audioValvula.volume = volumenDeValvula;
        }
    }

    public void OnButtonPressed()
    {
        isPressed = true;
        currentInterval = initialInterval;

        ActualizarReferenciaDesdeTexto();

        if (aumenta && currentCount < 100) currentCount++;
        else if (!aumenta && currentCount > 0) currentCount--;

        currentCount = Mathf.Clamp(currentCount, 0, 100);
        UpdateText();
    }

    public void OnButtonReleased()
    {
        isPressed = false;
        timer = 0f;
        
        // --- AUDIO ---
        // Cortamos el sonido inmediatamente al soltar el botón
        if (audioValvula != null)
        {
            audioValvula.Stop();
        }
        // -------------
    }

    void UpdateText()
    {
        if (textDisplay != null)
        {
            textDisplay.text = Mathf.RoundToInt(currentCount).ToString() + "%";
        }
    }

    // --- FUNCIÓN PARA EL SLIDER DE LA UI ---
    public void CambiarVolumenValvula(float nuevoVolumen)
    {
        volumenDeValvula = nuevoVolumen;
    }
}