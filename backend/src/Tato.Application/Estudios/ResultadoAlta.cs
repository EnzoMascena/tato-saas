namespace Tato.Application.Estudios;

/// <summary>
/// Resultado de un alta o de un cambio por consola que puede fallar por las reglas de la cuenta, como una contraseña
/// corta o un email repetido, o porque lo que se busca no existe.
/// </summary>
public sealed record ResultadoAlta(bool Exito, IReadOnlyList<string> Errores)
{
    public static ResultadoAlta Exitoso() => new(true, []);

    public static ResultadoAlta Fallido(IEnumerable<string> errores) => new(false, errores.ToList());
}
