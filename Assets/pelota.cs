using UnityEngine;
using TMPro;

public class pelot : MonoBehaviour
{
    public float velocidad = 7f;
    public int rebotes = 0;

    public TMP_Text textoRebotes;

    private Rigidbody rb;
    private AudioSource sonidoRebote;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        sonidoRebote = GetComponent<AudioSource>();

        rb.linearVelocity = new Vector3(0, velocidad, 0);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Plane")
        {
            rebotes++;

            if (sonidoRebote != null)
            {
                sonidoRebote.Play();
            }

            rb.linearVelocity = new Vector3(0, velocidad, 0);
        }
    }

    void Update()
    {
        if (textoRebotes != null)
        {
            textoRebotes.text = "Rebotes: " + rebotes;
        }
    }
}