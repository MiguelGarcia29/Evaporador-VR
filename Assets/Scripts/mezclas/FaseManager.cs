using UnityEngine;
using TMPro;
using System.Collections;

public class FaseManager : MonoBehaviour
{
    [Header("Referencias")]
    public ChecklistManager checklistManager;
    public MensajeFaseUI mensajeFaseUI;
    public PizarraGeneralEvaporador pizarra;

    [System.Serializable]
    public class Fase
    {
        public string nombre;
        public int indiceInicio;
        public int indiceFin;
    }

    [Header("Fases")]
    public Fase[] fases;

    private int faseActual = 0;

    void Start()
    {
        if (fases.Length > 0)
            StartCoroutine(MostrarFaseInicial());
    }

    IEnumerator MostrarFaseInicial()
    {
        yield return new WaitForSeconds(5f);
        mensajeFaseUI?.MostrarFase($"FASE 1: {fases[0].nombre}");
        checklistManager.MostrarRango(fases[0].indiceInicio, fases[0].indiceFin);
        Debug.Log("[FaseManager] Mostrando fase inicial en pizarra");
        pizarra?.MostrarPreArranque();
    }

    void Update()
    {
        ComprobarFase();
    }

    void ComprobarFase()
    {
        if (faseActual >= fases.Length) return;

        Fase fase = fases[faseActual];

        bool faseCompletada = true;
        for (int i = fase.indiceInicio; i <= fase.indiceFin; i++)
        {
            if (!checklistManager.EstaCompletado(i))
            {
                faseCompletada = false;
                break;
            }
        }

        if (faseCompletada)
        {
            faseActual++;
            if (faseActual < fases.Length)
                MostrarMensajeFase(fases[faseActual].nombre);
        }
    }

    void MostrarMensajeFase(string nombre)
    {
        mensajeFaseUI?.MostrarFase($"FASE {faseActual + 1}: {nombre}");
        checklistManager.MostrarRango(fases[faseActual].indiceInicio, fases[faseActual].indiceFin);
        Debug.Log($"[FaseManager] Cambiando pizarra a fase {faseActual}");

        if (faseActual == 0)
            pizarra?.MostrarPreArranque();
        else if (faseActual == 1)
            pizarra?.MostrarArranque();
    }
}