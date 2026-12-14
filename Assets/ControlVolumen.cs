using UnityEngine;
using UnityEngine.UI;

public class ControlVolumen : MonoBehaviour
{
    public Slider sliderMusica;
    public Slider sliderSonido;
    public Slider sliderSFX1;

    public AudioSource musica;
    public AudioSource sonidoPelota;
    public AudioSource sonidoBotones;

    void Start()
    {
        float volumenMusica = PlayerPrefs.GetFloat("VolumenMusica", 1f);
        float volumenSonido = PlayerPrefs.GetFloat("VolumenSonido", 1f);
        float volumenBotones = PlayerPrefs.GetFloat("VolumenBotones", 1f);

        if (sliderMusica != null)
        {
            sliderMusica.value = volumenMusica;
            sliderMusica.onValueChanged.AddListener(CambiarMusica);
        }

        if (sliderSonido != null)
        {
            sliderSonido.value = volumenSonido;
            sliderSonido.onValueChanged.AddListener(CambiarSonido);
        }

        if (sliderSFX1 != null)
        {
            sliderSFX1.value = volumenBotones;
            sliderSFX1.onValueChanged.AddListener(CambiarSonidoBotones);
        }

        CambiarMusica(volumenMusica);
        CambiarSonido(volumenSonido);
        CambiarSonidoBotones(volumenBotones);
    }

    public void CambiarMusica(float volumen)
    {
        if (musica != null)
            musica.volume = volumen;

        PlayerPrefs.SetFloat("VolumenMusica", volumen);
    }

    public void CambiarSonido(float volumen)
    {
        if (sonidoPelota != null)
            sonidoPelota.volume = volumen;

        PlayerPrefs.SetFloat("VolumenSonido", volumen);
    }

    public void CambiarSonidoBotones(float volumen)
    {
        if (sonidoBotones != null)
            sonidoBotones.volume = volumen;

        PlayerPrefs.SetFloat("VolumenBotones", volumen);
    }

    public void ReproducirSonidoBoton()
    {
        if (sonidoBotones != null && sonidoBotones.clip != null)
        {
            sonidoBotones.PlayOneShot(sonidoBotones.clip);
        }
    }
}

