using UnityEngine;

public class TogglePanelRotametroVR : MonoBehaviour
{
    public GameObject panelCaudal;

    private bool abierto = false;

    void Start()
    {
        if (panelCaudal != null)
            panelCaudal.SetActive(false);
    }

    public void AlternarPanel()
    {
        if (panelCaudal == null)
            return;

        abierto = !abierto;

        panelCaudal.SetActive(abierto);
    }
}