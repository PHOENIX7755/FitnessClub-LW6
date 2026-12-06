using AutoMapper;
using FitnessClub.Api.Dtos;
using FitnessClub.Api.Exceptions;
using FitnessClub.Api.Mapping;
using FitnessClub.Api.Models;
using FitnessClub.Api.Repositories;
using FitnessClub.Api.Services;
using Moq;

namespace FitnessClub.UnitTests;

/// <summary>
/// Юніт-тести TrainerService. Репозиторій замінено на Mock&lt;ITrainerRepository&gt;,
/// тому тести не звертаються до MongoDB.
/// </summary>
public class TrainerServiceTests
{
    private readonly Mock<ITrainerRepository> _mockRepo = new();
    private readonly IMapper _mapper;
    private readonly TrainerService _service;

    public TrainerServiceTests()
    {
        _mapper = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>()).CreateMapper();
        _service = new TrainerService(_mockRepo.Object, _mapper);
    }

    private static List<Trainer> SampleTrainers() => new()
    {
        new Trainer { Id = "1", FullName = "Олена Коваль",  Specialization = "Yoga",     HourlyRate = 400m, IsActive = true,  Balance = 1200m },
        new Trainer { Id = "2", FullName = "Ігор Бондар",   Specialization = "CrossFit", HourlyRate = 600m, IsActive = true,  Balance = 300m },
        new Trainer { Id = "3", FullName = "Марія Ткач",    Specialization = "yoga",     HourlyRate = 500m, IsActive = true,  Balance = 0m },
        new Trainer { Id = "4", FullName = "Петро Шевчук",  Specialization = "CrossFit", HourlyRate = 900m, IsActive = false, Balance = 500m },
    };

    private void SetupGetAll(List<Trainer> trainers) =>
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(trainers);

    // ===================== GetAverageHourlyRateAsync =====================

    [Fact]
    public async Task GetAverageHourlyRateAsync_ActiveTrainers_ReturnsAverageOfActiveOnly()
    {
        // Arrange
        SetupGetAll(SampleTrainers());

        // Act
        var avg = await _service.GetAverageHourlyRateAsync();

        // Assert: (400 + 600 + 500) / 3 = 500, неактивний (900) не враховується
        Assert.Equal(500m, avg);
        _mockRepo.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAverageHourlyRateAsync_EmptyRepository_ReturnsZero()
    {
        SetupGetAll(new List<Trainer>());

        var avg = await _service.GetAverageHourlyRateAsync();

        Assert.Equal(0m, avg);
    }

    [Fact]
    public async Task GetAverageHourlyRateAsync_FractionalAverage_RoundsToTwoDigits()
    {
        SetupGetAll(new List<Trainer>
        {
            new() { Id = "1", FullName = "A", HourlyRate = 100m, IsActive = true },
            new() { Id = "2", FullName = "B", HourlyRate = 100m, IsActive = true },
            new() { Id = "3", FullName = "C", HourlyRate = 101m, IsActive = true },
        });

        var avg = await _service.GetAverageHourlyRateAsync();

        Assert.Equal(100.33m, avg);
    }

    // ===================== GetActiveCountAsync =====================

    [Fact]
    public async Task GetActiveCountAsync_MixedTrainers_CountsOnlyActive()
    {
        SetupGetAll(SampleTrainers());

        var count = await _service.GetActiveCountAsync();

        Assert.Equal(3, count);
    }

    [Fact]
    public async Task GetActiveCountAsync_AllInactive_ReturnsZero()
    {
        SetupGetAll(new List<Trainer> { new() { Id = "1", FullName = "X", HourlyRate = 1m, IsActive = false } });

        var count = await _service.GetActiveCountAsync();

        Assert.Equal(0, count);
    }

    // ===================== GetTopPaidAsync =====================

    [Fact]
    public async Task GetTopPaidAsync_NoFilter_ReturnsActiveTrainerWithMaxRate()
    {
        SetupGetAll(SampleTrainers());

        var top = await _service.GetTopPaidAsync();

        // Петро (900) неактивний, тому найвища ставка серед активних — Ігор (600)
        Assert.Equal("2", top.Id);
        Assert.Equal(600m, top.HourlyRate);
    }

    [Fact]
    public async Task GetTopPaidAsync_WithSpecialization_IgnoresCaseAndFilters()
    {
        SetupGetAll(SampleTrainers());

        var top = await _service.GetTopPaidAsync("YOGA");

        Assert.Equal("Марія Ткач", top.FullName);
    }

    [Fact]
    public async Task GetTopPaidAsync_EmptyRepository_ThrowsNotFoundException()
    {
        SetupGetAll(new List<Trainer>());

        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetTopPaidAsync());
    }

    [Fact]
    public async Task GetTopPaidAsync_UnknownSpecialization_ThrowsNotFoundException()
    {
        SetupGetAll(SampleTrainers());

        var ex = await Assert.ThrowsAsync<NotFoundException>(() => _service.GetTopPaidAsync("Boxing"));
        Assert.Equal(404, ex.StatusCode);
    }

    // ===================== GetBySpecializationAsync =====================

    [Fact]
    public async Task GetBySpecializationAsync_Existing_ReturnsSortedByRateDesc()
    {
        SetupGetAll(SampleTrainers());

        var result = await _service.GetBySpecializationAsync("crossfit");

        Assert.Equal(2, result.Count);
        Assert.Equal(new[] { "4", "2" }, result.Select(t => t.Id));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task GetBySpecializationAsync_EmptySpecialization_ThrowsBadRequest(string specialization)
    {
        await Assert.ThrowsAsync<BadRequestException>(() => _service.GetBySpecializationAsync(specialization));

        // репозиторій не повинен викликатися при невалідних даних
        _mockRepo.Verify(r => r.GetAllAsync(), Times.Never);
    }

    // ===================== GetStatsAsync =====================

    [Fact]
    public async Task GetStatsAsync_SampleData_ReturnsCorrectAggregates()
    {
        SetupGetAll(SampleTrainers());

        var stats = await _service.GetStatsAsync();

        Assert.Equal(4, stats.TotalCount);
        Assert.Equal(3, stats.ActiveCount);
        Assert.Equal(500m, stats.AverageHourlyRate);
        Assert.Equal(600m, stats.MaxHourlyRate);
        Assert.Equal(2000m, stats.TotalBalance);
    }

    [Fact]
    public async Task GetStatsAsync_EmptyRepository_ReturnsZeros()
    {
        SetupGetAll(new List<Trainer>());

        var stats = await _service.GetStatsAsync();

        Assert.Equal(0, stats.TotalCount);
        Assert.Equal(0m, stats.AverageHourlyRate);
        Assert.Equal(0m, stats.MaxHourlyRate);
        Assert.Equal(0m, stats.TotalBalance);
    }

    // ===================== CRUD + валідація =====================

    [Fact]
    public async Task CreateAsync_ValidDto_CallsRepositoryCreateOnceWithTrimmedName()
    {
        var dto = new CreateTrainerDto { FullName = "  Анна Мельник  ", Specialization = "Pilates", HourlyRate = 450m };

        var result = await _service.CreateAsync(dto);

        Assert.Equal("Анна Мельник", result.FullName);
        _mockRepo.Verify(r => r.CreateAsync(It.Is<Trainer>(t =>
            t.FullName == "Анна Мельник" && t.HourlyRate == 450m && t.Balance == 0m)), Times.Once);
    }

    [Theory]
    [InlineData("", 100)]
    [InlineData("Іван", 0)]
    [InlineData("Іван", -50)]
    public async Task CreateAsync_InvalidDto_ThrowsBadRequestAndDoesNotSave(string name, int rate)
    {
        var dto = new CreateTrainerDto { FullName = name, HourlyRate = rate };

        await Assert.ThrowsAsync<BadRequestException>(() => _service.CreateAsync(dto));

        _mockRepo.Verify(r => r.CreateAsync(It.IsAny<Trainer>()), Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_Existing_ReturnsMappedDto()
    {
        var trainer = SampleTrainers()[0];
        _mockRepo.Setup(r => r.GetByIdAsync("1")).ReturnsAsync(trainer);

        var dto = await _service.GetByIdAsync("1");

        Assert.Equal(trainer.FullName, dto.FullName);
        Assert.Equal(trainer.Balance, dto.Balance);
        _mockRepo.Verify(r => r.GetByIdAsync("1"), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_Missing_ThrowsNotFoundException()
    {
        _mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<string>())).ReturnsAsync((Trainer?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync("missing"));
    }

    [Fact]
    public async Task UpdateAsync_Existing_UpdatesFieldsAndKeepsBalance()
    {
        var trainer = SampleTrainers()[0]; // Balance = 1200
        _mockRepo.Setup(r => r.GetByIdAsync("1")).ReturnsAsync(trainer);
        _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<Trainer>())).ReturnsAsync(true);
        var dto = new UpdateTrainerDto { FullName = "Олена Коваль", Specialization = "Stretching", HourlyRate = 550m, IsActive = true };

        var result = await _service.UpdateAsync("1", dto);

        Assert.Equal(550m, result.HourlyRate);
        Assert.Equal(1200m, result.Balance); // Balance не перезаписується з DTO
        _mockRepo.Verify(r => r.UpdateAsync(It.Is<Trainer>(t => t.Id == "1" && t.Specialization == "Stretching")), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_Missing_ThrowsNotFoundException()
    {
        _mockRepo.Setup(r => r.DeleteAsync("x")).ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync("x"));
        _mockRepo.Verify(r => r.DeleteAsync("x"), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_Existing_CallsRepositoryDelete()
    {
        _mockRepo.Setup(r => r.DeleteAsync("1")).ReturnsAsync(true);

        await _service.DeleteAsync("1");

        _mockRepo.Verify(r => r.DeleteAsync("1"), Times.Once);
        _mockRepo.VerifyNoOtherCalls();
    }
}
