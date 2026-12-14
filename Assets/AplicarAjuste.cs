
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AplicarAjustes : MonoBehaviour
{
    public ControlVolumen controlVolumen;
    public ControlResolucion controlResolucion;
    public TMP_Dropdown dropdownResolucion;
    public Toggle pantallaCompleta;

    public void Aplicar()
    {
        {
            Debug.Log("Botón Aplicar pulsado");


            
            PlayerPrefs.SetFloat(
                "VolumenMusica",
                controlVolumen.sliderMusica.value);

            PlayerPrefs.SetFloat(
                "VolumenSonido",
                controlVolumen.sliderSonido.value);

            
            string opcion = dropdownResolucion.options[
                dropdownResolucion.value].text;

            string[] partes = opcion.Split('x');

            int ancho = int.Parse(partes[0].Trim());
            int alto = int.Parse(partes[1].Trim());

            PlayerPrefs.SetInt("Ancho", ancho);
            PlayerPrefs.SetInt("Alto", alto);

            
            bool completa = pantallaCompleta.isOn;

            PlayerPrefs.SetInt(
                "PantallaCompleta", completa ? 1 : 0);

            PlayerPrefs.Save();

            Debug.Log("Ajustes guardados");
        }
    }

    public void Cancelar()
    {
        
        float volumenMusica =
            PlayerPrefs.GetFloat("VolumenMusica", 1f);

        float volumenSonido =
            PlayerPrefs.GetFloat("VolumenSonido", 1f);

        controlVolumen.sliderMusica.SetValueWithoutNotify(
            volumenMusica);

        controlVolumen.sliderSonido.SetValueWithoutNotify(
            volumenSonido);

        controlVolumen.CambiarMusica(volumenMusica);
        controlVolumen.CambiarSonido(volumenSonido);

        
        int ancho = PlayerPrefs.GetInt("Ancho", Screen.width);
        int alto = PlayerPrefs.GetInt("Alto", Screen.height);

        bool completa = PlayerPrefs.GetInt(
            "PantallaCompleta", Screen.fullScreen ? 1 : 0) == 1;

        for (int i = 0; i < dropdownResolucion.options.Count; i++)
        {
            string opcion = dropdownResolucion.options[i].text;
            string[] partes = opcion.Split('x');

            if (int.Parse(partes[0].Trim()) == ancho &&
                int.Parse(partes[1].Trim()) == alto)
            {
                dropdownResolucion.SetValueWithoutNotify(i);
                dropdownResolucion.RefreshShownValue();
                break;
            }
        }

        
        pantallaCompleta.SetIsOnWithoutNotify(completa);

        controlResolucion.RestaurarResolucion(
            ancho, alto, completa);
    }
}
