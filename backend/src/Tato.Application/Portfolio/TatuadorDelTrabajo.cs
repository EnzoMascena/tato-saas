namespace Tato.Application.Portfolio;

/// <summary>
/// Uno de los tatuadores que hicieron un trabajo (RN-BLG-15), con el nombre de su cuenta. Puede haber dejado el estudio.
/// </summary>
public sealed record TatuadorDelTrabajo(Guid UsuarioId, string Nombre);
