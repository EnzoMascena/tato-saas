namespace Tato.Application.Estudios;

/// <summary>
/// Puerto que indica qué usuario está operando, qué roles tiene (D-03) y si su cuenta es de un tatuador (D-79). Sale
/// de la sesión autenticada, nunca de un dato que mande el navegador. Sin sesión, el Id es null y lo demás da false.
/// <para>
/// Expone los roles como preguntas y no como el enum Rol del dominio de Estudios: así otros módulos deciden sus
/// permisos sin usar clases de Estudios (D-38).
/// </para>
/// </summary>
public interface IUsuarioActual
{
    Guid? UsuarioId { get; }

    bool EsDuenio { get; }

    bool EsAdministrativo { get; }

    /// <summary>
    /// Si la cuenta es de un tatuador, y no de un estudio. Es el Dueño de su espacio, así que EsDuenio también da true.
    /// </summary>
    bool EsTatuador { get; }
}
