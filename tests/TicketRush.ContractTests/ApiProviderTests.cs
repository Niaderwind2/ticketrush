using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using PactNet;
using PactNet.Output.Xunit;
using PactNet.Verifier;
using Testcontainers.PostgreSql;
using TicketRush.Api.Infrastructure;
using TicketRush.Domain;
using Xunit.Abstractions;

namespace TicketRush.ContractTests;

/// <summary>
/// Côté FOURNISSEUR (l'équipe API).
/// On démarre la vraie API, sur un vrai port et une vraie base, puis Pact rejoue chaque interaction
/// du contrat écrit par l'équipe mobile et compare les réponses.
/// </summary>
public class ApiProviderTests(ITestOutputHelper output) : IAsyncLifetime
{
    private readonly PostgreSqlContainer _db = new PostgreSqlBuilder().WithImage("postgres:17-alpine").Build();
    private WebApplicationFactory<Program> _api = null!;
    private Uri _apiUri = null!;

    public async Task InitializeAsync()
    {
        await _db.StartAsync();
        _api = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
        {
            b.UseSetting("ConnectionStrings:TicketRush", _db.GetConnectionString());
            // Un point d'entrée réservé aux tests : Pact l'appelle pour préparer chaque situation (« la place 121 est déjà réservée »).
            b.ConfigureServices(s =>
            {
                s.AddSingleton<IStartupFilter>(new ProviderStatesFilter());
                // Le vrai prestataire de paiement n'est pas joignable pendant les tests : un faux accepte tout paiement.
                // Pour tester un refus (402), faites-lui lever PaymentRefusedException selon le montant.
                s.AddSingleton<IPaymentGateway, FakePaymentGateway>();
            });
        });
        _api.UseKestrel(FreePort()); // Pact a besoin d'un vrai port réseau
        _api.StartServer();
        _apiUri = new Uri(_api.ClientOptions.BaseAddress.ToString());
    }

    public async Task DisposeAsync()
    {
        await _api.DisposeAsync();
        await _db.DisposeAsync();
    }

    [Fact]
    public void L_API_respecte_le_contrat_de_l_application_mobile()
    {
        var pactFile = new FileInfo(Path.Combine("..", "..", "..", "..", "..", "pacts", "AppMobile-TicketRushApi.json"));
        Assert.True(pactFile.Exists, "Lancez d'abord les tests consommateur : ils écrivent le contrat dans pacts/.");

        using var verifier = new PactVerifier("TicketRushApi", new PactVerifierConfig { Outputters = [new XunitOutput(output)] });
        verifier
            .WithHttpEndpoint(_apiUri)
            .WithFileSource(pactFile)
            .WithProviderStateUrl(new Uri(_apiUri, "/provider-states"))
            .Verify();
    }

    private sealed class FakePaymentGateway : IPaymentGateway
    {
        public Task ChargeAsync(Guid reservationId, int amountCents, string customerId) => Task.CompletedTask;
    }

    private static int FreePort()
    {
        var listener = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0);
        listener.Start();
        var port = ((System.Net.IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    private sealed class ProviderStatesFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Map("/provider-states", states => states.Run(async ctx =>
            {
                var body = await JsonSerializer.DeserializeAsync<JsonElement>(ctx.Request.Body);
                var state = body.GetProperty("state").GetString();
                var db = ctx.RequestServices.GetRequiredService<NpgsqlDataSource>();

                await Database.ResetReservationsAsync(db);
                if (state == "la place 121 du concert 1 est déjà réservée")
                {
                    await using var cmd = db.CreateCommand("""
                        INSERT INTO reservations (id, event_id, seat_id, customer_id, tariff, status, price_cents)
                        VALUES (gen_random_uuid(), 1, 121, 'quelqu-un', 'Plein', 'Held', 5500)
                        """);
                    await cmd.ExecuteNonQueryAsync();
                }
                ctx.Response.StatusCode = StatusCodes.Status200OK;
            }));
            next(app);
        };
    }
}
