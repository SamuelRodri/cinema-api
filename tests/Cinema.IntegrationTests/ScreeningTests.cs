using Cinema.Domain.Entities;
using Cinema.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Cinema.IntegrationTests;

public sealed class ScreeningTests(CinemaApiFactory factory)
    : IClassFixture<CinemaApiFactory>
{
    [Fact]
    public async Task GetScreenings_WhenAuditoriumHasNoScreenings_ReturnsEmptyList()
    {
        using var client = factory.CreateClient();
        var auditorium = new Auditorium { Number = 1, Capacity = 100 };

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CinemaDbContext>();
            db.Set<Auditorium>().Add(auditorium);
            await db.SaveChangesAsync();
        }

        using var response = await client.GetAsync(
            $"/screenings?auditoriumId={auditorium.Id}&dateTime=2030-01-15");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var screenings = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(0, screenings.GetArrayLength());
    }


    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public async Task GetScreenings_WhenAuditoriumIdIsInvalid_ReturnsBadRequest(int invalidAuditoriumId)
    {
        using var client = factory.CreateClient();
        using var response = await client.GetAsync(
            $"/screenings?auditoriumId={invalidAuditoriumId}&dateTime=2030-01-15");
        
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetScreenings_WhenAuditoriumDoesNotExist_ReturnsNotFound()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(
            $"/screenings?auditoriumId=999&dateTime=2030-01-15");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetScreenings_WhenAuditoriumHasScreenings_RetunsScreeningsList()
    {
        using var client = factory.CreateClient();

        var auditorium = new Auditorium { Number = 1, Capacity = 100 };
        var film = new Film { Title = "Test Film", Duration = 120, Synopsis = "Test synopsis" };

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CinemaDbContext>();
            db.Set<Auditorium>().Add(auditorium);
            db.Set<Film>().Add(film);
            await db.SaveChangesAsync();

            var screening = new Screening
            {
                AuditoriumId = auditorium.Id,
                FilmId = film.Id,
                StartTime = new DateTime(2030, 1, 15, 18, 0, 0)
            };

            db.Set<Screening>().Add(screening);
            await db.SaveChangesAsync();
        }

        using var response = await client.GetAsync(
            $"/screenings?auditoriumId={auditorium.Id}&dateTime=2030-01-15");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var screenings = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(1, screenings.GetArrayLength());
    }
}