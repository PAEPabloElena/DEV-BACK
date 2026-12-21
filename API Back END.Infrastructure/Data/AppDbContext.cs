using API_Back_END.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API_Back_END.Infrastructure.Data;

public class AppDbContext(
    DbContextOptions<AppDbContext> options,
    IUsuarioActual? usuarioActual = null) : DbContext(options)
{
    private readonly IUsuarioActual? _usuarioActual = usuarioActual;

    public DbSet<UsuarioEntity> Usuarios => Set<UsuarioEntity>();
    public DbSet<RolEntity> Roles => Set<RolEntity>();
    public DbSet<PermisoEntity> Permisos => Set<PermisoEntity>();
    public DbSet<UsuarioRolEntity> UsuariosRoles => Set<UsuarioRolEntity>();
    public DbSet<RolPermisoEntity> RolesPermisos => Set<RolPermisoEntity>();
    public DbSet<MenuEntity> Menus => Set<MenuEntity>();
    public DbSet<SubmenuEntity> MenusSub => Set<SubmenuEntity>();
    public DbSet<DiscoEntity> Discos => Set<DiscoEntity>();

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
            ConfigureControlEdicion(entity);
        });

        modelBuilder.Entity<RolEntity>(entity =>
        {
            entity.ToTable("Roles");
            entity.HasKey(rol => rol.Id);
            entity.Property(rol => rol.Nombre).HasMaxLength(80).IsRequired();
            entity.HasIndex(rol => rol.Nombre).IsUnique();
            ConfigureControlEdicion(entity);
        });

        modelBuilder.Entity<PermisoEntity>(entity =>
        {
            entity.ToTable("Permisos");
            entity.HasKey(permiso => permiso.Id);
            entity.Property(permiso => permiso.Codigo).HasMaxLength(100).IsRequired();
            entity.HasIndex(permiso => permiso.Codigo).IsUnique();
            ConfigureControlEdicion(entity);
        });

        modelBuilder.Entity<UsuarioRolEntity>(entity =>
        {
            entity.ToTable("UsuariosRoles");
            entity.HasKey(relacion => new { relacion.UsuarioId, relacion.RolId });
            entity.HasOne(relacion => relacion.Usuario).WithMany(usuario => usuario.Roles)
                .HasForeignKey(relacion => relacion.UsuarioId);
            entity.HasOne(relacion => relacion.Rol).WithMany(rol => rol.Usuarios)
                .HasForeignKey(relacion => relacion.RolId);
            ConfigureControlEdicion(entity);
        });

        modelBuilder.Entity<RolPermisoEntity>(entity =>
        {
            entity.ToTable("RolesPermisos");
            entity.HasKey(relacion => new { relacion.RolId, relacion.PermisoId });
            entity.HasOne(relacion => relacion.Rol).WithMany(rol => rol.Permisos)
                .HasForeignKey(relacion => relacion.RolId);
            entity.HasOne(relacion => relacion.Permiso).WithMany(permiso => permiso.Roles)
                .HasForeignKey(relacion => relacion.PermisoId);
            ConfigureControlEdicion(entity);
        });

        modelBuilder.Entity<MenuEntity>(entity =>
        {
            entity.ToTable("Menus");
            entity.HasKey(menu => menu.Id);
            entity.Property(menu => menu.Id).HasMaxLength(80).IsRequired();
            entity.Property(menu => menu.Nombre).HasMaxLength(150).IsRequired();
            entity.Property(menu => menu.Ruta).HasMaxLength(300).IsRequired();
            entity.Property(menu => menu.Orden).IsRequired();
            ConfigureControlEdicion(entity);
        });

        modelBuilder.Entity<SubmenuEntity>(entity =>
        {
            entity.ToTable("MenusSub");
            entity.HasKey(submenu => new { submenu.MenuId, submenu.Id });
            entity.Property(submenu => submenu.MenuId).HasMaxLength(80).IsRequired();
            entity.Property(submenu => submenu.Id).HasMaxLength(80).IsRequired();
            entity.Property(submenu => submenu.Nombre).HasMaxLength(150).IsRequired();
            entity.Property(submenu => submenu.Ruta).HasMaxLength(300).IsRequired();
            entity.Property(submenu => submenu.Pantalla).HasMaxLength(100).IsRequired();
            entity.Property(submenu => submenu.Orden).IsRequired();
            entity.HasOne(submenu => submenu.Menu).WithMany(menu => menu.Submenus)
                .HasForeignKey(submenu => submenu.MenuId);
            ConfigureControlEdicion(entity);
        });

        modelBuilder.Entity<DiscoEntity>(entity =>
        {
            entity.ToTable("Discos");
            entity.HasKey(disco => disco.Id);
            entity.Property(disco => disco.Nombre).HasMaxLength(150).IsRequired();
            entity.Property(disco => disco.Tipo).HasMaxLength(60).IsRequired();
            entity.Property(disco => disco.Marca).HasMaxLength(100);
            entity.Property(disco => disco.Modelo).HasMaxLength(100);
            entity.Property(disco => disco.NumeroSerie).HasMaxLength(100);
            entity.HasIndex(disco => disco.UsuarioId);
            entity.HasOne(disco => disco.Usuario).WithMany(usuario => usuario.Discos)
                .HasForeignKey(disco => disco.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
            ConfigureControlEdicion(entity);
        });
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        AplicarControlEdicion();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        AplicarControlEdicion();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void AplicarControlEdicion()
    {
        var ahora = DateTime.UtcNow;
        var usuario = string.IsNullOrWhiteSpace(_usuarioActual?.Nombre) ? "sistema" : _usuarioActual.Nombre;

        foreach (var entry in ChangeTracker.Entries<ControlEdicionEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.FechaInsercion = ahora;
                entry.Entity.UsuarioCreacion = usuario;
                entry.Entity.FechaModificacion = ahora;
                entry.Entity.UsuarioModificacion = usuario;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(entidad => entidad.FechaInsercion).IsModified = false;
                entry.Property(entidad => entidad.UsuarioCreacion).IsModified = false;
                entry.Property(entidad => entidad.FechaModificacion).CurrentValue = ahora;
                entry.Property(entidad => entidad.FechaModificacion).IsModified = true;
                entry.Property(entidad => entidad.UsuarioModificacion).CurrentValue = usuario;
                entry.Property(entidad => entidad.UsuarioModificacion).IsModified = true;
            }
        }
    }

    private static void ConfigureControlEdicion<TEntity>(EntityTypeBuilder<TEntity> entity)
        where TEntity : ControlEdicionEntity
    {
        entity.Property(auditado => auditado.FechaInsercion)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();
        entity.Property(auditado => auditado.FechaModificacion)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();
        entity.Property(auditado => auditado.UsuarioCreacion)
            .HasMaxLength(256)
            .HasDefaultValueSql("SUSER_SNAME()")
            .IsRequired();
        entity.Property(auditado => auditado.UsuarioModificacion)
            .HasMaxLength(256)
            .HasDefaultValueSql("SUSER_SNAME()")
            .IsRequired();
    }
}
