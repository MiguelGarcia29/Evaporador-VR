using UnityEngine;

public class BotonBombaVacio : MonoBehaviour
{
    public PizarraGeneralEvaporador pizarraGeneral;

    private bool activa = true;

    void Start()
    {
        ActualizarPizarra();
    }

    public void PulsarBoton()
    {
        activa = !activa;
        ActualizarPizarra();
    }

    void ActualizarPizarra()
    {
        if (pizarraGeneral == null) return;

        pizarraGeneral.SetBombaVacioActiva(activa);

        if (activa)
        {
            pizarraGeneral.SetPresionVacio(100f);
            pizarraGeneral.SetFaseProceso("Bomba de vacío activada");
        }
        else
        {
            pizarraGeneral.SetPresionVacio(760f);
            pizarraGeneral.SetFaseProceso("Bomba de vacío desactivada y vacío roto");
        }
    }
}