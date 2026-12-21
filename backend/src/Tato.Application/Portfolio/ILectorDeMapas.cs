using Tato.Domain.Portfolio;

namespace Tato.Application.Portfolio;

/// <summary>
/// Lee el lugar de un link de Google Maps (D-73). A los cortos, los de «Compartir», los sigue hasta el largo
/// preguntándole a Google: lo implementa Infrastructure.
/// </summary>
public interface ILectorDeMapas
{
    /// <summary>
    /// El lugar del link, o null si no es de Google Maps, no señala un lugar o Google no respondió a tiempo.
    /// </summary>
    Task<UbicacionEnMapa?> LeerAsync(string link, CancellationToken cancellationToken);
}
