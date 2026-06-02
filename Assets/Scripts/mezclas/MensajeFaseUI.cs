using UnityEngine;
using TMPro;
using System.Collections;

public class MensajeFaseUI : MonoBehaviour
{
    public TMP_Text textoFase;
    public float duracion = 3f;
    public float distanciaDelante = 1.5f;

    private Transform camara;

    void Start()
    {
        camara = Camera.main.transform;
        gameObject.SetActive(false);
    }

    public void MostrarFase(string nombreFase)
    {
        // Se coloca delante de la cara
        transform.position = camara.position + camara.forward * distanciaDelante;
        transform.rotation = Quaternion.LookRotation(transform.position - camara.position);

        textoFase.text = nombreFase;
        gameObject.SetActive(true);

        StopAllCoroutines();
        StartCoroutine(OcultarDespues());
    }

    IEnumerator OcultarDespues()
    {
        yield return new WaitForSeconds(duracion);
        gameObject.SetActive(false);
    }
}