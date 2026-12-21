using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tato.Domain.Portfolio;

namespace Tato.Infrastructure.Portfolio;

/// <summary>
/// La tabla de visitas (D-77, R-18): crece con cada una y se vacía de las viejas todos los días.
/// </summary>
internal sealed class VisitaConfiguration : IEntityTypeConfiguration<Visita>
{
    public void Configure(EntityTypeBuilder<Visita> builder)
    {
        builder.ToTable("Visitas");

        builder.HasKey(v => v.Id);
        builder.Property(v => v.EstudioId);
        builder.Property(v => v.PaginaId);
        builder.Property(v => v.PublicacionId);

        // Al segundo alcanza, y ocupa menos.
        builder.Property(v => v.FechaHora).HasPrecision(0);
        builder.Property(v => v.Pais).HasMaxLength(2).IsUnicode(false).IsFixedLength();
        builder.Property(v => v.Origen).IsRequired();

        // Las páginas no se borran. Con la publicación, en cambio, se van sus visitas (D-65).
        builder.HasOne<PaginaPublica>().WithMany().HasForeignKey(v => v.PaginaId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Publicacion>().WithMany().HasForeignKey(v => v.PublicacionId).OnDelete(DeleteBehavior.Cascade);
    }
}

/// <summary>
/// El total de visitas de cada publicación, una fila por cada una (D-77).
/// </summary>
internal sealed class ContadorVisitasConfiguration : IEntityTypeConfiguration<ContadorVisitas>
{
    public void Configure(EntityTypeBuilder<ContadorVisitas> builder)
    {
        builder.ToTable("ContadoresVisitas");

        builder.HasKey(c => c.PublicacionId);
        builder.Property(c => c.PublicacionId).ValueGeneratedNever();
        builder.Property(c => c.EstudioId);
        builder.Property(c => c.Cantidad);

        builder.HasOne<Publicacion>()
            .WithOne()
            .HasForeignKey<ContadorVisitas>(c => c.PublicacionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
