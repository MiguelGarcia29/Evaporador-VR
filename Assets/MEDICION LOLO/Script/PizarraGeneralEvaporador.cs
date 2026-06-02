using UnityEngine;
using TMPro;

public class PizarraGeneralEvaporador : MonoBehaviour
{
    [Header("Textos")]
    public TMP_Text textoVariables;
    public TMP_Text textoEstadoProceso;
    public TMP_Text textoProcedimiento;
    public TMP_Text textoSeguridad;
    [Header("Variables dinámicas")]
    public float caudalAlimentacion;
    public float presionVacio;
    public float temperatura;
    public float volumenRecogido;
    public float caudalAbsoluto;
    public float concentracionAzucar;
    public float volumenConcentrado;
    public float volumenEvaporado;
    public bool vaporActivo;
    public bool refrigeracionActiva;
    public bool bombaVacioActiva;

    public string faseProceso = "Pre-arranque";

    private bool preArranqueCompletado = false;

    void Start()
    {
        MostrarPreArranque();
        ActualizarPizarra();
    }

    public void ActualizarPizarra()
    {
        if (textoVariables != null)
        {
            textoVariables.text =
                "VARIABLES EN TIEMPO REAL\n\n" +
                "• Caudal alimentación: " + caudalAlimentacion.ToString("F1") + " L/h\n" +
                "• Caudal absoluto: " + caudalAbsoluto.ToString("F1") + " L/h\n" +
                "• Volumen recogido: " + volumenRecogido.ToString("F2") + " L\n" +
                "• Presión de vacío: " + presionVacio.ToString("F1") + " Torr\n" +
                "• Temperatura: " + temperatura.ToString("F1") + " ºC\n" +
                "• Concentración azúcar: " + concentracionAzucar.ToString("F1") + " °Brix\n" +
                "• Volumen concentrado: " + volumenConcentrado.ToString("F2") + " L\n" +
                "• Volumen evaporado: " + volumenEvaporado.ToString("F2") + " L\n" +
                "• Vapor: " + Estado(vaporActivo) + "\n" +
                "• Refrigeración: " + Estado(refrigeracionActiva) + "\n" +
                "• Bomba vacío: " + Estado(bombaVacioActiva);
        }

        if (textoEstadoProceso != null)
        {
            textoEstadoProceso.text =
                "FASE DEL PROCESO\n" +
                faseProceso;
        }
    }

    public void MostrarPreArranque()
    {
        preArranqueCompletado = false;
        faseProceso = "Pre-arranque: comprobación y medida inicial de caudal";

        if (textoProcedimiento != null)
        {
            textoProcedimiento.text =
                "PROCEDIMIENTO: PRE-ARRANQUE\n\n" +
                "1. Comprobar posición de válvulas.\n" +
                "2. Llenar tanque de alimentación con agua.\n" +
                "3. Conectar bomba de vacío.\n" +
                "4. Regular presión con V8.\n" +
                "5. Regular caudal con V1.\n" +
                "6. Leer caudal en el rotámetro.\n" +
                "7. Medir volumen recogido.\n" +
                "8. Calcular caudal absoluto.";
        }
        if (textoSeguridad != null)
        {
            textoSeguridad.gameObject.SetActive(true);

            textoSeguridad.text =
                "SEGURIDAD:\n" +
                "- No meter vapor sin refrigeración.\n" +
                "- Cortar vapor antes de romper vacío.\n" +
                "- En emergencia: cortar vapor y abrir V8.";
        }
        ActualizarPizarra();
    }

    public void MostrarArranque()
    {
        faseProceso = "Arranque: concentración de disolución azucarada";

        if (textoProcedimiento != null)
        {
            textoProcedimiento.text =
                "PROCEDIMIENTO: ARRANQUE\n\n" +
                "1. Preparar disolución de azúcar.\n" +
                "2. Llenar tanque de alimentación.\n" +
                "3. Poner refrigerantes en marcha.\n" +
                "4. Conectar bomba de vacío.\n" +
                "5. Abrir vapor de calefacción V11.\n" +
                "6. Regular caudal con V1.\n" +
                "7. Concentrar durante un tiempo.\n" +
                "8. Romper vacío con V8.\n" +
                "9. Cerrar vapor de calefacción.\n" +
                "10. Abrir V3 y recoger concentrado.\n" +
                "11. Medir volumen concentrado.\n" +
                "12. Abrir V7 y recoger evaporado.\n" +
                "13. Medir volumen evaporado.\n" +
                "14. Llevar muestra al refractómetro.\n" +
                "15. Medir concentración por refractometría.";
        }   
        if (textoSeguridad != null)
        {
           textoSeguridad.gameObject.SetActive(false);
        }

        ActualizarPizarra();
    }

    public void CompletarPreArranque()
    {
        if (preArranqueCompletado) return;

        preArranqueCompletado = true;
        MostrarArranque();
    }

    string Estado(bool activo)
    {
        return activo ? "ACTIVO" : "INACTIVO";
    }

    public void SetCaudalAlimentacion(float valor)
    {
        caudalAlimentacion = valor;
        ActualizarPizarra();
    }

    public void SetCaudalAbsoluto(float valor)
    {
        caudalAbsoluto = valor;
        ActualizarPizarra();
    }

    public void SetVolumenRecogido(float valor)
    {
        volumenRecogido = valor;
        ActualizarPizarra();
    }

    public void SetPresionVacio(float valor)
    {
        presionVacio = valor;
        ActualizarPizarra();
    }

    public void SetTemperatura(float valor)
    {
        temperatura = valor;
        ActualizarPizarra();
    }

    public void SetConcentracionAzucar(float valor)
    {
        concentracionAzucar = valor;
        ActualizarPizarra();
    }

    public void SetVaporActivo(bool activo)
    {
        vaporActivo = activo;
        ActualizarPizarra();
    }

    public void SetRefrigeracionActiva(bool activo)
    {
        refrigeracionActiva = activo;
        ActualizarPizarra();
    }

    public void SetBombaVacioActiva(bool activo)
    {
        bombaVacioActiva = activo;
        ActualizarPizarra();
    }

    public void SetFaseProceso(string fase)
    {
        faseProceso = fase;
        ActualizarPizarra();
    }

    public void SetVolumenConcentrado(float valor)
    {
        volumenConcentrado = valor;
        ActualizarPizarra();
    }

    public void SetVolumenEvaporado(float valor)
    {
        volumenEvaporado = valor;
        ActualizarPizarra();
    }
}