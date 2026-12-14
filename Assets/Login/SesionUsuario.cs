using UnityEngine;
using UnityEngine.SceneManagement;

public static class SesionUsuario
{
    public static string Usuario { get; private set; }
    public static bool Activa => !string.IsNullOrEmpty(Usuario);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reiniciar() { Usuario = null; }

    public static void Entrar(string usuario)
    {
        Usuario = usuario;
        Time.timeScale = 1;
        SceneManager.LoadScene("SampleScene");
    }

    public static void Salir()
    {
        Usuario = null;
        Time.timeScale = 1;
        SceneManager.LoadScene("Login");
    }
}
