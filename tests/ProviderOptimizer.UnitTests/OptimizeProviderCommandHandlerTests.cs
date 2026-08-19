using Asisya.ProviderOptimizer.Application.Commands;
using Asisya.ProviderOptimizer.Application.DTOs;
using Asisya.ProviderOptimizer.Application.Interfaces;
using Asisya.ProviderOptimizer.Domain.Entities;
using Asisya.ProviderOptimizer.Domain.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Asisya.ProviderOptimizer.UnitTests;

public class OptimizeProviderCommandHandlerTests
{
    private readonly Mock<IProviderRepository> _repositoryMock;
    private readonly Mock<IAssistanceCaseRepository> _caseRepositoryMock;
    private readonly Mock<IProviderNotificationService> _notificationServiceMock;
    private readonly Mock<IRedisLockService> _lockServiceMock;
    private readonly Mock<ILogger<OptimizeProviderCommandHandler>> _loggerMock;
    private readonly ProviderOptimizationEngine _engine;
    private readonly OptimizeProviderCommandHandler _handler;

    public OptimizeProviderCommandHandlerTests()
    {
        _repositoryMock = new Mock<IProviderRepository>();
        _caseRepositoryMock = new Mock<IAssistanceCaseRepository>();
        _notificationServiceMock = new Mock<IProviderNotificationService>();
        _lockServiceMock = new Mock<IRedisLockService>();
        _loggerMock = new Mock<ILogger<OptimizeProviderCommandHandler>>();
        _engine = new ProviderOptimizationEngine();

        _handler = new OptimizeProviderCommandHandler(
            _repositoryMock.Object,
            _caseRepositoryMock.Object,
            _notificationServiceMock.Object,
            _engine,
            _lockServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldAssignOptimalProviderAndAcquireLock()
    {
        // Arrange
        var provider = new Provider(Guid.NewGuid(), "Grúa Rápida", "+573001234567", "TowTruck", 4.6500, -74.0500, 4.9);
        _repositoryMock
            .Setup(r => r.GetAvailableProvidersAsync(It.IsAny<string>(), It.IsAny<double?>(), It.IsAny<double?>(), It.IsAny<double?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Provider> { provider });

        _lockServiceMock
            .Setup(l => l.AcquireLockAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<TimeSpan>()))
            .ReturnsAsync(true);

        var requestDto = new OptimizeProviderRequestDto(Guid.NewGuid().ToString(), "TowTruck", 4.6510, -74.0510, 15.0);

        // Act
        var result = await _handler.Handle(new OptimizeProviderCommand(requestDto), CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Grúa Rápida");
        provider.IsAvailable.Should().BeFalse(); // Provider reserved

        _lockServiceMock.Verify(l => l.AcquireLockAsync(It.Is<string>(s => s.Contains(provider.Id.ToString())), It.IsAny<string>(), It.IsAny<TimeSpan>()), Times.Once);
        _repositoryMock.Verify(r => r.UpdateAsync(provider, It.IsAny<CancellationToken>()), Times.Once);
        _caseRepositoryMock.Verify(c => c.AddAsync(It.IsAny<AssistanceCase>(), It.IsAny<CancellationToken>()), Times.Once);
        _notificationServiceMock.Verify(n => n.NotifyProviderAsync(It.IsAny<Provider>(), It.IsAny<AssistanceCase>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
