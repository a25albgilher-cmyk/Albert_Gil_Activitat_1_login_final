using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class ControlResolucion : MonoBehaviour
{
    public TMP_Dropdown dropdownResolucion;
    public Toggle pantallaCompleta;

    List<Resolution> resolucionesUnicas = new List<Resolution>();

    void Start()
    {
        dropdownResolucion.ClearOptions();
        resolucionesUnicas.Clear();

        List<string> opciones = new List<string>();

        foreach (Resolution resolucion in Screen.resolutions)
        {
            string opcion = resolucion.width + " x " + resolucion.height;

            if (!opciones.Contains(opcion))
            {
                opciones.Add(opcion);
                resolucionesUnicas.Add(resolucion);
            }
        }

        dropdownResolucion.AddOptions(opciones);

        int ancho = PlayerPrefs.GetInt("Ancho", Screen.width);
        int alto = PlayerPrefs.GetInt("Alto", Screen.height);
        bool completa = PlayerPrefs.GetInt(
            "PantallaCompleta", Screen.fullScreen ? 1 : 0) == 1;

        int indice = 0;

        for (int i = 0; i < resolucionesUnicas.Count; i++)
        {
            if (resolucionesUnicas[i].width == ancho &&
                resolucionesUnicas[i].height == alto)
            {
                indice = i;
                break;
            }
        }

        dropdownResolucion.SetValueWithoutNotify(indice);
        dropdownResolucion.RefreshShownValue();
        pantallaCompleta.SetIsOnWithoutNotify(completa);

        RestaurarResolucion(ancho, alto, completa);

        dropdownResolucion.onValueChanged.AddListener(CambiarResolucion);
        pantallaCompleta.onValueChanged.AddListener(CambiarPantallaCompleta);
    }

    public void CambiarResolucion(int indice)
    {
        if (indice < 0 || indice >= resolucionesUnicas.Count)
            return;

        Resolution resolucion = resolucionesUnicas[indice];

        Screen.SetResolution(
            resolucion.width,
            resolucion.height,
            pantallaCompleta.isOn);
    }

    public void CambiarPantallaCompleta(bool completa)
    {
        Screen.fullScreen = completa;
    }

    public void RestaurarResolucion(int ancho, int alto, bool completa)
    {
        Screen.SetResolution(ancho, alto, completa);
    }
}
