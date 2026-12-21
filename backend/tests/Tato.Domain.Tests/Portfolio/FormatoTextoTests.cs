namespace Tato.Domain.Tests.Portfolio;

using Tato.Domain.Portfolio;
using Xunit;

/// <summary>
/// La regla de las marcas (D-72, RN-BLG-17). Son los mismos casos que prueba el sitio en TextoConFormato.test.tsx.
/// </summary>
public class FormatoTextoTests
{
    [Theory]
    [InlineData("Un *tatuaje* fino", "Un tatuaje fino")]
    [InlineData("Un tatuaje _fino_", "Un tatuaje fino")]
    [InlineData("*Turnos abiertos:* lunes a viernes", "Turnos abiertos: lunes a viernes")]
    [InlineData("*_las dos_*", "las dos")]
    [InlineData("_*las dos*_", "las dos")]
    [InlineData("¡*Hola*! (_chau_).", "¡Hola! (chau).")]
    [InlineData("*a*", "a")]
    [InlineData("🔥 *nuevo* 🔥", "🔥 nuevo 🔥")]
    public void SinMarcas_SacaLasMarcasYDejaElTexto(string texto, string esperado)
    {
        Assert.Equal(esperado, FormatoTexto.SinMarcas(texto));
    }

    [Theory]
    [InlineData("@juan_perez_tattoo")]
    [InlineData("2*3*4")]
    [InlineData("* separado *")]
    [InlineData("_ separado _")]
    [InlineData("*sin cerrar")]
    [InlineData("**")]
    [InlineData("*un renglón\notro renglón*")]
    [InlineData("Texto común, sin marcas.")]
    public void SinMarcas_SinUnaMarcaValida_DejaElTextoIgual(string texto)
    {
        Assert.Equal(texto, FormatoTexto.SinMarcas(texto));
    }
}
