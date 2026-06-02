using UnityEngine;

public class ControladorTemperatura : MonoBehaviour
{
    [Header("Pizarra")]
    public PizarraGeneralEvaporador pizarraGeneral;

    [Header("Estados")]
    public bool vaporActivo = false;
    public bool refrigeracionActiva = false;

    [Header("Temperatura")]
    public float temperaturaActual = 25f;

    public float temperaturaMin = 25f;
    public float temperaturaMax = 95f;

    public float velocidadCalentamiento = 15f;
    public float velocidadEnfriamiento = 10f;

    void Update()
    {
        SimularTemperatura();
        ActualizarPizarra();
    }

    void SimularTemperatura()
    {
        // SUBE TEMPERATURA
        if (vaporActivo)
        {
            temperaturaActual +=
                velocidadCalentamiento * Time.deltaTime;
        }
        else
        {
            temperaturaActual -=
                velocidadEnfriamiento * Time.deltaTime;
        }

        // REFRIGERACIÓN EXTRA
        if (refrigeracionActiva)
        {
            temperaturaActual -=
                velocidadEnfriamiento * 0.5f * Time.deltaTime;
        }

        temperaturaActual =
            Mathf.Clamp(
                temperaturaActual,
                temperaturaMin,
                temperaturaMax
            );
    }

    void ActualizarPizarra()
    {
        if (pizarraGeneral != null)
        {
            pizarraGeneral.SetTemperatura(temperaturaActual);
        }
    }

    // =========================
    // BOTONES
    // =========================

    public void ActivarVapor()
    {
        vaporActivo = true;

        if (pizarraGeneral != null)
        {
            pizarraGeneral.SetVaporActivo(true);
            pizarraGeneral.SetFaseProceso(
                "Vapor V11 activado"
            );
        }
    }

    public void DesactivarVapor()
    {
        vaporActivo = false;

        if (pizarraGeneral != null)
        {
            pizarraGeneral.SetVaporActivo(false);
            pizarraGeneral.SetFaseProceso(
                "Vapor V11 desactivado"
            );
        }
    }

    public void ActivarRefrigeracion()
    {
        refrigeracionActiva = true;

        if (pizarraGeneral != null)
        {
            pizarraGeneral.SetRefrigeracionActiva(true);
        }
    }

    public void DesactivarRefrigeracion()
    {
        refrigeracionActiva = false;

        if (pizarraGeneral != null)
        {
            pizarraGeneral.SetRefrigeracionActiva(false);
        }
    }
}