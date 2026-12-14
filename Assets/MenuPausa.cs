using UnityEngine;
using System.Collections;

public class MenuPausa : MonoBehaviour
{
    public GameObject panelPausa;
    public CanvasGroup canvasGroup;
    public AplicarAjustes ajustes;

    bool pausado = false;
    Coroutine animacion;

    void Start()
    {
        panelPausa.SetActive(false);
        canvasGroup.alpha = 0;
        Time.timeScale = 1;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pausado)
            {
                Reanudar();
            }
            else
            {
                Pausar();
            }
        }
    }

    public void Pausar()
    {
        pausado = true;
        Time.timeScale = 0;

        panelPausa.SetActive(true);
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;

        if (animacion != null)
            StopCoroutine(animacion);

        animacion = StartCoroutine(Fade(0, 1));
    }

    public void Reanudar()
    {
        if (ajustes != null)
        {
            ajustes.Cancelar();
        }

        pausado = false;
        Time.timeScale = 1;

        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        if (animacion != null)
        {
            StopCoroutine(animacion);
        }

        animacion = StartCoroutine(Fade(1, 0));
    }
    IEnumerator Fade(float inicio, float final)
    {
        float tiempo = 0;
        float duracion = 0.25f;

        while (tiempo < duracion)
        {
            tiempo += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(
                inicio, final, tiempo / duracion);

            yield return null;
        }

        canvasGroup.alpha = final;

        if (!pausado)
            panelPausa.SetActive(false);
    }
}
