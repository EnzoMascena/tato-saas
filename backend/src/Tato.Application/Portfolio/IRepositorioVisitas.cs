using Tato.Domain.Portfolio;

namespace Tato.Application.Portfolio;

/// <summary>
/// Puerto para guardar las visitas del sitio (D-77). Lo implementa Infrastructure.
/// </summary>
public interface IRepositorioVisitas
{
    /// <summary>
    /// Guarda la visita y, si es a una publicación, le suma uno a su contador: las dos cosas o ninguna.
    /// </summary>
    Task RegistrarAsync(Visita visita, CancellationToken cancellationToken);

    /// <summary>
    /// Borra las visitas anteriores a esa fecha, de todos los estudios. Los contadores quedan igual.
    /// </summary>
    Task<int> BorrarAnterioresAsync(DateTimeOffset limite, CancellationToken cancellationToken);
}
