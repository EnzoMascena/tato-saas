namespace Tato.Domain.Estudios;

/// <summary>
/// Una persona con cuenta en la plataforma. En qué estudio está, y con qué roles, lo dice <see cref="Integrante"/>
/// (D-78).
/// </summary>
public sealed class Usuario
{
    public const int MaxEmail = 256;
    public const int MaxNombre = 100;

    private Usuario(Guid id, string email, string nombre)
    {
        Id = id;
        Email = email;
        Nombre = nombre;
    }

    /// <summary>
    /// Identificador único del usuario (UUID). Lo genera el dominio al crearlo.
    /// </summary>
    public Guid Id { get; }

    /// <summary>
    /// Email del usuario. Lo usa para iniciar sesión.
    /// </summary>
    public string Email { get; private set; }

    /// <summary>
    /// Nombre del usuario.
    /// </summary>
    public string Nombre { get; private set; }

    /// <summary>
    /// Si está suspendido, no puede iniciar sesión; sus páginas siguen visibles en el sitio (D-69).
    /// </summary>
    public bool Suspendido { get; private set; }

    public static Usuario Crear(string email, string nombre) =>
        new(Guid.NewGuid(), ValidarEmail(email), ValidarNombre(nombre));

    /// <summary>
    /// Cambia el email, que es también con el que inicia sesión (D-76).
    /// </summary>
    public void CambiarEmail(string email) => Email = ValidarEmail(email);

    public void CambiarNombre(string nombre) => Nombre = ValidarNombre(nombre);

    /// <summary>
    /// Lo deja sin poder iniciar sesión, por ejemplo si no pagó el mantenimiento (D-69).
    /// </summary>
    public void Suspender() => Suspendido = true;

    public void Reactivar() => Suspendido = false;

    private static string ValidarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("El email no puede estar vacío.", nameof(email));

        var emailLimpio = email.Trim();

        if (emailLimpio.Length > MaxEmail)
            throw new ArgumentException($"El email no puede exceder {MaxEmail} caracteres.", nameof(email));

        return emailLimpio;
    }

    private static string ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre no puede estar vacío.", nameof(nombre));

        var nombreLimpio = nombre.Trim();

        if (nombreLimpio.Length > MaxNombre)
            throw new ArgumentException($"El nombre no puede exceder {MaxNombre} caracteres.", nameof(nombre));

        return nombreLimpio;
    }
}
