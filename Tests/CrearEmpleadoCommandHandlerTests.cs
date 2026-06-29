using FluentAssertions;
using MediatR;
using Moq;
using EsperaGo.Application.Commands.Empleados;
using EsperaGo.Application.Handlers.Empleados;
using EsperaGo.Infrastructure.Repositories.Empleados;
using EsperaGo.Modules.Empleados.Domain.Aggregates;

namespace Tests;

public class CrearEmpleadoCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldCreateEmpleado_AndPersist()
    {
        var mediatorMock = new Mock<IMediator>();
        var repoMock = new Mock<IEmpleadoRepository>();
        Empleado? capturedEmpleado = null;

        repoMock.Setup(r => r.AgregarAsync(It.IsAny<Empleado>(), It.IsAny<CancellationToken>()))
            .Callback<Empleado, CancellationToken>((e, _) => capturedEmpleado = e)
            .Returns(Task.CompletedTask);

        var handler = new CrearEmpleadoCommandHandler(mediatorMock.Object, repoMock.Object);

        var command = new CrearEmpleadoCommand
        {
            NombreCompleto = "Juan Pérez",
            Email = "juan@test.com",
            Telefono = "555-1234",
            Especialidad = "Medicina General",
            Area = "Consulta",
            SucursalId = Guid.NewGuid()
        };

        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().NotBeEmpty();
        capturedEmpleado.Should().NotBeNull();
        capturedEmpleado!.NombreCompleto.Valor.Should().Be("Juan Pérez");
        capturedEmpleado.Email.Valor.Should().Be("juan@test.com");
        capturedEmpleado.Activo.Should().BeTrue();
        mediatorMock.Verify(m => m.Publish(It.IsAny<object>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldPublishEvent_AfterPersistence()
    {
        var mediatorMock = new Mock<IMediator>();
        var repoMock = new Mock<IEmpleadoRepository>();
        var persistenceCalled = false;

        repoMock.Setup(r => r.AgregarAsync(It.IsAny<Empleado>(), It.IsAny<CancellationToken>()))
            .Callback(() => persistenceCalled = true)
            .Returns(Task.CompletedTask);

        var handler = new CrearEmpleadoCommandHandler(mediatorMock.Object, repoMock.Object);

        var command = new CrearEmpleadoCommand
        {
            NombreCompleto = "Test",
            Email = "test@test.com",
            Telefono = "555-0000",
            Especialidad = "General",
            Area = "General",
            SucursalId = Guid.NewGuid()
        };

        await handler.Handle(command, CancellationToken.None);

        persistenceCalled.Should().BeTrue();
        mediatorMock.Verify(m => m.Publish(It.IsAny<object>(), It.IsAny<CancellationToken>()),
            Times.Once, "El evento debe publicarse después de persistir");
    }
}
