using System.Text.RegularExpressions;

namespace Tato.Domain.Portfolio;

/// <summary>
/// Las marcas de formato de los textos largos, como en WhatsApp (D-72, RN-BLG-17): <c>*negrita*</c> y <c>_cursiva_</c>.
/// Se guardan tal cual, como texto común; el sitio las muestra con formato. Una marca cuenta si va pegada al texto, en
/// el borde de una palabra y en un mismo renglón: así «@juan_perez_tattoo» o «2*3*4» quedan como están. Se pueden
/// combinar: <c>*_las dos_*</c>. El sitio y el panel aplican la misma regla (packages/formato), con los mismos casos de prueba.
/// </summary>
public static partial class FormatoTexto
{
    /// <summary>
    /// El texto sin las marcas, para donde no hay formato, como la vista previa de un link.
    /// </summary>
    public static string SinMarcas(string texto) =>
        Marca().Replace(texto, m => SinMarcas(m.Groups["negrita"].Success
            ? m.Groups["negrita"].Value
            : m.Groups["cursiva"].Value));

    [GeneratedRegex(
        @"(?<![\p{L}\p{N}])(?:\*(?<negrita>[^\s*](?:[^*\n]*[^\s*])?)\*|_(?<cursiva>[^\s_](?:[^_\n]*[^\s_])?)_)(?![\p{L}\p{N}])")]
    private static partial Regex Marca();
}
