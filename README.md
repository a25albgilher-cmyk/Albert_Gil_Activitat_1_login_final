# Actividad 1 — Login con SQLite

Proyecto `algo` original (Unity 6000.3.4f1), ampliado con registro, login y cierre de sesión. Se ha conservado la escena SampleScene y sus scripts originales; solo se añadió un objeto CerrarSesion a dicha escena. La actividad pide un proyecto nuevo: esta entrega reutiliza el original, como se solicitó, así que confirma con el profesor que lo acepta.

## Instalación (Windows x64)

1. Descomprime el ZIP en una carpeta nueva. No sobrescribas tu proyecto original.
2. Antes de abrir Unity, coloca en `Assets/Plugins/` los tres archivos de las diapositivas:
   - `Mono.Data.Sqlite.dll`: búscalo en `C:\Program Files\Unity\Hub\Editor\6000.3.4f1\Editor\Data\MonoBleedingEdge\lib\mono\unityjit-win32\`. Si no aparece ahí, busca por nombre dentro de `MonoBleedingEdge\lib\mono`.
   - `sqlite3.dll` y `sqlite3.def`: descarga el ZIP DLL Windows x64 de https://sqlite.org/download.html (Precompiled Binaries for Windows) y extráelos.
3. En Unity Hub, añade la carpeta descomprimida que contiene Assets, Packages y ProjectSettings. Abre con Unity 6000.3.4f1. Espera la importación. Si `sqlite3.dll` no carga, selecciónala en el Inspector de Plugins, comprueba que Editor Windows y Standalone Windows x86_64 están habilitados, y pulsa Apply.
4. Abre `Assets/Scenes/Login.unity` y pulsa Play. El formulario se crea por código al iniciar la escena; no hay que arrastrar referencias al Inspector. Para probar el juego directamente se necesita iniciar sesión antes.
5. En File > Build Profiles > Scene List comprueba `Login` primero y `SampleScene` segundo. Ya se han configurado ambas en EditorBuildSettings.asset. Si usas un perfil con lista propia, corrígela también.
6. Usa Windows x64 con Mono para la build. Las DLL no se incluyen en este ZIP. No se ha compilado ni probado el proyecto en el editor, porque no está instalado en el entorno donde se preparó.

## Cómo funciona

- `BaseDatosUsuarios.cs`: crea `Usuarios` con `UserID INTEGER PRIMARY KEY AUTOINCREMENT`, `Username TEXT NOT NULL UNIQUE` y `Password TEXT NOT NULL CHECK(length(Password) >= 8)`. Valida la longitud real antes de guardar. Usa `IDbConnection`, `IDbCommand`, `IDataReader`, consultas parametrizadas y `using` para cerrar recursos. Password almacena un hash PBKDF2-SHA256 con salt aleatorio, no texto plano. La longitud mínima se interpreta como ocho caracteres, no necesariamente ocho números.
- `InterfazLogin.cs`: formulario, dos botones, mensajes emergentes. Crea UI uGUI en tiempo de ejecución.
- `SesionUsuario.cs`: conserva el usuario solo en memoria; carga SampleScene y vuelve a Login al salir.
- `CerrarSesion.cs`: añade el botón de salida en la esquina superior derecha del juego y evita acceder sin sesión.
- La base de datos se crea automáticamente en `Application.persistentDataPath/usuarios.sqlite` (la ruta exacta se imprime en la consola). Este directorio es escribible también en una build. Puedes inspeccionarla con DB Browser for SQLite: https://sqlitebrowser.org/dl/.
- Login local académico, no autenticación segura para un juego online; una base local puede ser manipulada. Las cuentas no separan los rebotes ni los ajustes originales, que no eran parte de esta actividad.

## Pruebas que debes realizar en Unity y en la build

| Acción | Resultado esperado |
| --- | --- |
| Registrar alumno con 123 | Popup de mínimo 8 caracteres |
| Registrar alumno con prueba123 | Usuario registrado |
| Registrar alumno otra vez | Usuario existente |
| Login con usuario inexistente | Usuario no encontrado |
| Login alumno con incorrecta | Contraseña incorrecta |
| Login alumno con prueba123 | SampleScene y botón Cerrar sesión |
| Cerrar sesión, incluso con pausa activa | Regreso a Login y tiempo restablecido |
| Cerrar la aplicación y abrirla de nuevo | Cuenta sigue en SQLite; sesión no activa |
| Probar guardar/cargar rebotes, pausa, audio y resolución | Comportamiento original |

## GitHub y entrega

Crea un repositorio nuevo y sube Assets (incluidas las DLL necesarias, respetando sus licencias), Packages, ProjectSettings, README y .gitignore. No subas Library, Temp ni datos personales de SQLite. Genera la build desde File > Build Profiles > Windows > Build. Comprime toda la carpeta de la build, no solo el .exe. En GitHub > Releases > Draft a new release, crea v1.0, adjunta el ZIP de la build y publica. No se ha creado ni publicado el repositorio ni generado la build.
