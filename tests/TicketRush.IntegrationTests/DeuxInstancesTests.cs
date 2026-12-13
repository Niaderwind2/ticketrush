using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Net.Sockets;

namespace TicketRush.IntegrationTests;

/// <summary>
/// En production, TicketRush tourne sur plusieurs serveurs derrière un répartiteur de charge.
/// Ce test lance DEUX processus de l'API, branchés sur la même base, et envoie les clics
/// une fois sur l'un, une fois sur l'autre. Un verrou gardé en mémoire ne protège qu'un seul processus :
/// ici, il ne suffit plus.
/// </summary>
public sealed class DeuxInstancesTests(PostgresFixture pg) : IClassFixture<PostgresFixture>, IAsyncLifetime
{
    private readonly List<Process> _instances = [];
    private readonly List<HttpClient> _clients = [];

    public async Task InitializeAsync()
    {
        for (var i = 0; i < 2; i++)
        {
            var port = FreePort();
            _instances.Add(StartApi(port));
            _clients.Add(new HttpClient { BaseAddress = new Uri($"http://127.0.0.1:{port}") });
        }
        foreach (var client in _clients) await WaitUntilReady(client);
    }

    public Task DisposeAsync()
    {
        foreach (var p in _instances) { try { p.Kill(entireProcessTree: true); } catch { } p.Dispose(); }
        return Task.CompletedTask;
    }

    [Theory]
    [InlineData(170)] [InlineData(171)] [InlineData(172)] [InlineData(173)] [InlineData(174)]
    [InlineData(175)] [InlineData(176)] [InlineData(177)] [InlineData(178)] [InlineData(179)]
    public async Task Vingt_clics_repartis_sur_deux_serveurs_une_seule_reservation(int seatId)
    {
        var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var clicks = Enumerable.Range(0, 20).Select(i => Task.Run(async () =>
        {
            await start.Task;
            var server = _clients[i % 2]; // le répartiteur de charge alterne entre les deux serveurs
            var response = await server.PostAsJsonAsync($"/events/{pg.EventId}/reservations",
                new { seatId, customerId = $"client-{i}", tariff = "Plein" });
            return response.StatusCode;
        })).ToArray();

        start.SetResult();
        var statuses = await Task.WhenAll(clicks);

        Assert.Equal(1, statuses.Count(s => s == HttpStatusCode.Created));
        Assert.Equal(19, statuses.Count(s => s == HttpStatusCode.Conflict));
    }

    private Process StartApi(int port)
    {
        // La DLL de l'API est compilée avec les tests (référence de projet).
        var apiDll = Path.Combine(AppContext.BaseDirectory, "TicketRush.Api.dll");
        var info = new ProcessStartInfo("dotnet", $"\"{apiDll}\" --urls http://127.0.0.1:{port}")
        {
            WorkingDirectory = AppContext.BaseDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        info.Environment["ConnectionStrings__TicketRush"] = pg.ConnectionString;
        info.Environment["Logging__LogLevel__Default"] = "Warning";
        var process = Process.Start(info)!;
        process.OutputDataReceived += (_, _) => { };
        process.ErrorDataReceived += (_, _) => { };
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
        return process;
    }

    private static async Task WaitUntilReady(HttpClient client)
    {
        for (var i = 0; i < 100; i++)
        {
            try { if ((await client.GetAsync("/health")).IsSuccessStatusCode) return; } catch (HttpRequestException) { }
            await Task.Delay(200);
        }
        throw new TimeoutException("L'API n'a pas démarré en 20 secondes.");
    }

    private static int FreePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }
}
