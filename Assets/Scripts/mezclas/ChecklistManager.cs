using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class ChecklistManager : MonoBehaviour
{
    public static ChecklistManager Instance { get; private set; }

    [Header("UI")]
    public Transform contenedor;
    public GameObject itemPrefab;

    [Header("Configuración")]
    [SerializeField] private int maxPasosVisibles = 5;

    [Header("Pasos")]
    [SerializeField]
    private string[] pasos = new string[] { };

    private List<ChecklistItemUI> itemsInstanciados = new List<ChecklistItemUI>();
    public int pasoActual = 0;

    private int rangoInicio = 0;
    private int rangoFin = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        rangoFin = pasos.Length - 1;
        ActualizarListaVisible();
    }

    void ActualizarListaVisible()
    {
        foreach (Transform child in contenedor)
            Destroy(child.gameObject);

        itemsInstanciados.Clear();

        int indiceInicio = Mathf.Max(rangoInicio, pasoActual);

        for (int i = indiceInicio; i <= rangoFin && itemsInstanciados.Count < maxPasosVisibles; i++)
        {
            GameObject go = Instantiate(itemPrefab, contenedor);
            ChecklistItemUI item = go.GetComponent<ChecklistItemUI>();
            item.Setup(i, pasos[i]);
            if (i < pasoActual) item.SetCompletado(true);
            itemsInstanciados.Add(item);
        }
    }

    public void MostrarRango(int indiceInicio, int indiceFin)
    {
        rangoInicio = indiceInicio;
        rangoFin = indiceFin;
        pasoActual = indiceInicio;
        ActualizarListaVisible();
    }

    public void MarcarPaso(int index)
    {

        if (index >= 0 && index < pasos.Length)
        {
            if (index == pasoActual)
            {
                pasoActual++;
                ActualizarListaVisible();
            }
        }
    }

    public void DesmarcarPaso(int index)
    {
        if (index >= 0 && index < pasos.Length)
        {
            if (index < pasoActual)
            {
                pasoActual = index;
                ActualizarListaVisible();
            }
        }
    }

    public void MarcarPasoPorNombre(string nombre)
    {
        int index = System.Array.IndexOf(pasos, nombre);
        if (index != -1)
            MarcarPaso(index);
    }

    public bool EstaCompletado(int index)
    {
        return index < pasoActual;
    }

    public bool TodosCompletados()
    {
        return pasoActual >= pasos.Length;
    }
}