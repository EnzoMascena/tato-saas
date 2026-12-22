using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tato.Domain.Estudios;

namespace Tato.Infrastructure.Estudios;

/// <summary>
/// Mapeo de <see cref="Invitacion"/> a la tabla Invitaciones (D-78, R-17).
/// </summary>
internal sealed class InvitacionConfiguration : IEntityTypeConfiguration<Invitacion>
{
    public void Configure(EntityTypeBuilder<Invitacion> builder)
    {
        builder.ToTable("Invitaciones");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).ValueGeneratedNever();

        // Al abrir el link se busca por la huella del código: única, porque cada código es de una sola invitación.
        builder.Property(i => i.HuellaCodigo)
            .HasMaxLength(Invitacion.LargoHuella)
            .IsFixedLength()
            .IsUnicode(false)
            .IsRequired();
        builder.HasIndex(i => i.HuellaCodigo).IsUnique();

        builder.Property(i => i.CreadaEn).IsRequired();
        builder.Property(i => i.VenceEn).IsRequired();

        // Sirve una sola vez (RN-BLG-16): si dos la usan a la vez, el segundo UPDATE no la encuentra sin usar y falla.
        builder.Property(i => i.UsadaEn).IsConcurrencyToken();

        // Sin cascada: los registros no se borran (RN-VIS-06).
        builder.HasOne<Estudio>()
            .WithMany()
            .HasForeignKey(i => i.EstudioId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(i => i.CreadaPor)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(i => i.UsadaPor)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
