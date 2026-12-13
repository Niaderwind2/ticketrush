using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TicketRush.IntegrationTests;

public class ReglesCacheesTests(PostgresFixture pg) : IClassFixture<PostgresFixture>
{
    private HttpClient CreateClient() =>
        new WebApplicationFactory<Program>()
            .WithWebHostBuilder(b => b.UseSetting("ConnectionStrings:TicketRush", pg.ConnectionString))
            .CreateClient();

    [Fact]
    public async Task Le_quota_de_6_tient_meme_quand_les_demandes_arrivent_en_meme_temps()
    {
        var client = CreateClient();
        var demandes = Enumerable.Range(150, 12).Select(seat =>
            client.PostAsJsonAsync($"/events/{pg.EventId}/reservations",
                new { seatId = seat, customerId = "revendeur", tariff = "Plein" }));
        var reponses = await Task.WhenAll(demandes);

        Assert.True(reponses.Count(r => r.StatusCode == HttpStatusCode.Created) <= 6);
    }

    [Fact]
    public async Task Une_reservation_expiree_ne_compte_plus_dans_le_quota()
    {
        await using (var cmd = pg.DataSource.CreateCommand("""
            INSERT INTO reservations (event_id, seat_id, customer_id, tariff, status, price_cents, held_at)
            SELECT $1, s, 'hesitant', 'Plein', 'Held', 4900, now() - interval '15 minutes'
            FROM generate_series(180, 185) AS s
            """))
        {
            cmd.Parameters.AddWithValue(pg.EventId);
            await cmd.ExecuteNonQueryAsync();
        }

        var response = await CreateClient().PostAsJsonAsync($"/events/{pg.EventId}/reservations",
            new { seatId = 190, customerId = "hesitant", tariff = "Plein" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}
