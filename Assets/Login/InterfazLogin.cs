using UnityEngine;
using UnityEngine.UI;
using System;

public class InterfazLogin : MonoBehaviour
{
    [SerializeField] private InputField usuario, contrasena;
    [SerializeField] private GameObject popup;
    [SerializeField] private Text mensaje;
    [SerializeField] private Button botonEntrar, botonRegistrar, botonAceptar;
    private bool preparada;

    void Start()
    {
        if (!usuario || !contrasena || !popup || !mensaje || !botonEntrar || !botonRegistrar || !botonAceptar)
        {
            Debug.LogError("Faltan referencias de la interfaz Login.");
            return;
        }
        popup.SetActive(false);
        try { BaseDatosUsuarios.Inicializar(); preparada = true; }
        catch (Exception e) { ErrorBD(e); }
    }



    public void Registrar()
    {
        try
        {
            if (!preparada) { BaseDatosUsuarios.Inicializar(); preparada = true; }
            string error = BaseDatosUsuarios.Registrar(usuario.text.Trim(), contrasena.text);
            Mostrar(error ?? "Usuario registrado correctamente. Ya puedes iniciar sesión.");
        }
        catch (Exception e) { ErrorBD(e); }
    }

    public void Entrar()
    {
        try
        {
            if (!preparada) { BaseDatosUsuarios.Inicializar(); preparada = true; }
            string nombre = usuario.text.Trim();
            string error = BaseDatosUsuarios.IniciarSesion(nombre, contrasena.text);
            if (error != null) Mostrar(error);
            else SesionUsuario.Entrar(nombre);
        }
        catch (Exception e) { ErrorBD(e); }
    }

    private void Mostrar(string texto)
    {
        mensaje.text = texto;
        usuario.interactable = contrasena.interactable = false;
        botonEntrar.interactable = botonRegistrar.interactable = false;
        popup.SetActive(true);
        botonAceptar.Select();
    }

    public void Ocultar()
    {
        popup.SetActive(false);
        usuario.interactable = contrasena.interactable = true;
        botonEntrar.interactable = botonRegistrar.interactable = true;
        usuario.Select();
    }
    private void ErrorBD(Exception e)
    {
        Debug.LogException(e);
        Mostrar("No se pudo completar la operación. Revisa SQLite y la consola de Unity.");
    }

}
