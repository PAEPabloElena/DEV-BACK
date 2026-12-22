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
    public DbSet<ResultadoEntity> Resultados => Set<ResultadoEntity>();
    public DbSet<ClasificacionEntity> Clasificaciones => Set<ClasificacionEntity>();
    public DbSet<TemporadaEntity> Temporadas => Set<TemporadaEntity>();
    public DbSet<JornadaEntity> Jornadas => Set<JornadaEntity>();
    public DbSet<PartidoEntity> Partidos => Set<PartidoEntity>();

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
            entity.Property(menu => menu.Visible).HasDefaultValue(true).IsRequired();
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
            entity.Property(submenu => submenu.Visible).HasDefaultValue(true).IsRequired();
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

        modelBuilder.Entity<ResultadoEntity>(entity =>
        {
            entity.ToTable("Resultados");
            entity.HasKey(resultado => resultado.Id);
            entity.Property(resultado => resultado.Temporada).HasMaxLength(20).IsRequired();
            entity.Property(resultado => resultado.Competicion).HasMaxLength(200).IsRequired();
            entity.Property(resultado => resultado.Local).HasMaxLength(200).IsRequired();
            entity.Property(resultado => resultado.Visitante).HasMaxLength(200).IsRequired();
            entity.Property(resultado => resultado.Fecha).HasColumnType("date").IsRequired();
            entity.Property(resultado => resultado.Hora).HasColumnType("time(0)").IsRequired();
            entity.Property(resultado => resultado.Campo).HasMaxLength(250).IsRequired();
            entity.Property(resultado => resultado.Resultado).HasMaxLength(20);
            entity.HasIndex(resultado => new
            {
                resultado.Temporada,
                resultado.Competicion,
                resultado.Grupo,
                resultado.Jornada
            });
            ConfigureControlEdicion(entity);
        });

        modelBuilder.Entity<ClasificacionEntity>(entity =>
        {
            entity.ToTable("Clasificacion");
            entity.HasKey(clasificacion => clasificacion.Id);
            entity.Property(clasificacion => clasificacion.Estado).HasMaxLength(20).IsRequired();
            entity.Property(clasificacion => clasificacion.SesionOk).HasMaxLength(20).IsRequired();
            entity.Property(clasificacion => clasificacion.CodigoCompeticion).HasMaxLength(50).IsRequired();
            entity.Property(clasificacion => clasificacion.CodigoGrupo).HasMaxLength(50).IsRequired();
            entity.Property(clasificacion => clasificacion.Jornada).IsRequired();
            entity.Property(clasificacion => clasificacion.Competicion).HasMaxLength(200).IsRequired();
            entity.Property(clasificacion => clasificacion.Grupo).HasMaxLength(250).IsRequired();
            entity.Property(clasificacion => clasificacion.TipoCompeticion).HasMaxLength(20).IsRequired();
            entity.Property(clasificacion => clasificacion.FechaJornada).HasColumnType("date").IsRequired();
            entity.Property(clasificacion => clasificacion.CodeEquipo).HasMaxLength(50).IsRequired();
            entity.Property(clasificacion => clasificacion.Nombre).HasMaxLength(200).IsRequired();
            entity.Property(clasificacion => clasificacion.UrlImagen).HasMaxLength(500);
            entity.Property(clasificacion => clasificacion.Coeficiente).HasMaxLength(100);
            entity.Property(clasificacion => clasificacion.RachaJson).HasColumnType("nvarchar(max)").IsRequired();
            entity.Property(clasificacion => clasificacion.Host).HasMaxLength(500);
            entity.Property(clasificacion => clasificacion.PromocionesJson).HasColumnType("nvarchar(max)").IsRequired();
            entity.Property(clasificacion => clasificacion.Color).HasMaxLength(20);
            entity.Property(clasificacion => clasificacion.DatosJson).HasColumnType("nvarchar(max)").IsRequired();
            entity.HasIndex(clasificacion => new
            {
                clasificacion.CodigoCompeticion,
                clasificacion.CodigoGrupo,
                clasificacion.Jornada,
                clasificacion.CodeEquipo
            }).IsUnique();
            ConfigureControlEdicion(entity);
        });

        modelBuilder.Entity<TemporadaEntity>(entity =>
        {
            entity.ToTable("Temporadas");
            entity.HasKey(temporada => temporada.Id);
            entity.Property(temporada => temporada.Temporada).HasMaxLength(20).IsRequired();
            entity.Property(temporada => temporada.Competicion).HasMaxLength(200).IsRequired();
            entity.HasIndex(temporada => new { temporada.Temporada, temporada.Competicion, temporada.Grupo }).IsUnique();
            ConfigureControlEdicion(entity);
        });

        modelBuilder.Entity<JornadaEntity>(entity =>
        {
            entity.ToTable("Jornadas");
            entity.HasKey(jornada => jornada.Id);
            entity.Property(jornada => jornada.Fecha).HasColumnType("date").IsRequired();
            entity.HasIndex(jornada => new { jornada.TemporadaId, jornada.Numero }).IsUnique();
            entity.HasOne(jornada => jornada.Temporada).WithMany(temporada => temporada.Jornadas)
                .HasForeignKey(jornada => jornada.TemporadaId).OnDelete(DeleteBehavior.Cascade);
            ConfigureControlEdicion(entity);
        });

        modelBuilder.Entity<PartidoEntity>(entity =>
        {
            entity.ToTable("Partidos");
            entity.HasKey(partido => partido.Id);
            entity.Property(partido => partido.Local).HasMaxLength(200).IsRequired();
            entity.Property(partido => partido.Visitante).HasMaxLength(200).IsRequired();
            entity.Property(partido => partido.Hora).HasColumnType("time(0)").IsRequired();
            entity.Property(partido => partido.Campo).HasMaxLength(250).IsRequired();
            entity.Property(partido => partido.Resultado).HasMaxLength(20);
            entity.HasIndex(partido => new { partido.JornadaId, partido.Local, partido.Visitante }).IsUnique();
            entity.HasOne(partido => partido.Jornada).WithMany(jornada => jornada.Partidos)
                .HasForeignKey(partido => partido.JornadaId).OnDelete(DeleteBehavior.Cascade);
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
