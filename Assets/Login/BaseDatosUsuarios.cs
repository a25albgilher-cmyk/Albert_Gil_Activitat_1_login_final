using System;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using Mono.Data.Sqlite;
using UnityEngine;

public static class BaseDatosUsuarios
{
    public static string Ruta => Path.Combine(Application.persistentDataPath, "usuarios.sqlite");

    private static IDbConnection Abrir()
    {
        Directory.CreateDirectory(Application.persistentDataPath);
        var conexion = new SqliteConnection("URI=file:" + Ruta);
        try { conexion.Open(); return conexion; }
        catch { conexion.Dispose(); throw; }
    }

    public static void Inicializar()
    {
        using (IDbConnection conexion = Abrir())
        using (IDbCommand cmd = conexion.CreateCommand())
        {
            cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Usuarios (
                UserID INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL UNIQUE,
                Password TEXT NOT NULL CHECK(length(Password) >= 8)
            )";
            cmd.ExecuteNonQuery();
        }
        Debug.Log("Base de datos de usuarios: " + Ruta);
    }

    private static void Parametro(IDbCommand cmd, string nombre, string valor)
    {
        IDbDataParameter p = cmd.CreateParameter();
        p.ParameterName = nombre;
        p.Value = valor;
        cmd.Parameters.Add(p);
    }

    public static string Registrar(string usuario, string contrasena)
    {
        if (string.IsNullOrWhiteSpace(usuario)) return "Escribe un nombre de usuario.";
        if (contrasena.Length < 8) return "La contraseña debe tener al menos 8 caracteres.";
        using (IDbConnection conexion = Abrir())
        using (IDbCommand cmd = conexion.CreateCommand())
        {
            cmd.CommandText = "INSERT OR IGNORE INTO Usuarios (Username, Password) VALUES (@usuario, @password)";
            Parametro(cmd, "@usuario", usuario);
            Parametro(cmd, "@password", CrearHash(contrasena));
            if (cmd.ExecuteNonQuery() == 0) return "Este usuario ya existe.";
        }
        return null;
    }

    public static string IniciarSesion(string usuario, string contrasena)
    {
        if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrEmpty(contrasena))
            return "Introduce el usuario y la contraseña.";
        using (IDbConnection conexion = Abrir())
        using (IDbCommand cmd = conexion.CreateCommand())
        {
            cmd.CommandText = "SELECT Password FROM Usuarios WHERE Username = @usuario";
            Parametro(cmd, "@usuario", usuario);
            using (IDataReader lector = cmd.ExecuteReader())
            {
                if (!lector.Read()) return "Usuario no encontrado.";
                if (!VerificarHash(contrasena, lector.GetString(0))) return "Contraseña incorrecta.";
            }
        }
        return null;
    }

    private const int Iteraciones = 600000;

    private static string CrearHash(string contrasena)
    {
        byte[] salt = new byte[16];
        using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
        using (var pbkdf = new Rfc2898DeriveBytes(contrasena, salt, Iteraciones, HashAlgorithmName.SHA256))
            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(pbkdf.GetBytes(32));
    }

    private static bool VerificarHash(string contrasena, string guardado)
    {
        string[] partes = guardado.Split(':');
        if (partes.Length != 2) return false;
        try
        {
            byte[] salt = Convert.FromBase64String(partes[0]);
            byte[] esperado = Convert.FromBase64String(partes[1]);
            if (salt.Length != 16 || esperado.Length != 32) return false;
            using (var pbkdf = new Rfc2898DeriveBytes(contrasena, salt, Iteraciones, HashAlgorithmName.SHA256))
            {
                byte[] obtenido = pbkdf.GetBytes(32);
                int diferencia = 0;
                for (int i = 0; i < esperado.Length; i++) diferencia |= esperado[i] ^ obtenido[i];
                return diferencia == 0;
            }
        }
        catch (FormatException) { return false; }
    }
}
