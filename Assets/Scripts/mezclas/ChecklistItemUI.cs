using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ChecklistItemUI : MonoBehaviour
{
    public TMP_Text texto;
    public Image iconoCheck;

    public bool Completado { get; private set; }
    public string Texto { get; private set; }

    private Color colorPendiente = new Color(0.6f, 0.6f, 0.6f);
    private Color colorCompletado = new Color(0.2f, 0.8f, 0.4f);

    public void Setup(int index, string descripcion)
    {
        Texto = descripcion;
        texto.text = $"{index + 1}. {descripcion}";
        SetCompletado(false);
    }

    public void SetCompletado(bool valor)
    {
        Completado = valor;
        iconoCheck.color = valor ? colorCompletado : colorPendiente;
        texto.fontStyle = valor ? FontStyles.Strikethrough : FontStyles.Normal;
        texto.color = valor ? colorCompletado : colorPendiente;
    }
}