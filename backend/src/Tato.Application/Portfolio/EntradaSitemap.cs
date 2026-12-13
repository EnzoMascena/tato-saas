namespace Tato.Application.Portfolio;

/// <summary>
/// Una dirección del sitio para el sitemap: una página o una publicación, con cuándo cambió por última vez.
/// </summary>
/// <param name="Ruta">Sin la barra del principio: «alkimya» o «alkimya/publicaciones/{id}».</param>
public sealed record EntradaSitemap(string Ruta, DateTimeOffset ActualizadaEn);
