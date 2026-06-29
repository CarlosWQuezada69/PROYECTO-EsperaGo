using Microsoft.EntityFrameworkCore;
using EsperaGo.Modules.Sucursales.Domain.Aggregates;
using SucursalesVO = EsperaGo.Modules.Sucursales.Domain.ValueObjects;
using EsperaGo.Modules.Empleados.Domain.Aggregates;
using EmpleadosVO = EsperaGo.Modules.Empleados.Domain.ValueObjects;
using EsperaGo.Modules.Turnos.Domain.Aggregates;
using TurnosVO = EsperaGo.Modules.Turnos.Domain.ValueObjects;
using TurnosEnum = EsperaGo.Modules.Turnos.Domain.Enums;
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
using MensajesEnums = EsperaGo.Modules.Mensajes.Domain.Enums;
using EsperaGo.Modules.Reportes.Domain.Aggregates;
using ReportesEnums = EsperaGo.Modules.Reportes.Domain.Enums;
using EsperaGo.Modules.Clientes.Domain.Aggregates;
using ClientesVO = EsperaGo.Modules.Clientes.Domain.ValueObjects;

namespace EsperaGo.Infrastructure.Data
{
    public static class DataSeeder
    {
        public static async Task Seed(EsperaGoDbContext context)
        {
            if (await context.Sucursales.AnyAsync()) return;

            // 1. Sucursales
            var sucCentro = new Sucursal(
                new SucursalesVO.Nombre("Sucursal Centro"),
                new SucursalesVO.Direccion("Av. Principal", 123, "Centro", "Ciudad de México"),
                new SucursalesVO.Telefono("555-0101"),
                principal: true);
            var sucNorte = new Sucursal(
                new SucursalesVO.Nombre("Sucursal Norte"),
                new SucursalesVO.Direccion("Blvd. Norte", 456, "Industrial", "Monterrey"),
                new SucursalesVO.Telefono("555-0102"));
            var sucSur = new Sucursal(
                new SucursalesVO.Nombre("Sucursal Sur"),
                new SucursalesVO.Direccion("Av. del Sur", 789, "Jardines", "Puebla"),
                new SucursalesVO.Telefono("555-0103"));
            context.Sucursales.AddRange(sucCentro, sucNorte, sucSur);
            await context.SaveChangesAsync();

            // 2. Empleados
            var emp1 = new Empleado(
                new EmpleadosVO.NombreCompleto("María García López"),
                new EmpleadosVO.Correo("maria.garcia@esperago.com"),
                new EmpleadosVO.Telefono("555-1001"),
                new EmpleadosVO.Especialidad("Medicina General"),
                new EmpleadosVO.Area("Consulta"),
                sucCentro.Id);
            var emp2 = new Empleado(
                new EmpleadosVO.NombreCompleto("Juan Pérez Hernández"),
                new EmpleadosVO.Correo("juan.perez@esperago.com"),
                new EmpleadosVO.Telefono("555-1002"),
                new EmpleadosVO.Especialidad("Pediatría"),
                new EmpleadosVO.Area("Consulta"),
                sucNorte.Id);
            var emp3 = new Empleado(
                new EmpleadosVO.NombreCompleto("Ana Martínez Ruiz"),
                new EmpleadosVO.Correo("ana.martinez@esperago.com"),
                new EmpleadosVO.Telefono("555-1003"),
                new EmpleadosVO.Especialidad("Dermatología"),
                new EmpleadosVO.Area("Especialidades"),
                sucSur.Id);
            context.Empleados.AddRange(emp1, emp2, emp3);
            await context.SaveChangesAsync();

            // 3. Servicios
            var svcConsulta = new Servicio(
                new ServiciosVO.Informacion("Consulta General", "Atención médica general"),
                new ServiciosVO.Precio(500.00m),
                new ServiciosVO.Categoria("Medicina"),
                emp1.Id);
            var svcPediatria = new Servicio(
                new ServiciosVO.Informacion("Pediatría", "Atención pediátrica para niños"),
                new ServiciosVO.Precio(600.00m),
                new ServiciosVO.Categoria("Medicina"),
                emp2.Id);
            var svcDerma = new Servicio(
                new ServiciosVO.Informacion("Dermatología", "Consulta dermatológica"),
                new ServiciosVO.Precio(750.00m),
                new ServiciosVO.Categoria("Especialidad"),
                emp3.Id);
            context.Servicios.AddRange(svcConsulta, svcPediatria, svcDerma);
            await context.SaveChangesAsync();

            // 4. Escritorios
            var escrit1 = new Escritorio(
                new EscritoriosVO.Informacion("Consultorio 1", "Consultorio principal", "Planta Baja"),
                new EscritoriosVO.Nivel("Básico"),
                new EscritoriosVO.Categoria("Consulta"),
                emp1.Id, sucCentro.Id, svcConsulta.Id);
            var escrit2 = new Escritorio(
                new EscritoriosVO.Informacion("Consultorio 2", "Consultorio pediátrico", "Planta Alta"),
                new EscritoriosVO.Nivel("Intermedio"),
                new EscritoriosVO.Categoria("Consulta"),
                emp2.Id, sucNorte.Id, svcPediatria.Id);
            var escrit3 = new Escritorio(
                new EscritoriosVO.Informacion("Consultorio 3", "Consultorio dermatología", "Planta Alta"),
                new EscritoriosVO.Nivel("Avanzado"),
                new EscritoriosVO.Categoria("Especialidad"),
                emp3.Id, sucSur.Id, svcDerma.Id);
            context.Escritorios.AddRange(escrit1, escrit2, escrit3);
            await context.SaveChangesAsync();

            // 5. Horarios
            var horarios = new List<Horario>
            {
                new("Lunes", new HorariosVO.RangoHorario(
                    DateTime.Today.AddHours(8), DateTime.Today.AddHours(17))),
                new("Martes", new HorariosVO.RangoHorario(
                    DateTime.Today.AddHours(8), DateTime.Today.AddHours(17))),
                new("Miércoles", new HorariosVO.RangoHorario(
                    DateTime.Today.AddHours(8), DateTime.Today.AddHours(17))),
                new("Jueves", new HorariosVO.RangoHorario(
                    DateTime.Today.AddHours(8), DateTime.Today.AddHours(17))),
                new("Viernes", new HorariosVO.RangoHorario(
                    DateTime.Today.AddHours(8), DateTime.Today.AddHours(15))),
            };
            context.Horarios.AddRange(horarios);
            await context.SaveChangesAsync();

            // 6. Pantallas
            var pantalla1 = new Pantalla(
                new PantallasVO.InformacionPantalla("Pantalla Sala Espera", "Sala de Espera Principal"),
                sucCentro.Id);
            var pantalla2 = new Pantalla(
                new PantallasVO.InformacionPantalla("Pantalla Pasillo", "Pasillo Consultorios"),
                sucNorte.Id);
            var pantalla3 = new Pantalla(
                new PantallasVO.InformacionPantalla("Pantalla Recepción", "Recepción"),
                sucSur.Id);
            context.Pantallas.AddRange(pantalla1, pantalla2, pantalla3);
            await context.SaveChangesAsync();

            // 7. Usuarios
            var userAdmin = new Usuario("Admin Sistema",
                new UsuariosVO.Email("admin@esperago.com"), "Administrador",
                BCrypt.Net.BCrypt.HashPassword("Admin123!"));
            var userOp1 = new Usuario("Operador Centro",
                new UsuariosVO.Email("operador.centro@esperago.com"), "Operador",
                BCrypt.Net.BCrypt.HashPassword("Operador123!"));
            var userOp2 = new Usuario("Operador Norte",
                new UsuariosVO.Email("operador.norte@esperago.com"), "Operador",
                BCrypt.Net.BCrypt.HashPassword("Operador123!"));
            context.Usuarios.AddRange(userAdmin, userOp1, userOp2);
            await context.SaveChangesAsync();

            // 8. Mensajes
            context.Mensajes.AddRange(
                new Mensaje("Bienvenido al sistema EsperaGo",
                    MensajesEnums.TipoMensaje.Informativo, userAdmin.Id),
                new Mensaje("Recordatorio: Revisar turnos pendientes",
                    MensajesEnums.TipoMensaje.Recordatorio, userOp1.Id),
                new Mensaje("Alerta: Tiempo de espera elevado en Sucursal Centro",
                    MensajesEnums.TipoMensaje.Alerta, userAdmin.Id));
            await context.SaveChangesAsync();

            // 9. Reportes
            context.Reportes.AddRange(
                new Reporte("Reporte Diario Turnos",
                    ReportesEnums.TipoReporte.Turnos,
                    "{\"total\": 45, \"atendidos\": 38, \"pendientes\": 7}"),
                new Reporte("Reporte Semanal Empleados",
                    ReportesEnums.TipoReporte.Empleados,
                    "{\"total\": 12, \"activos\": 10, \"inactivos\": 2}"));
            await context.SaveChangesAsync();

            // 10. Clientes
            context.Clientes.AddRange(
                new Cliente(
                    new ClientesVO.NombreCliente("Carlos Sánchez"),
                    new ClientesVO.EmailCliente("carlos.sanchez@email.com"),
                    new ClientesVO.TelefonoCliente("555-2001")),
                new Cliente(
                    new ClientesVO.NombreCliente("Laura Jiménez"),
                    new ClientesVO.EmailCliente("laura.jimenez@email.com"),
                    new ClientesVO.TelefonoCliente("555-2002")),
                new Cliente(
                    new ClientesVO.NombreCliente("Roberto Torres"),
                    new ClientesVO.EmailCliente("roberto.torres@email.com"),
                    new ClientesVO.TelefonoCliente("555-2003")));
            await context.SaveChangesAsync();

            // 11. Turnos
            context.Turnos.AddRange(
                new Turno(1, sucCentro.Id, svcConsulta.Id, emp1.Id, escrit1.Id),
                new Turno(2, sucCentro.Id, svcConsulta.Id, emp1.Id, escrit1.Id),
                new Turno(3, sucNorte.Id, svcPediatria.Id, emp2.Id, escrit2.Id),
                new Turno(4, sucSur.Id, svcDerma.Id, emp3.Id, escrit3.Id));
            await context.SaveChangesAsync();
        }
    }
}
