using Tato.Domain.Comun;

namespace Tato.Domain.Estudios;

/// <summary>
/// El link con el que un Dueño suma un tatuador a su estudio (D-78, RN-BLG-16). Sirve una sola vez y vence a los 7 días.
/// Del código del link se guarda solo su huella: con una copia de la base no se puede usar ninguno (D-81).
/// </summary>
public sealed class Invitacion : IPerteneceAEstudio
{
    /// <summary>
    /// Cuántos días sirve el link (RN-BLG-16).
    /// </summary>
    public const int DiasDeVigencia = 7;

    /// <summary>
    /// La huella es el SHA-256 del código, en hexadecimal.
    /// </summary>
    public const int LargoHuella = 64;

    private Invitacion(
        Guid id, Guid estudioId, Guid creadaPor, string huellaCodigo, DateTimeOffset creadaEn, DateTimeOffset venceEn)
    {
        Id = id;
        EstudioId = estudioId;
        CreadaPor = creadaPor;
        HuellaCodigo = huellaCodigo;
        CreadaEn = creadaEn;
        VenceEn = venceEn;
    }

    public Guid Id { get; }

    public Guid EstudioId { get; }

    /// <summary>
    /// El Dueño que la generó.
    /// </summary>
    public Guid CreadaPor { get; }

    public string HuellaCodigo { get; }

    public DateTimeOffset CreadaEn { get; }

    public DateTimeOffset VenceEn { get; }

    public DateTimeOffset? UsadaEn { get; private set; }

    /// <summary>
    /// El tatuador que la usó para sumarse.
    /// </summary>
    public Guid? UsadaPor { get; private set; }

    /// <summary>
    /// La genera un Dueño del estudio. El espacio de un tatuador no invita: es de una sola persona (D-79).
    /// </summary>
    public static Invitacion Crear(Estudio estudio, Guid creadaPor, string huellaCodigo, DateTimeOffset ahora)
    {
        ArgumentNullException.ThrowIfNull(estudio);
        ArgumentException.ThrowIfNullOrWhiteSpace(huellaCodigo);
        FechaUtc.Validar(ahora, nameof(ahora));

        if (creadaPor == Guid.Empty)
            throw new ArgumentException("Falta quién genera la invitación.", nameof(creadaPor));

        if (huellaCodigo.Length != LargoHuella)
            throw new ArgumentException($"La huella tiene {LargoHuella} caracteres.", nameof(huellaCodigo));

        if (estudio.Tipo != TipoEspacio.Estudio)
            throw new ReglaDeNegocioException("RN-BLG-16", "Solo un estudio puede invitar tatuadores.");

        return new Invitacion(Guid.NewGuid(), estudio.Id, creadaPor, huellaCodigo, ahora, ahora.AddDays(DiasDeVigencia));
    }

    /// <summary>
    /// La usa un tatuador para sumarse al estudio. Sirve una sola vez, y solo antes de vencer (RN-BLG-16).
    /// </summary>
    public void Usar(Guid usuarioId, DateTimeOffset ahora)
    {
        ExigirVigente(ahora);

        UsadaPor = usuarioId;
        UsadaEn = ahora;
    }

    /// <summary>
    /// Que todavía sirva: sin usar y sin vencer (RN-BLG-16). Para mostrarla antes de usarla.
    /// </summary>
    public void ExigirVigente(DateTimeOffset ahora)
    {
        FechaUtc.Validar(ahora, nameof(ahora));

        if (UsadaEn is not null)
            throw new ReglaDeNegocioException("RN-BLG-16", "Esta invitación ya se usó. Pedile al estudio otro link.");

        if (ahora >= VenceEn)
            throw new ReglaDeNegocioException("RN-BLG-16", "Esta invitación venció. Pedile al estudio otro link.");
    }
}
