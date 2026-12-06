using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FitnessClub.Api.Dtos;
using FitnessClub.Api.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using MongoDB.Bson;
using MongoDB.Driver;

namespace FitnessClub.IntegrationTests;

/// <summary>
/// Інтеграційні тести повного шляху:
/// HttpClient → TrainersController → TrainerService → TrainerRepository → MongoDB (Mongo2Go).
/// Перед кожним тестом колекція trainers очищується та заповнюється фіксованими даними.
/// </summary>
public class TrainersControllerTests : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    private const string AdminEmail = "admin@fitness.local";   // створюється AdminSeed у Program.cs
    private const string AdminPassword = "Admin123!";
    private const string UserEmail = "user@test.local";
    private const string UserPassword = "User123!";

    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;
    private readonly IMongoCollection<Trainer> _trainers;

    private readonly string _yogaId = ObjectId.GenerateNewId().ToString();
    private readonly string _crossFitId = ObjectId.GenerateNewId().ToString();
    private readonly string _inactiveId = ObjectId.GenerateNewId().ToString();

    public TrainersControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });
        _trainers = factory.GetDatabase().GetCollection<Trainer>("trainers");
    }

    // ---------- ізоляція: очищення + початкові дані перед кожним тестом ----------

    public async Task InitializeAsync()
    {
        await _trainers.DeleteManyAsync(FilterDefinition<Trainer>.Empty);
        await _trainers.InsertManyAsync(new[]
        {
            new Trainer { Id = _yogaId,     FullName = "Олена Коваль", Specialization = "Yoga",     HourlyRate = 400m, IsActive = true,  Balance = 100m },
            new Trainer { Id = _crossFitId, FullName = "Ігор Бондар",  Specialization = "CrossFit", HourlyRate = 600m, IsActive = true,  Balance = 50m },
            new Trainer { Id = _inactiveId, FullName = "Петро Шевчук", Specialization = "CrossFit", HourlyRate = 900m, IsActive = false, Balance = 0m },
        });
    }

    public Task DisposeAsync() => Task.CompletedTask;

    // ---------- допоміжні методи ----------

    private async Task AuthorizeAsync(string email, string password)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginDto { Email = email, Password = password });
        response.EnsureSuccessStatusCode();
        var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
    }

    private Task AuthorizeAsAdminAsync() => AuthorizeAsync(AdminEmail, AdminPassword);

    private async Task AuthorizeAsUserAsync()
    {
        // реєстрація звичайного користувача (409, якщо вже зареєстрований іншим тестом)
        var reg = await _client.PostAsJsonAsync("/api/auth/register", new RegisterDto { Email = UserEmail, Password = UserPassword });
        Assert.True(reg.StatusCode is HttpStatusCode.Created or HttpStatusCode.Conflict);
        await AuthorizeAsync(UserEmail, UserPassword);
    }

    private static CreateTrainerDto ValidDto(string name = "Анна Мельник") => new()
    {
        FullName = name,
        Specialization = "Pilates",
        HourlyRate = 450m,
        IsActive = true
    };

    // ===================== GET /api/trainers =====================

    [Fact]
    public async Task GetAll_Authorized_Returns200AndSeededTrainers()
    {
        // Arrange
        await AuthorizeAsUserAsync();

        // Act
        var response = await _client.GetAsync("/api/trainers");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var trainers = await response.Content.ReadFromJsonAsync<List<TrainerResponseDto>>();
        Assert.NotNull(trainers);
        Assert.Equal(3, trainers!.Count);
        Assert.Contains(trainers, t => t.FullName == "Олена Коваль");
    }

    [Fact]
    public async Task GetAll_WithoutToken_Returns401()
    {
        var response = await _client.GetAsync("/api/trainers");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ===================== GET /api/trainers/{id} =====================

    [Fact]
    public async Task GetById_Existing_Returns200WithTrainer()
    {
        await AuthorizeAsUserAsync();

        var response = await _client.GetAsync($"/api/trainers/{_yogaId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var trainer = await response.Content.ReadFromJsonAsync<TrainerResponseDto>();
        Assert.Equal(_yogaId, trainer!.Id);
        Assert.Equal(400m, trainer.HourlyRate);
    }

    [Theory]
    [InlineData("000000000000000000000000")] // коректний ObjectId, але документа немає
    [InlineData("not-an-object-id")]         // некоректний формат id
    public async Task GetById_Missing_Returns404(string id)
    {
        await AuthorizeAsUserAsync();

        var response = await _client.GetAsync($"/api/trainers/{id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ===================== POST /api/trainers =====================

    [Fact]
    public async Task Create_ValidDtoAsAdmin_Returns201AndSavesToDatabase()
    {
        // Arrange
        await AuthorizeAsAdminAsync();
        var dto = ValidDto();

        // Act
        var response = await _client.PostAsJsonAsync("/api/trainers", dto);

        // Assert: відповідь
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var created = await response.Content.ReadFromJsonAsync<TrainerResponseDto>();
        Assert.False(string.IsNullOrEmpty(created!.Id));

        // Assert: документ фактично збережено в MongoDB
        var saved = await _trainers.Find(t => t.Id == created.Id).FirstOrDefaultAsync();
        Assert.NotNull(saved);
        Assert.Equal("Анна Мельник", saved.FullName);
        Assert.Equal(450m, saved.HourlyRate);
        Assert.Equal(4, await _trainers.CountDocumentsAsync(FilterDefinition<Trainer>.Empty));
    }

    [Fact]
    public async Task Create_ZeroHourlyRate_Returns400AndDoesNotSave()
    {
        await AuthorizeAsAdminAsync();
        var dto = ValidDto();
        dto.HourlyRate = 0m;

        var response = await _client.PostAsJsonAsync("/api/trainers", dto);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(3, await _trainers.CountDocumentsAsync(FilterDefinition<Trainer>.Empty));
    }

    [Fact]
    public async Task Create_EmptyFullName_Returns400()
    {
        await AuthorizeAsAdminAsync();

        var response = await _client.PostAsJsonAsync("/api/trainers", ValidDto(name: ""));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("FullName", body);
    }

    [Fact]
    public async Task Create_AsRegularUser_Returns403()
    {
        await AuthorizeAsUserAsync();

        var response = await _client.PostAsJsonAsync("/api/trainers", ValidDto());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(3, await _trainers.CountDocumentsAsync(FilterDefinition<Trainer>.Empty));
    }

    // ===================== PUT /api/trainers/{id} =====================

    [Fact]
    public async Task Update_Existing_Returns200AndUpdatesDocument()
    {
        await AuthorizeAsAdminAsync();
        var dto = new UpdateTrainerDto { FullName = "Олена Коваль", Specialization = "Stretching", HourlyRate = 520m, IsActive = true };

        var response = await _client.PutAsJsonAsync($"/api/trainers/{_yogaId}", dto);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await _trainers.Find(t => t.Id == _yogaId).FirstAsync();
        Assert.Equal("Stretching", updated.Specialization);
        Assert.Equal(520m, updated.HourlyRate);
        Assert.Equal(100m, updated.Balance); // баланс не змінюється через DTO
    }

    [Fact]
    public async Task Update_Missing_Returns404()
    {
        await AuthorizeAsAdminAsync();
        var dto = new UpdateTrainerDto { FullName = "Хтось", HourlyRate = 100m };

        var response = await _client.PutAsJsonAsync($"/api/trainers/{ObjectId.GenerateNewId()}", dto);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_NegativeHourlyRate_Returns400AndKeepsDocument()
    {
        await AuthorizeAsAdminAsync();
        var dto = new UpdateTrainerDto { FullName = "Олена Коваль", HourlyRate = -10m };

        var response = await _client.PutAsJsonAsync($"/api/trainers/{_yogaId}", dto);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var unchanged = await _trainers.Find(t => t.Id == _yogaId).FirstAsync();
        Assert.Equal(400m, unchanged.HourlyRate);
    }

    // ===================== DELETE /api/trainers/{id} =====================

    [Fact]
    public async Task Delete_Existing_Returns204AndRemovesDocument()
    {
        await AuthorizeAsAdminAsync();

        var response = await _client.DeleteAsync($"/api/trainers/{_crossFitId}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Null(await _trainers.Find(t => t.Id == _crossFitId).FirstOrDefaultAsync());
        Assert.Equal(2, await _trainers.CountDocumentsAsync(FilterDefinition<Trainer>.Empty));
    }

    [Fact]
    public async Task Delete_Missing_Returns404()
    {
        await AuthorizeAsAdminAsync();

        var response = await _client.DeleteAsync($"/api/trainers/{ObjectId.GenerateNewId()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ===================== бізнес-ендпойнти =====================

    [Fact]
    public async Task GetStats_SeededData_Returns200WithAggregates()
    {
        await AuthorizeAsUserAsync();

        var response = await _client.GetAsync("/api/trainers/stats");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var stats = await response.Content.ReadFromJsonAsync<TrainerStatsDto>();
        Assert.Equal(3, stats!.TotalCount);
        Assert.Equal(2, stats.ActiveCount);
        Assert.Equal(500m, stats.AverageHourlyRate);  // (400 + 600) / 2
        Assert.Equal(600m, stats.MaxHourlyRate);
        Assert.Equal(150m, stats.TotalBalance);
    }

    [Fact]
    public async Task GetTopPaid_BySpecialization_Returns200WithActiveTopTrainer()
    {
        await AuthorizeAsUserAsync();

        var response = await _client.GetAsync("/api/trainers/top?specialization=crossfit");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var top = await response.Content.ReadFromJsonAsync<TrainerResponseDto>();
        Assert.Equal(_crossFitId, top!.Id); // Петро (900) неактивний
    }

    [Fact]
    public async Task GetTopPaid_UnknownSpecialization_Returns404()
    {
        await AuthorizeAsUserAsync();

        var response = await _client.GetAsync("/api/trainers/top?specialization=Boxing");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
