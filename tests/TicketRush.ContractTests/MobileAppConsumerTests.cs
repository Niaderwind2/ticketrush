using System.Net;
using PactNet;
using PactNet.Matchers;
using PactNet.Output.Xunit;
using TicketRush.Mobile;
using Xunit.Abstractions;

namespace TicketRush.ContractTests;

/// <summary>
/// Côté CONSOMMATEUR (l'équipe mobile).
/// Ces tests décrivent ce que l'application attend de l'API, puis vérifient le client mobile
/// contre un faux serveur que Pact démarre. Ils produisent le contrat : pacts/AppMobile-TicketRushApi.json.
/// Ils ne lancent ni l'API, ni la base : ils tournent en une seconde.
/// </summary>
public class MobileAppConsumerTests
{
    private readonly IPactBuilderV4 _pact;

    public MobileAppConsumerTests(ITestOutputHelper output)
    {
        _pact = Pact.V4("AppMobile", "TicketRushApi", new PactConfig
        {
            PactDir = Path.Combine("..", "..", "..", "..", "..", "pacts"),
            Outputters = [new XunitOutput(output)],
        }).WithHttpInteractions();
    }

    // Pas d'accents dans les textes de UponReceiving et Given : sous Windows, PactNet 5 les transmet
    // mal à sa bibliothèque native, et le test échoue avec « The interop call indicated failure ».
    [Fact]
    public async Task Reserver_une_place_libre_renvoie_le_numero_le_prix_et_l_etat()
    {
        _pact
            .UponReceiving("une demande de reservation sur une place libre")
                .Given("la place 120 du concert 1 est libre")
                .WithRequest(HttpMethod.Post, "/events/1/reservations")
                .WithJsonBody(new { seatId = 120, customerId = "alice", tariff = "Plein" })
            .WillRespond()
                .WithStatus(HttpStatusCode.Created)
                .WithJsonBody(new
                {
                    // On décrit la forme attendue, pas les valeurs exactes.
                    id = Match.Type("3fa85f64-5717-4562-b3fc-2c963f66afa6"),
                    priceCents = Match.Integer(5500),
                    status = Match.Regex("Held", "^(Held|Paid)$"),
                });

        await _pact.VerifyAsync(async ctx =>
        {
            var client = new TicketRushClient(ctx.MockServerUri);

            var booking = await client.ReserveAsync(1, 120, "alice");

            Assert.NotNull(booking);
            Assert.Equal("55,00 €", booking.PriceLabel.Replace('.', ','));
        });
    }

    [Fact]
    public async Task Reserver_une_place_deja_prise_ne_renvoie_rien()
    {
        _pact
            .UponReceiving("une demande de reservation sur une place deja prise")
                .Given("la place 121 du concert 1 est deja reservee")
                .WithRequest(HttpMethod.Post, "/events/1/reservations")
                .WithJsonBody(new { seatId = 121, customerId = "bob", tariff = "Plein" })
            .WillRespond()
                .WithStatus(HttpStatusCode.Conflict);

        await _pact.VerifyAsync(async ctx =>
        {
            var client = new TicketRushClient(ctx.MockServerUri);

            var booking = await client.ReserveAsync(1, 121, "bob");

            Assert.Null(booking);
        });
    }
}
