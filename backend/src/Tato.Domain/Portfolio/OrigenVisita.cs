namespace Tato.Domain.Portfolio;

/// <summary>
/// Desde dónde llegó una visita (D-77). Lo que no se puede saber queda como Directo: WhatsApp, por ejemplo, abre los
/// links en el navegador común y casi nunca avisa.
/// </summary>
public enum OrigenVisita
{
    Directo = 1,
    Instagram = 2,
    WhatsApp = 3,
    Google = 4,
    OtraWeb = 5,
}
