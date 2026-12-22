using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tato.Domain.Estudios;

namespace Tato.Infrastructure.Estudios;

/// <summary>
/// Mapeo de <see cref="Integrante"/> a la tabla Integrantes (D-78).
/// </summary>
internal sealed class IntegranteConfiguration : IEntityTypeConfiguration<Integrante>
{
    public void Configure(EntityTypeBuilder<Integrante> builder)
    {
        builder.ToTable("Integrantes");

        // Una sola vez en cada estudio.
        builder.HasKey(i => new { i.EstudioId, i.UsuarioId });

        // Rol es [Flags]: se guarda como int (Dueño + Tatuador = 3).
        // Las combinaciones válidas las controla el dominio (doc 04).
        builder.Property(i => i.Roles).IsRequired();
        builder.Property(i => i.SeSumoEn).IsRequired();

        // Sin cascada: los registros no se borran (RN-VIS-06).
        builder.HasOne<Estudio>()
            .WithMany()
            .HasForeignKey(i => i.EstudioId)
            .OnDelete(DeleteBehavior.Restrict);

        // El índice que EF crea sobre UsuarioId es el que usa el inicio de sesión.
        builder.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(i => i.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
