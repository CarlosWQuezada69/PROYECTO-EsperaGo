using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using EsperaGo.Modules.Empleados.Domain.Aggregates;
using EmpleadosVO = EsperaGo.Modules.Empleados.Domain.ValueObjects;
using EsperaGo.Modules.Sucursales.Domain.Aggregates;
using SucursalesVO = EsperaGo.Modules.Sucursales.Domain.ValueObjects;
using EsperaGo.Modules.Turnos.Domain.Aggregates;
using TurnosVO = EsperaGo.Modules.Turnos.Domain.ValueObjects;
using EsperaGo.Modules.Turnos.Domain.Enums;
using EsperaGo.Modules.Servicios.Domain.Aggregates;
using ServiciosVO = EsperaGo.Modules.Servicios.Domain.ValueObjects;
using EsperaGo.Modules.Escritorios.Domain.Aggregates;
using EscritoriosVO = EsperaGo.Modules.Escritorios.Domain.ValueObjects;
using EsperaGo.Modules.Horarios.Domain.Aggregates;
using HorariosVO = EsperaGo.Modules.Horarios.Domain.ValueObjects;
using EsperaGo.Modules.Pantallas.Domain.Aggregates;
using PantallasVO = EsperaGo.Modules.Pantallas.Domain.ValueObjects;
using EsperaGo.Modules.Usuarios.Domain.Aggregates;
using UsuariosVO = EsperaGo.Modules.Usuarios.Domain.ValueObjects;
using EsperaGo.Modules.Mensajes.Domain.Aggregates;
using EsperaGo.Modules.Reportes.Domain.Aggregates;
using EsperaGo.Modules.Clientes.Domain.Aggregates;
using ClientesVO = EsperaGo.Modules.Clientes.Domain.ValueObjects;

namespace EsperaGo.Infrastructure.Data
{
    public class EsperaGoDbContext : DbContext
    {
        public DbSet<Empleado> Empleados => Set<Empleado>();
        public DbSet<Sucursal> Sucursales => Set<Sucursal>();
        public DbSet<Turno> Turnos => Set<Turno>();
        public DbSet<Servicio> Servicios => Set<Servicio>();
        public DbSet<Escritorio> Escritorios => Set<Escritorio>();
        public DbSet<Horario> Horarios => Set<Horario>();
        public DbSet<Pantalla> Pantallas => Set<Pantalla>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Mensaje> Mensajes => Set<Mensaje>();
        public DbSet<Reporte> Reportes => Set<Reporte>();
        public DbSet<Cliente> Clientes => Set<Cliente>();

        public EsperaGoDbContext(DbContextOptions<EsperaGoDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Empleado configuration
            modelBuilder.Entity<Empleado>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Ignore(e => e.DomainEvents);
                entity.Property(e => e.SucursalId).IsRequired();

                entity.Property(e => e.NombreCompleto)
                    .HasConversion(new EmpleadosNombreCompletoConverter());
                entity.Property(e => e.Email)
                    .HasConversion(new EmpleadosCorreoConverter());
                entity.Property(e => e.Telefono)
                    .HasConversion(new EmpleadosTelefonoConverter());
                entity.Property(e => e.Especialidad)
                    .HasConversion(new EspecialidadConverter());
                entity.Property(e => e.Area)
                    .HasConversion(new AreaConverter());

                entity.HasIndex(e => e.Email);
                entity.HasIndex(e => e.NombreCompleto);
            });

            // Sucursal configuration
            modelBuilder.Entity<Sucursal>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.Ignore(s => s.DomainEvents);
                entity.Property(s => s.Principal).HasDefaultValue(false);

                entity.Property(s => s.Telefono)
                    .HasConversion(new SucursalesTelefonoConverter());

                entity.OwnsOne(s => s.Direccion, dir =>
                {
                    dir.Property(d => d.Calle).HasColumnName("Direccion_Calle");
                    dir.Property(d => d.Numero).HasColumnName("Direccion_Numero");
                    dir.Property(d => d.Colonia).HasColumnName("Direccion_Colonia");
                    dir.Property(d => d.Ciudad).HasColumnName("Direccion_Ciudad");
                });

                entity.Property(s => s.Nombre)
                    .HasConversion(new NombreValueConverter());

                entity.HasIndex(s => s.Nombre);
            });

            // Turno configuration
            modelBuilder.Entity<Turno>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Ignore(t => t.DomainEvents);
                entity.Property(t => t.SucursalId).IsRequired();
                entity.Property(t => t.ServicioId).IsRequired();
                entity.Property(t => t.EmpleadoId).IsRequired();
                entity.Property(t => t.EscritorioId).IsRequired();

                entity.Property(t => t.Numero)
                    .HasConversion(new NumeroConverter());
                entity.Property(t => t.Estado)
                    .HasConversion(new EstadoTurnoConverter());

                entity.HasIndex(t => t.Numero);
                entity.HasIndex(t => t.Estado);
            });

            // Servicio configuration
            modelBuilder.Entity<Servicio>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.Ignore(s => s.DomainEvents);
                entity.Property(s => s.EmpleadoId).IsRequired();

                entity.OwnsOne(s => s.Informacion, info =>
                {
                    info.Property(i => i.Nombre).HasColumnName("Informacion_Nombre");
                    info.Property(i => i.Descripcion).HasColumnName("Informacion_Descripcion");
                });

                entity.Property(s => s.Precio)
                    .HasConversion(new PrecioConverter());
                entity.Property(s => s.Categoria)
                    .HasConversion(new CategoriaConverter());

                entity.HasIndex(s => s.Categoria);
            });

            // Escritorio configuration
            modelBuilder.Entity<Escritorio>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Ignore(e => e.DomainEvents);
                entity.Property(e => e.EmpleadoId).IsRequired();
                entity.Property(e => e.SucursalId).IsRequired();
                entity.Property(e => e.ServicioId).IsRequired();
                entity.Property(e => e.EstaDisponible).HasDefaultValue(true);

                entity.OwnsOne(e => e.Informacion, info =>
                {
                    info.Property(i => i.Nombre).HasColumnName("Informacion_Nombre");
                    info.Property(i => i.Descripcion).HasColumnName("Informacion_Descripcion");
                    info.Property(i => i.Ubicacion).HasColumnName("Informacion_Ubicacion");
                });

                entity.Property(e => e.Nivel)
                    .HasConversion(new NivelConverter());
                entity.Property(e => e.Categoria)
                    .HasConversion(new EscritorioCategoriaConverter());
            });

            // Horario configuration
            modelBuilder.Entity<Horario>(entity =>
            {
                entity.HasKey(h => h.Id);
                entity.Ignore(h => h.DomainEvents);

                entity.OwnsOne(h => h.RangoHorario, rango =>
                {
                    rango.Property(r => r.HoraInicio).HasColumnName("HoraInicio");
                    rango.Property(r => r.HoraFin).HasColumnName("HoraFin");
                });

                entity.HasIndex(h => h.DiaSemana);
            });

            // Pantalla configuration
            modelBuilder.Entity<Pantalla>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Ignore(p => p.DomainEvents);
                entity.Property(p => p.SucursalId).IsRequired();

                entity.OwnsOne(p => p.Informacion, info =>
                {
                    info.Property(i => i.Nombre).HasColumnName("Nombre");
                    info.Property(i => i.Ubicacion).HasColumnName("Ubicacion");
                });
            });

            // Usuario configuration
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Ignore(u => u.DomainEvents);
                entity.Property(u => u.Nombre).IsRequired();
                entity.Property(u => u.Rol).IsRequired();

                entity.Property(u => u.Email)
                    .HasConversion(new UsuarioEmailConverter());

                entity.HasIndex(u => u.Email);
            });

            // Mensaje configuration
            modelBuilder.Entity<Mensaje>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Ignore(m => m.DomainEvents);
                entity.Property(m => m.Contenido).IsRequired();
                entity.Property(m => m.UsuarioId).IsRequired();
                entity.Property(m => m.FechaEnvio).HasDefaultValueSql("datetime('now')");
            });

            // Reporte configuration
            modelBuilder.Entity<Reporte>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Ignore(r => r.DomainEvents);
                entity.Property(r => r.Nombre).IsRequired();
                entity.Property(r => r.Tipo).IsRequired();
            });

            // Cliente configuration
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Ignore(c => c.DomainEvents);

                entity.Property(c => c.Nombre)
                    .HasConversion(new ClienteNombreConverter());
                entity.Property(c => c.Email)
                    .HasConversion(new ClienteEmailConverter());
                entity.Property(c => c.Telefono)
                    .HasConversion(new ClienteTelefonoConverter());

                entity.HasIndex(c => c.Email);
            });
        }
    }

    // Existing Value Converters
    public class EmpleadosNombreCompletoConverter : ValueConverter<EmpleadosVO.NombreCompleto, string>
    {
        public EmpleadosNombreCompletoConverter() : base(v => v.Valor, v => new EmpleadosVO.NombreCompleto(v)) { }
    }

    public class EmpleadosCorreoConverter : ValueConverter<EmpleadosVO.Correo, string>
    {
        public EmpleadosCorreoConverter() : base(v => v.Valor, v => new EmpleadosVO.Correo(v)) { }
    }

    public class EmpleadosTelefonoConverter : ValueConverter<EmpleadosVO.Telefono, string>
    {
        public EmpleadosTelefonoConverter() : base(v => v.Valor, v => new EmpleadosVO.Telefono(v)) { }
    }

    public class EspecialidadConverter : ValueConverter<EmpleadosVO.Especialidad, string>
    {
        public EspecialidadConverter() : base(v => v.Valor, v => new EmpleadosVO.Especialidad(v)) { }
    }

    public class AreaConverter : ValueConverter<EmpleadosVO.Area, string>
    {
        public AreaConverter() : base(v => v.Valor, v => new EmpleadosVO.Area(v)) { }
    }

    public class SucursalesTelefonoConverter : ValueConverter<SucursalesVO.Telefono, string>
    {
        public SucursalesTelefonoConverter() : base(v => v.Valor, v => new SucursalesVO.Telefono(v)) { }
    }

    public class NombreValueConverter : ValueConverter<SucursalesVO.Nombre, string>
    {
        public NombreValueConverter() : base(v => v.Valor, v => new SucursalesVO.Nombre(v)) { }
    }

    public class NumeroConverter : ValueConverter<TurnosVO.Numero, int>
    {
        public NumeroConverter() : base(v => v.Value, v => new TurnosVO.Numero(v)) { }
    }

    public class EstadoTurnoConverter : ValueConverter<TurnosVO.EstadoTurno, EstadoTurnoEnum>
    {
        public EstadoTurnoConverter() : base(v => v.Current, v => new TurnosVO.EstadoTurno(v)) { }
    }

    // New Value Converters
    public class PrecioConverter : ValueConverter<ServiciosVO.Precio, decimal>
    {
        public PrecioConverter() : base(v => v.Valor, v => new ServiciosVO.Precio(v)) { }
    }

    public class CategoriaConverter : ValueConverter<ServiciosVO.Categoria, string>
    {
        public CategoriaConverter() : base(v => v.Valor, v => new ServiciosVO.Categoria(v)) { }
    }

    public class NivelConverter : ValueConverter<EscritoriosVO.Nivel, string>
    {
        public NivelConverter() : base(v => v.Valor, v => new EscritoriosVO.Nivel(v)) { }
    }

    public class EscritorioCategoriaConverter : ValueConverter<EscritoriosVO.Categoria, string>
    {
        public EscritorioCategoriaConverter() : base(v => v.Valor, v => new EscritoriosVO.Categoria(v)) { }
    }

    public class UsuarioEmailConverter : ValueConverter<UsuariosVO.Email, string>
    {
        public UsuarioEmailConverter() : base(v => v.Valor, v => new UsuariosVO.Email(v)) { }
    }

    public class ClienteNombreConverter : ValueConverter<ClientesVO.NombreCliente, string>
    {
        public ClienteNombreConverter() : base(v => v.Valor, v => new ClientesVO.NombreCliente(v)) { }
    }

    public class ClienteEmailConverter : ValueConverter<ClientesVO.EmailCliente, string>
    {
        public ClienteEmailConverter() : base(v => v.Valor, v => new ClientesVO.EmailCliente(v)) { }
    }

    public class ClienteTelefonoConverter : ValueConverter<ClientesVO.TelefonoCliente, string>
    {
        public ClienteTelefonoConverter() : base(v => v.Valor, v => new ClientesVO.TelefonoCliente(v)) { }
    }
}
