using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tato.Domain.Portfolio;

namespace Tato.Infrastructure.Portfolio;

/// <summary>
/// Mapeo de <see cref="Credito"/> a la tabla Creditos (R-17). La relación con la publicación la define
/// PublicacionConfiguration.
/// </summary>
internal sealed class CreditoConfiguration : IEntityTypeConfiguration<Credito>
{
    public void Configure(EntityTypeBuilder<Credito> builder)
    {
        builder.ToTable("Creditos");

        // Un tatuador, una sola vez en cada trabajo.
        builder.HasKey(c => new { c.PublicacionId, c.UsuarioId });

        // Sin clave foránea a Usuarios, como el estilo o quién creó la publicación: es de otro módulo (D-38).
        builder.Property(c => c.EstudioId).IsRequired();
    }
}
