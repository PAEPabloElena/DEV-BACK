using API_Back_END.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace API_Back_END.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<UsuarioEntity> Usuarios => Set<UsuarioEntity>();
    public DbSet<RolEntity> Roles => Set<RolEntity>();
    public DbSet<PermisoEntity> Permisos => Set<PermisoEntity>();
    public DbSet<UsuarioRolEntity> UsuariosRoles => Set<UsuarioRolEntity>();
    public DbSet<RolPermisoEntity> RolesPermisos => Set<RolPermisoEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UsuarioEntity>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasKey(usuario => usuario.Id);
            entity.Property(usuario => usuario.Email).HasMaxLength(320).IsRequired();
            entity.HasIndex(usuario => usuario.Email).IsUnique();
            entity.Property(usuario => usuario.Nombre).HasMaxLength(150).IsRequired();
            entity.Property(usuario => usuario.Estado).HasMaxLength(30).IsRequired();
            entity.Property(usuario => usuario.PasswordHash).HasMaxLength(500).IsRequired();
        });

        modelBuilder.Entity<RolEntity>(entity =>
        {
            entity.ToTable("Roles");
            entity.HasKey(rol => rol.Id);
            entity.Property(rol => rol.Nombre).HasMaxLength(80).IsRequired();
            entity.HasIndex(rol => rol.Nombre).IsUnique();
        });

        modelBuilder.Entity<PermisoEntity>(entity =>
        {
            entity.ToTable("Permisos");
            entity.HasKey(permiso => permiso.Id);
            entity.Property(permiso => permiso.Codigo).HasMaxLength(100).IsRequired();
            entity.HasIndex(permiso => permiso.Codigo).IsUnique();
        });

        modelBuilder.Entity<UsuarioRolEntity>(entity =>
        {
            entity.ToTable("UsuariosRoles");
            entity.HasKey(relacion => new { relacion.UsuarioId, relacion.RolId });
            entity.HasOne(relacion => relacion.Usuario).WithMany(usuario => usuario.Roles)
                .HasForeignKey(relacion => relacion.UsuarioId);
            entity.HasOne(relacion => relacion.Rol).WithMany(rol => rol.Usuarios)
                .HasForeignKey(relacion => relacion.RolId);
        });

        modelBuilder.Entity<RolPermisoEntity>(entity =>
        {
            entity.ToTable("RolesPermisos");
            entity.HasKey(relacion => new { relacion.RolId, relacion.PermisoId });
            entity.HasOne(relacion => relacion.Rol).WithMany(rol => rol.Permisos)
                .HasForeignKey(relacion => relacion.RolId);
            entity.HasOne(relacion => relacion.Permiso).WithMany(permiso => permiso.Roles)
                .HasForeignKey(relacion => relacion.PermisoId);
        });
    }
}
