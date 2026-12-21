using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tato.Domain.Estudios;

namespace Tato.Infrastructure.Estudios;

/// <summary>
/// Mapeo de <see cref="Usuario"/> a la tabla Usuarios.
/// </summary>
internal sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).ValueGeneratedNever();

        builder.Property(u => u.Email)
            .HasMaxLength(Usuario.MaxEmail)
            .IsRequired();

        builder.Property(u => u.Nombre)
            .HasMaxLength(Usuario.MaxNombre)
            .IsRequired();

        // D-69: un usuario suspendido no puede iniciar sesión.
        builder.Property(u => u.Suspendido).IsRequired();

        // Único en toda la plataforma, no por estudio: el login es email + contraseña, sin elegir estudio.
        builder.HasIndex(u => u.Email).IsUnique();
    }
}
