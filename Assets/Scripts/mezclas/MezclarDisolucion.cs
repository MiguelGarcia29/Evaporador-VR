using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MezclarDisolucion : MonoBehaviour
{
    [Header("Referencias")]
    public Slider sliderAgua;
    public Slider sliderAzucar;
    public Button botonMezclar;

    public Transform azucarVisual;
    public Renderer aguaRenderer;

    [Header("Controlador")]
    public DissolutionController dissolutionController;

    [Header("Colores del agua")]
    public Color colorAguaNormal = new Color(0.2f, 0.7f, 1f);
    public Color colorAguaMezclada = new Color(1f, 0.85f, 0.25f);

    [Header("Animación")]
    public float duracionMezcla = 2f;

    private Vector3 escalaInicialAzucar;
    private Material materialAgua;
    private bool mezclando = false;
    private Vector3 posicionInicialAzucar;
    private float baseAzucarY;

    void Start()
    {
        if (azucarVisual != null)
        {
            escalaInicialAzucar = azucarVisual.localScale;

            // En Unity, un Cylinder mide 2 unidades de alto.
            baseAzucarY = azucarVisual.position.y - azucarVisual.localScale.y;
        }

        if (aguaRenderer != null)
        {
            materialAgua = aguaRenderer.material;
            materialAgua.color = colorAguaNormal;
        }

        if (botonMezclar != null)
            botonMezclar.onClick.AddListener(Mezclar);
    }

    void EscalarAzucarDesdeAbajo(Vector3 escalaInicio, float nuevaEscalaY)
{
    if (azucarVisual == null) return;

    float diferenciaY = escalaInicio.y - nuevaEscalaY;

    azucarVisual.localScale = new Vector3(
        escalaInicio.x,
        nuevaEscalaY,
        escalaInicio.z
    );

    azucarVisual.localPosition = new Vector3(
        azucarVisual.localPosition.x,
        posicionInicialAzucar.y - diferenciaY,
        azucarVisual.localPosition.z
    );
}


    public void Mezclar()
    {
        if (mezclando) return;

        float agua = sliderAgua != null ? sliderAgua.value : 0f;
        float azucar = sliderAzucar != null ? sliderAzucar.value : 0f;

        if (agua <= 0f || azucar <= 0f)
        {
            Debug.Log("Añade agua y azúcar antes de mezclar.");
            return;
        }

        StartCoroutine(AnimacionMezcla());
    }

    IEnumerator AnimacionMezcla()
    {
        mezclando = true;

        if (botonMezclar != null)
            botonMezclar.interactable = false;

        Vector3 escalaInicio = azucarVisual != null ? azucarVisual.localScale : Vector3.one;
        Vector3 escalaFinal = new Vector3(escalaInicio.x, 0.01f, escalaInicio.z);

        Color colorInicio = materialAgua != null ? materialAgua.color : colorAguaNormal;

        float tiempo = 0f;

        while (tiempo < duracionMezcla)
        {
            tiempo += Time.deltaTime;
            float t = tiempo / duracionMezcla;

            if (azucarVisual != null)
            {
                float nuevaAltura = Mathf.Lerp(escalaInicio.y, 0.01f, t);

                azucarVisual.localScale = new Vector3(
                escalaInicio.x,
                nuevaAltura,
                escalaInicio.z);

            azucarVisual.position = new Vector3(
            azucarVisual.position.x,
            baseAzucarY + nuevaAltura,
            azucarVisual.position.z);
        }



            if (materialAgua != null)
                materialAgua.color = Color.Lerp(colorInicio, colorAguaMezclada, t);

            yield return null;
        }

        if (azucarVisual != null)
            azucarVisual.localScale = escalaFinal;

        if (materialAgua != null)
            materialAgua.color = colorAguaMezclada;

        if (dissolutionController != null)
            dissolutionController.MarcarMezclaLista();

        mezclando = false;

        if (botonMezclar != null)
            botonMezclar.interactable = true;

        Debug.Log("Mezcla completada.");
    }
}
