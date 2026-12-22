using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace Tato.Application.Estudios;

/// <summary>
/// El código que va en el link de una invitación (D-81): 32 bytes al azar, imposible de adivinar. En la base se guarda
/// solo su huella, así que con una copia de la base no se puede usar ningún link.
/// </summary>
internal static class CodigoInvitacion
{
    public static string Nuevo() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));

    public static string Huella(string codigo) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(codigo)));
}
