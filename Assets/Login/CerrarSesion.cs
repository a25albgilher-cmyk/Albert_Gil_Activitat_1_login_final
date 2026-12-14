using UnityEngine;
using UnityEngine.UI;

public class CerrarSesion : MonoBehaviour
{
    [SerializeField] private Text textoUsuario;
    void Start()
    {
        if (!SesionUsuario.Activa) { SesionUsuario.Salir(); return; }
        if (textoUsuario != null) textoUsuario.text = "Usuario: " + SesionUsuario.Usuario;
    }
    public void Salir() { SesionUsuario.Salir(); }
}
