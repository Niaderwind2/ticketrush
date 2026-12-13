using System.Net;
using System.Net.Http.Json;

namespace TicketRush.Mobile;

/// <summary>
/// Le client HTTP de l'application mobile TicketRush.
/// Dans la vraie vie, ce code vit dans un autre dépôt, maintenu par une autre équipe :
/// elle ne voit pas le code de l'API, seulement les réponses qu'elle renvoie.
/// </summary>
public sealed class TicketRushClient(HttpClient http)
{
    public TicketRushClient(Uri baseAddress) : this(new HttpClient { BaseAddress = baseAddress }) { }

    /// <summary>Réserve une place. Renvoie null si la place est déjà prise.</summary>
    public async Task<Booking?> ReserveAsync(int eventId, int seatId, string customerId, string tariff = "Plein")
    {
        var response = await http.PostAsJsonAsync($"/events/{eventId}/reservations",
            new { seatId, customerId, tariff });

        if (response.StatusCode == HttpStatusCode.Conflict)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Booking>()
            ?? throw new InvalidOperationException("Réponse vide");
    }
}

/// <summary>
/// Ce que l'application affiche après une réservation : le numéro, le prix et l'état.
/// L'application n'utilise que ces trois champs, même si l'API en renvoie davantage.
/// </summary>
public sealed record Booking(Guid Id, int PriceCents, string Status)
{
    public string PriceLabel => $"{PriceCents / 100m:0.00} €";
}
