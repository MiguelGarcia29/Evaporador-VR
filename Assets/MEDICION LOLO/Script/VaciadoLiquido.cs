using UnityEngine;

public class VaciadoLiquido : MonoBehaviour
{
    public PizarraGeneralEvaporador pizarraGeneral;

    [Header("Tipo")]
    public bool esConcentrado = true;

    [Header("Volumen")]
    public float volumenActual = 0f;
    public float volumenMaximo = 5f;

    [Header("Estado")]
    public bool valvulaAbierta = false;

    [Header("Velocidad")]
    public float velocidadLlenado = 0.5f;

    [Header("Visual líquido")]
    public Transform liquidoVisual;

    public float escalaMinY = 0.01f;
    public float escalaMaxY = 1.2f;
    void Update()
    {
        if (!valvulaAbierta) return;

        volumenActual += velocidadLlenado * Time.deltaTime;

        volumenActual = Mathf.Clamp(
            volumenActual,
            0f,
            volumenMaximo
        );

        ActualizarPizarra();
        ActualizarLiquidoVisual();
    }

    void ActualizarPizarra()
    {
        if (pizarraGeneral == null) return;

        if (esConcentrado)
        {
            pizarraGeneral.SetVolumenConcentrado(
                volumenActual
            );

            pizarraGeneral.SetFaseProceso(
                "Vaciando concentrado"
            );
        }
        else
        {
            pizarraGeneral.SetVolumenEvaporado(
                volumenActual
            );

            pizarraGeneral.SetFaseProceso(
                "Vaciando evaporado"
            );
        }
    }

    void ActualizarLiquidoVisual()
    {
        if (liquidoVisual == null) return;

        if (!liquidoVisual.gameObject.activeSelf)
        {
            liquidoVisual.gameObject.SetActive(true);
        }

        float porcentaje = volumenActual / volumenMaximo;

        Vector3 escala = liquidoVisual.localScale;

        escala.y = Mathf.Lerp(
            escalaMinY,
            escalaMaxY,
            porcentaje
        );

        liquidoVisual.localScale = escala;

        Vector3 posicion = liquidoVisual.localPosition;

        posicion.y = escala.y / 2f;

        liquidoVisual.localPosition = posicion;
    }
    public void AbrirValvula()
    {
        valvulaAbierta = true;
    }

    public void CerrarValvula()
    {
        valvulaAbierta = false;
    }
}