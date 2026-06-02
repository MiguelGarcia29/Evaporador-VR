using UnityEngine;

public class DetectorMuestra : MonoBehaviour
{
    public PizarraGeneralEvaporador pizarraGeneral;

    private bool muestraDetectada = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Muestra"))
        {
            muestraDetectada = true;

            Debug.Log("Muestra colocada");

            if (pizarraGeneral != null)
            {
                pizarraGeneral.SetFaseProceso(
                    "Muestra colocada en refractómetro"
                );

                pizarraGeneral.SetConcentracionAzucar(35f);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Muestra"))
        {
            muestraDetectada = false;
        }
    }
}